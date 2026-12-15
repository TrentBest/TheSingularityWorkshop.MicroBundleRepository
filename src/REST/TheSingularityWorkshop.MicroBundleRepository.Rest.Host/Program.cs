using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http.Features;
using TheSingularityWorkshop.MicroBundleRepository.Azure;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.Local;
using TheSingularityWorkshop.MicroBundleRepository.Rest;

var builder = WebApplication.CreateBuilder(args);

var mode = builder.Configuration["Repository:Mode"] ?? "Azure";

if (string.Equals(mode, "Local", StringComparison.OrdinalIgnoreCase))
{
    var root = builder.Configuration["Repository:LocalRoot"]
        ?? Path.Combine(builder.Environment.ContentRootPath, "microbundles");

    var local = new FileSystemMicroBundleRepository(root);
    builder.Services.AddSingleton<IMicroBundleRepository>(local);
    builder.Services.AddSingleton<IMicroBundleIdentityRepository>(local);
    builder.Services.AddSingleton<IMicroBundleRepositoryObserver>(local);
    builder.Services.AddSingleton<IMicroBundleArtifactCatalog>(local);

    // Local development uses the same Experience contracts and immutable-address
    // semantics as Azure, with filesystem-backed artifact and publication stores.
    builder.Services.AddSingleton<IExperienceRepository>(new FileSystemExperienceRepository(root));
    builder.Services.AddSingleton<IExperienceCatalog>(new FileSystemExperienceCatalog(root));
}
else
{
    var storageAccountUri = builder.Configuration["Repository:StorageAccountUri"];
    if (!Uri.TryCreate(storageAccountUri, UriKind.Absolute, out var storageUri))
        throw new InvalidOperationException(
            "Repository:StorageAccountUri must be configured with an absolute Azure Storage account URI.");

    var containerName = builder.Configuration["Repository:ContainerName"] ?? "microbundles";

    builder.Services.AddSingleton<AzureMicroBundleRepository>(_ =>
        new AzureMicroBundleRepository(new AzureMicroBundleRepositoryOptions
        {
            StorageAccountUri = storageUri,
            ContainerName = containerName
        }));

    builder.Services.AddSingleton<IMicroBundleRepository>(services =>
        services.GetRequiredService<AzureMicroBundleRepository>());
    builder.Services.AddSingleton<IMicroBundleIdentityRepository>(services =>
        services.GetRequiredService<AzureMicroBundleRepository>());

    builder.Services.AddSingleton<IMicroBundleRepositoryObserver>(services =>
        services.GetRequiredService<AzureMicroBundleRepository>());
    builder.Services.AddSingleton<IMicroBundleArtifactCatalog>(services =>
        services.GetRequiredService<AzureMicroBundleRepository>());

    // Experience artifacts and their mutable publication pointer use a separate
    // container from MicroBundle artifacts. They remain opaque to the REST host.
    var experienceOptions = new AzureExperienceRepositoryOptions
    {
        StorageAccountUri = storageUri,
        ContainerName = builder.Configuration["Repository:ExperienceContainerName"] ?? "experiences",
        MaxArtifactBytes = builder.Configuration.GetValue<long?>("Repository:MaxExperienceArtifactBytes") ?? 10 * 1024 * 1024
    };

    builder.Services.AddSingleton<AzureExperienceRepository>(_ =>
        new AzureExperienceRepository(experienceOptions));
    builder.Services.AddSingleton<IExperienceRepository>(services =>
        services.GetRequiredService<AzureExperienceRepository>());
    builder.Services.AddSingleton<AzureExperienceCatalog>(_ =>
        new AzureExperienceCatalog(experienceOptions));
    builder.Services.AddSingleton<IExperienceCatalog>(services =>
        services.GetRequiredService<AzureExperienceCatalog>());
}

// Cross-origin browser access is opt-in. Configure Repository:AllowedCorsOrigins
// with the exact trusted origins that host the consumer (for example, WebPage).
// Read the final application configuration after Build so host/test-host overrides
// are included. An empty list intentionally grants no cross-origin browser access.
builder.Services.AddCors();

var app = builder.Build();

// Storage adapters expose provider failures as IOException (filesystem) or
// Azure.RequestFailedException (Azure). Keep those failures distinct from
// missing artifacts and malformed caller input: callers must be able to retry
// an unavailable repository without mistaking it for an unpublished Experience.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception exception) when (
        exception is IOException or Azure.RequestFailedException)
    {
        var logger = context.RequestServices
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("MicroBundleRepository.Storage");
        logger.LogError(exception,
            "Repository storage operation failed for {RequestPath}.",
            context.Request.Path);

        if (context.Response.HasStarted)
            throw;

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        await context.Response.WriteAsJsonAsync(new
        {
            error = "Repository storage is temporarily unavailable."
        });
    }
});
var allowedCorsOrigins = app.Configuration
    .GetSection("Repository:AllowedCorsOrigins")
    .Get<string[]>()?
    .Where(origin => !string.IsNullOrWhiteSpace(origin))
    .ToArray() ?? Array.Empty<string>();

app.UseRouting();
app.UseCors(policy =>
{
    if (allowedCorsOrigins.Length > 0)
    {
        policy.WithOrigins(allowedCorsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    }
});

// Every repository mutation is a Workshop-authorized publication operation.
// No generic repository write key or caller-supplied identity string grants authority.
// This middleware runs before minimal-API body binding, so unauthenticated callers
// cannot force JSON/base64 request-body buffering on a write endpoint.
app.Use(async (context, next) =>
{
    var isMicroBundleWrite = HttpMethods.IsPut(context.Request.Method) &&
        context.Request.Path.StartsWithSegments("/api/microbundles");
    var isExperienceWrite =
        (HttpMethods.IsPut(context.Request.Method) || HttpMethods.IsDelete(context.Request.Method)) &&
        context.Request.Path.StartsWithSegments("/api/experiences");

    if (isMicroBundleWrite || isExperienceWrite)
    {
        var configuredKey = context.RequestServices
            .GetRequiredService<IConfiguration>()["Repository:WorkshopPublisherKey"];

        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Repository writes are disabled because the Workshop publisher credential is not configured."
            });
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-Workshop-Publisher-Key", out var suppliedKey) ||
            !KeysMatch(configuredKey, suppliedKey.ToString()))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "A valid Workshop publisher credential is required." });
            return;
        }

        var configuration = context.RequestServices.GetRequiredService<IConfiguration>();
        var maxRequestBytes = isExperienceWrite
            ? configuration.GetValue<long?>("Repository:MaxExperienceArtifactRequestBytes") ?? 14 * 1024 * 1024
            : configuration.GetValue<long?>("Repository:MaxMicroBundleRequestBytes") ?? 16 * 1024 * 1024;

        if (maxRequestBytes <= 0)
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsJsonAsync(new { error = "The repository request-size limit is invalid." });
            return;
        }

        // Reject declared oversized bodies before any endpoint JSON/base64 binding.
        // The server feature below also limits streaming/chunked bodies whose length
        // is not known from the request headers.
        if (context.Request.ContentLength is long contentLength &&
            contentLength > maxRequestBytes)
        {
            context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "The repository request exceeds the configured size limit."
            });
            return;
        }

        var bodySizeFeature = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
        if (bodySizeFeature is { IsReadOnly: false })
            bodySizeFeature.MaxRequestBodySize = maxRequestBytes;
    }

    await next();
});

static bool KeysMatch(string expected, string supplied)
{
    var expectedBytes = Encoding.UTF8.GetBytes(expected);
    var suppliedBytes = Encoding.UTF8.GetBytes(supplied);
    return expectedBytes.Length == suppliedBytes.Length &&
        CryptographicOperations.FixedTimeEquals(expectedBytes, suppliedBytes);
}

app.MapGet("/", (IConfiguration configuration) => new
{
    name = "TheSingularityWorkshop.MicroBundleRepository.Rest",
    role = "microbundle-repository",
    status = "alpha",
    storage = configuration["Repository:Mode"] ?? "Azure"
});

app.MapGet("/health", (IConfiguration configuration) =>
    Results.Ok(new
    {
        status = "healthy",
        storage = configuration["Repository:Mode"] ?? "Azure"
    }));

app.MapGet(
    "/api/microbundles/identities",
    async (
        int? pageSize,
        string? continuationToken,
        ulong? bundleId,
        string? version,
        IMicroBundleArtifactCatalog catalog,
        CancellationToken cancellationToken) =>
    {
        MicroBundleArtifactListRequest request;
        try
        {
            request = new MicroBundleArtifactListRequest(
                pageSize ?? MicroBundleArtifactListRequest.DefaultPageSize,
                continuationToken,
                bundleId,
                version);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }

        var page = await catalog.ListPageAsync(request, cancellationToken);
        return Results.Ok(new MicroBundleArtifactListPageDto(
            page.Items.Select(address => new MicroBundleArtifactIdentityDto(
                address.BundleId, address.Version, address.ContentHash)).ToArray(),
            page.ContinuationToken));
    });

app.MapPut(
    "/api/microbundles/identity",
    async (
        MicroBundleIdentityWriteDto dto,
        IMicroBundleIdentityRepository repository,
        CancellationToken cancellationToken) =>
    {
        try
        {
            var content = Convert.FromBase64String(dto.ContentBase64);
            var binding = await repository.PutAsync(dto.Ontology, dto.Version, content, cancellationToken);
            return Results.Ok(MicroBundleIdentityBindingDto.From(binding));
        }
        catch (FormatException)
        {
            return Results.BadRequest(new { error = "Artifact content must be valid Base64." });
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    });

app.MapGet(
    "/api/microbundles/identity",
    async (
        string ontology,
        string version,
        string contentHash,
        IMicroBundleIdentityRepository repository,
        CancellationToken cancellationToken) =>
    {
        try
        {
            var identity = new MicroBundleArtifactIdentity(ontology, version, contentHash);
            var binding = await repository.ResolveAsync(identity, cancellationToken);
            return binding is null
                ? Results.NotFound()
                : Results.Ok(MicroBundleIdentityBindingDto.From(binding));
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    });

app.MapGet(
    "/api/microbundles/identity/{bundleId}",
    async (
        ulong bundleId,
        IMicroBundleIdentityRepository repository,
        CancellationToken cancellationToken) =>
    {
        var binding = await repository.ResolveAsync(bundleId, cancellationToken);
        return binding is null
            ? Results.NotFound()
            : Results.Ok(MicroBundleIdentityBindingDto.From(binding));
    });

app.MapGet(
    "/api/microbundles",
    async (
        IMicroBundleRepositoryObserver observer,
        CancellationToken cancellationToken) =>
    {
        var observations = await observer.ListAsync(cancellationToken);

        return Results.Ok(observations.Select(observation =>
            new MicroBundleArtifactObservationDto(
                observation.Address.BundleId,
                observation.Address.Version,
                observation.Address.ContentHash,
                observation.ContentLength,
                observation.LastModified)));
    });

app.MapGet(
    "/api/microbundles/{bundleId}/{version}/{contentHash}",
    async (
        ulong bundleId,
        string version,
        string contentHash,
        IMicroBundleRepository repository,
        CancellationToken cancellationToken) =>
    {
        MicroBundleArtifactAddress address;
        try
        {
            address = new MicroBundleArtifactAddress(bundleId, version, contentHash);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }

        var artifact = await repository.GetAsync(address, cancellationToken);
        if (artifact is null)
            return Results.NotFound();

        return Results.Ok(new MicroBundleArtifactDto(
            artifact.Address.BundleId,
            artifact.Address.Version,
            artifact.Address.ContentHash,
            Convert.ToBase64String(artifact.Content.ToArray())));
    });

app.MapPut(
    "/api/microbundles/{bundleId}/{version}/{contentHash}",
    async (
        ulong bundleId,
        string version,
        string contentHash,
        MicroBundleArtifactDto dto,
        IMicroBundleRepository repository,
        CancellationToken cancellationToken) =>
    {
        if (dto.BundleId != bundleId ||
            !string.Equals(dto.Version, version, StringComparison.Ordinal) ||
            !string.Equals(dto.ContentHash, contentHash, StringComparison.OrdinalIgnoreCase))
        {
            return Results.BadRequest(new { error = "Route identity and artifact identity must match." });
        }

        try
        {
            var address = new MicroBundleArtifactAddress(bundleId, version, contentHash);
            var content = Convert.FromBase64String(dto.ContentBase64);
            await repository.PutAsync(new MicroBundleArtifact(address, content), cancellationToken);
            return Results.NoContent();
        }
        catch (FormatException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    });

app.MapPut(
    "/api/experiences/{experienceId}/{version}/{contentHash}",
    async (
        ulong experienceId,
        string version,
        string contentHash,
        ExperienceArtifactWriteDto dto,
        IConfiguration configuration,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
    {
        if (experienceId == 0 || !IsValidExperienceAddress(version, contentHash) ||
            dto.ExperienceId != experienceId ||
            !string.Equals(dto.Version, version, StringComparison.Ordinal) ||
            !string.Equals(dto.ContentHash, contentHash, StringComparison.Ordinal))
            return Results.BadRequest(new { error = "Route identity and artifact identity must match." });

        var repository = services.GetService<IExperienceRepository>();
        if (repository is null)
            return Results.Problem(title: "Experience artifact storage is not configured.",
                statusCode: StatusCodes.Status503ServiceUnavailable);

        try
        {
            var content = Convert.FromBase64String(dto.ContentBase64);
            var maxBytes = configuration.GetValue<long?>("Repository:MaxExperienceArtifactBytes") ?? 10 * 1024 * 1024;
            if (maxBytes <= 0)
                return Results.Problem(title: "The Experience artifact size limit is invalid.",
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            if (content.LongLength > maxBytes)
                return Results.Problem(title: "Experience artifact exceeds the configured size limit.",
                    statusCode: StatusCodes.Status413PayloadTooLarge);

            var address = new ExperienceArtifactAddress(experienceId, version, contentHash);
            var artifact = new ExperienceArtifact(address, content);
            await repository.PutAsync(artifact, cancellationToken);

            // A successful write means the immutable address can immediately be read
            // back and independently verified, not merely accepted by the adapter.
            var stored = await repository.GetAsync(address, cancellationToken);
            if (stored is null || stored.Address != address || !stored.Content.Span.SequenceEqual(content))
                return Results.Problem(title: "Stored Experience artifact could not be verified.",
                    statusCode: StatusCodes.Status500InternalServerError);

            return Results.NoContent();
        }
        catch (FormatException)
        {
            return Results.BadRequest(new { error = "Artifact content must be valid Base64." });
        }
        catch (ArgumentException)
        {
            return Results.BadRequest(new { error = "Artifact content does not match its SHA-256 address." });
        }
        catch (ExperienceArtifactTooLargeException)
        {
            return Results.Problem(title: "Experience artifact exceeds the configured storage limit.",
                statusCode: StatusCodes.Status413PayloadTooLarge);
        }
    });

app.MapPut(
    "/api/experiences/{experienceId}/publication",
    async (
        ulong experienceId,
        ExperiencePublicationWriteDto dto,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
    {
        if (experienceId == 0 || !IsValidExperienceAddress(dto.Version, dto.ContentHash))
            return Results.BadRequest(new { error = "The Experience publication address is invalid." });

        var repository = services.GetService<IExperienceRepository>();
        var catalog = services.GetService<IExperienceCatalog>();
        if (repository is null || catalog is null)
            return Results.Problem(title: "Experience publication storage is not configured.",
                statusCode: StatusCodes.Status503ServiceUnavailable);

        var address = new ExperienceArtifactAddress(experienceId, dto.Version, dto.ContentHash);
        var artifact = await repository.GetAsync(address, cancellationToken);
        if (artifact is null)
            return Results.Conflict(new { error = "The immutable Experience artifact must exist before publication." });
        if (artifact.Address != address)
            return Results.Problem(title: "Experience artifact identity verification failed.",
                statusCode: StatusCodes.Status500InternalServerError);

        var publication = new ExperiencePublication(address);
        await catalog.PublishAsync(publication, cancellationToken);
        var stored = await catalog.GetPublishedAsync(experienceId, cancellationToken);
        if (stored?.Address != address)
            return Results.Problem(title: "Experience publication could not be verified.",
                statusCode: StatusCodes.Status500InternalServerError);

        return Results.Ok(new { experienceId, version = dto.Version, contentHash = dto.ContentHash });
    });

app.MapDelete(
    "/api/experiences/{experienceId}/publication",
    async (
        ulong experienceId,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
    {
        if (experienceId == 0)
            return Results.BadRequest(new { error = "Experience ID must be greater than zero." });
        var catalog = services.GetService<IExperienceCatalog>();
        if (catalog is null)
            return Results.Problem(title: "Experience publication catalog is not configured.",
                statusCode: StatusCodes.Status503ServiceUnavailable);
        await catalog.UnpublishAsync(experienceId, cancellationToken);
        var remaining = await catalog.GetPublishedAsync(experienceId, cancellationToken);
        return remaining is null
            ? Results.NoContent()
            : Results.Problem(title: "Experience publication could not be removed.",
                statusCode: StatusCodes.Status500InternalServerError);
    });

app.MapGet(
    "/api/experiences/{experienceId}/publication",
    async (
        ulong experienceId,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
    {
        if (experienceId == 0)
            return Results.BadRequest(new { error = "Experience ID must be greater than zero." });

        // Both Azure and Local modes register an Experience catalog. Keep an explicit
        // unavailable response for custom hosts that intentionally omit the service.
        var catalog = services.GetService<IExperienceCatalog>();
        if (catalog is null)
            return Results.Problem(
                title: "Experience publication catalog is not configured.",
                statusCode: StatusCodes.Status503ServiceUnavailable);

        var publication = await catalog.GetPublishedAsync(experienceId, cancellationToken);
        if (publication is null)
            return Results.NotFound(new { error = "No publication exists for this Experience." });

        if (publication.Address.ExperienceId != experienceId ||
            !IsValidExperienceAddress(publication.Address.Version, publication.Address.ContentHash))
        {
            return Results.Problem(
                title: "The stored Experience publication address is invalid.",
                statusCode: StatusCodes.Status500InternalServerError);
        }

        return Results.Ok(new
        {
            experienceId = publication.Address.ExperienceId,
            version = publication.Address.Version,
            contentHash = publication.Address.ContentHash
        });
    });

app.MapGet(
    "/api/experiences/{experienceId}/{version}/{contentHash}",
    async (
        ulong experienceId,
        string version,
        string contentHash,
        IConfiguration configuration,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
    {
        if (experienceId == 0 || !IsValidExperienceAddress(version, contentHash))
            return Results.BadRequest(new { error = "The Experience artifact address is invalid." });

        var repository = services.GetService<IExperienceRepository>();
        if (repository is null)
            return Results.Problem(
                title: "Experience artifact storage is not configured.",
                statusCode: StatusCodes.Status503ServiceUnavailable);

        ExperienceArtifact? artifact;
        try
        {
            artifact = await repository.GetAsync(
                new ExperienceArtifactAddress(experienceId, version, contentHash),
                cancellationToken);
        }
        catch (ExperienceArtifactTooLargeException)
        {
            return Results.Problem(
                title: "Experience artifact exceeds the configured storage limit.",
                statusCode: StatusCodes.Status413PayloadTooLarge);
        }
        catch (ArgumentException)
        {
            // The storage path existed, but its bytes did not match the requested
            // content identity. Never return corrupt bytes as a successful artifact.
            return Results.Problem(
                title: "Experience artifact integrity verification failed.",
                statusCode: StatusCodes.Status500InternalServerError);
        }

        if (artifact is null)
            return Results.NotFound();

        // Bound the response payload. Storage adapters should additionally enforce
        // a read limit before buffering when handling untrusted/large artifacts.
        var maxArtifactBytes = configuration.GetValue<long?>("Repository:MaxExperienceArtifactBytes") ?? 10 * 1024 * 1024;
        if (artifact.Content.Length > maxArtifactBytes)
            return Results.Problem(
                title: "Experience artifact exceeds the configured response limit.",
                statusCode: StatusCodes.Status413PayloadTooLarge);

        return Results.Ok(new
        {
            experienceId = artifact.Address.ExperienceId,
            version = artifact.Address.Version,
            contentHash = artifact.Address.ContentHash,
            contentBase64 = Convert.ToBase64String(artifact.Content.ToArray())
        });
    });

static bool IsValidExperienceAddress(string version, string contentHash)
{
    if (string.IsNullOrWhiteSpace(version) ||
        version.Contains('/') ||
        version.Contains('\\') ||
        contentHash is not { Length: 64 } ||
        !string.Equals(contentHash, contentHash.ToLowerInvariant(), StringComparison.Ordinal))
    {
        return false;
    }

    return contentHash.All(Uri.IsHexDigit);
}

app.Run();

public sealed record ExperienceArtifactWriteDto(
    ulong ExperienceId,
    string Version,
    string ContentHash,
    string ContentBase64);

public sealed record ExperiencePublicationWriteDto(
    string Version,
    string ContentHash);

public partial class Program { }
