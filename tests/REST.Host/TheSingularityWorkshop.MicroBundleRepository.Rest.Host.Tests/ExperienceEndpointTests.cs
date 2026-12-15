using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TheSingularityWorkshop.MicroBundleRepository.Azure;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using Xunit;

namespace TheSingularityWorkshop.MicroBundleRepository.Rest.Host.Tests;

public sealed class ExperienceEndpointTests
{
    private static readonly byte[] Payload = "experience-contract-test"u8.ToArray();
    private static readonly string Hash = Convert.ToHexString(SHA256.HashData(Payload)).ToLowerInvariant();
    private static readonly ExperienceArtifactAddress Address = new(42, "1.2.3", Hash);

    [Fact]
    public async Task Publication_ReturnsCurrentImmutableAddress()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(new ExperiencePublication(Address)),
            new FakeExperienceRepository(new ExperienceArtifact(Address, Payload)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/experiences/42/publication");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(42UL, json.RootElement.GetProperty("experienceId").GetUInt64());
        Assert.Equal("1.2.3", json.RootElement.GetProperty("version").GetString());
        Assert.Equal(Hash, json.RootElement.GetProperty("contentHash").GetString());
    }

    [Fact]
    public async Task Publication_ReturnsNotFoundWhenExperienceIsUnpublished()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(null),
            new FakeExperienceRepository(null));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/experiences/42/publication");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Artifact_ReturnsExactBytesForValidImmutableAddress()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(new ExperiencePublication(Address)),
            new FakeExperienceRepository(new ExperienceArtifact(Address, Payload)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/experiences/42/{Address.Version}/{Hash}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var actual = Convert.FromBase64String(json.RootElement.GetProperty("contentBase64").GetString()!);
        Assert.Equal(Payload, actual);
        Assert.Equal(Hash, json.RootElement.GetProperty("contentHash").GetString());
    }

    [Fact]
    public async Task Artifact_ReturnsNotFoundWhenImmutableAddressIsAbsent()
    {
        var repository = new FakeExperienceRepository(null);
        using var factory = new RestHostFactory(new FakeCatalog(null), repository);
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/experiences/42/{Address.Version}/{Hash}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.True(repository.WasRead);
    }

    [Fact]
    public async Task Artifact_ReturnsServiceUnavailableWhenStorageIsNotConfigured()
    {
        using var factory = new RestHostFactory(null, null);
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/experiences/42/{Address.Version}/{Hash}");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Publication_ReturnsServiceUnavailableWhenCatalogStorageFails()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(null, new IOException("Storage unavailable.")),
            new FakeExperienceRepository(null));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/experiences/42/publication");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Artifact_ReturnsServiceUnavailableWhenStorageReadFails()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(null),
            new FakeExperienceRepository(new IOException("Storage unavailable.")));
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/experiences/42/{Address.Version}/{Hash}");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Artifact_DoesNotTranslateCancellationIntoStorageUnavailable()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(null),
            new FakeExperienceRepository(new OperationCanceledException("request cancelled")));
        using var client = factory.CreateClient();

        // The HTTP server may translate an endpoint cancellation into its
        // request-aborted response; the storage middleware must not relabel it 503.
        using var response = await client.GetAsync($"/api/experiences/42/{Address.Version}/{Hash}");

        Assert.NotEqual(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Artifact_ReturnsServiceUnavailableForAzureStorageFailuresWithoutLeakingProviderDetails()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(null),
            new FakeExperienceRepository(new global::Azure.RequestFailedException(503, "private storage endpoint detail")));
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/experiences/42/{Address.Version}/{Hash}");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.DoesNotContain("private storage endpoint detail", body, StringComparison.Ordinal);
        Assert.Contains("temporarily unavailable", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Artifact_WriteReturnsServiceUnavailableWhenStorageWriteFails()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(null),
            new FakeExperienceRepository(new IOException("Storage unavailable.")),
            configureWriteKey: true);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "test-write-key");

        var response = await client.PutAsJsonAsync(
            $"/api/experiences/42/{Address.Version}/{Hash}",
            new ExperienceArtifactWriteDto(42, Address.Version, Hash, Convert.ToBase64String(Payload)));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Publication_RejectsInvalidExperienceId()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(null),
            new FakeExperienceRepository(null));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/experiences/0/publication");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Artifact_ReturnsPayloadTooLargeWhenStorageRejectsOversizedArtifact()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(null),
            new FakeExperienceRepository(new ExperienceArtifactTooLargeException(16)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/experiences/42/{Address.Version}/{Hash}");

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
    }

    [Fact]
    public async Task Artifact_ReturnsServerErrorWhenStoredArtifactFailsIntegrityValidation()
    {
        using var factory = new RestHostFactory(
            new FakeCatalog(null),
            new FakeExperienceRepository(new ArgumentException("Artifact hash mismatch.")));
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/experiences/42/{Address.Version}/{Hash}");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
    }

    [Fact]
    public async Task Artifact_RejectsMalformedContentHashBeforeStorageAccess()
    {
        var repository = new FakeExperienceRepository(null);
        using var factory = new RestHostFactory(new FakeCatalog(null), repository);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/experiences/42/1.2.3/not-a-sha256");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(repository.WasRead);
    }

    [Fact]
    public async Task Artifact_WriteRequiresConfiguredAuthorizationBeforeBodyBinding()
    {
        using var factory = new RestHostFactory(new FakeCatalog(null), new FakeExperienceRepository(null));
        using var client = factory.CreateClient();
        var response = await client.PutAsJsonAsync(
            $"/api/experiences/42/{Address.Version}/{Hash}",
            new ExperienceArtifactWriteDto(42, Address.Version, Hash, Convert.ToBase64String(Payload)));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Artifact_WriteRejectsDeclaredOversizedRequestBeforeStorageAccess()
    {
        var repository = new FakeExperienceRepository(null);
        using var factory = new RestHostFactory(
            new FakeCatalog(null),
            repository,
            configureWriteKey: true,
            maxExperienceArtifactRequestBytes: 128);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "test-write-key");

        var response = await client.PutAsJsonAsync(
            $"/api/experiences/42/{Address.Version}/{Hash}",
            new ExperienceArtifactWriteDto(42, Address.Version, Hash, Convert.ToBase64String(Payload)));

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.False(repository.WasWritten);
        Assert.False(repository.WasRead);
    }

    [Fact]
    public async Task Artifact_WriteStoresAndReadsBackVerifiedBytes()
    {
        var repository = new FakeExperienceRepository(null);
        using var factory = new RestHostFactory(new FakeCatalog(null), repository, configureWriteKey: true);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "test-write-key");

        var response = await client.PutAsJsonAsync(
            $"/api/experiences/42/{Address.Version}/{Hash}",
            new ExperienceArtifactWriteDto(42, Address.Version, Hash, Convert.ToBase64String(Payload)));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(repository.WasWritten);
        Assert.True(repository.WasRead);
    }

    [Fact]
    public async Task Artifact_WriteRejectsHashMismatchWithoutStoring()
    {
        var repository = new FakeExperienceRepository(null);
        using var factory = new RestHostFactory(new FakeCatalog(null), repository, configureWriteKey: true);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "test-write-key");

        var response = await client.PutAsJsonAsync(
            $"/api/experiences/42/{Address.Version}/{Hash}",
            new ExperienceArtifactWriteDto(42, Address.Version, Hash, Convert.ToBase64String("wrong"u8.ToArray())));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(repository.WasWritten);
    }

    [Fact]
    public async Task Publication_RequiresArtifactAndThenMovesPointer()
    {
        var catalog = new FakeCatalog(null);
        var repository = new FakeExperienceRepository(null);
        using var factory = new RestHostFactory(catalog, repository, configureWriteKey: true);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "test-write-key");

        var missing = await client.PutAsJsonAsync(
            "/api/experiences/42/publication",
            new ExperiencePublicationWriteDto(Address.Version, Hash));
        Assert.Equal(HttpStatusCode.Conflict, missing.StatusCode);
        Assert.Null(catalog.CurrentPublication);

        await repository.PutAsync(new ExperienceArtifact(Address, Payload));
        var published = await client.PutAsJsonAsync(
            "/api/experiences/42/publication",
            new ExperiencePublicationWriteDto(Address.Version, Hash));

        Assert.Equal(HttpStatusCode.OK, published.StatusCode);
        Assert.Equal(Address, catalog.CurrentPublication?.Address);
    }

    [Fact]
    public async Task UnpublishRemovesPointerButRetainsImmutableArtifact()
    {
        var catalog = new FakeCatalog(new ExperiencePublication(Address));
        var repository = new FakeExperienceRepository(new ExperienceArtifact(Address, Payload));
        using var factory = new RestHostFactory(catalog, repository, configureWriteKey: true);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "test-write-key");

        var response = await client.DeleteAsync("/api/experiences/42/publication");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(catalog.CurrentPublication);
        Assert.NotNull(await repository.GetAsync(Address));
    }

    [Fact]
    public async Task LocalMode_StoresPublishesAndRetrievesExperienceArtifacts()
    {
        var root = Path.Combine(Path.GetTempPath(), "mbrepo-local-experience-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            using var factory = new LocalModeRestHostFactory(root);
            using var client = factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "local-test-key");

            var content = "local Experience artifact"u8.ToArray();
            var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
            const ulong experienceId = 4201;
            const string version = "1.0.0";

            var stored = await client.PutAsJsonAsync(
                $"/api/experiences/{experienceId}/{version}/{hash}",
                new ExperienceArtifactWriteDto(experienceId, version, hash, Convert.ToBase64String(content)));
            Assert.Equal(HttpStatusCode.NoContent, stored.StatusCode);

            var published = await client.PutAsJsonAsync(
                $"/api/experiences/{experienceId}/publication",
                new ExperiencePublicationWriteDto(version, hash));
            Assert.Equal(HttpStatusCode.OK, published.StatusCode);

            var publication = await client.GetAsync($"/api/experiences/{experienceId}/publication");
            Assert.Equal(HttpStatusCode.OK, publication.StatusCode);
            using (var json = JsonDocument.Parse(await publication.Content.ReadAsStringAsync()))
            {
                Assert.Equal(experienceId, json.RootElement.GetProperty("experienceId").GetUInt64());
                Assert.Equal(version, json.RootElement.GetProperty("version").GetString());
                Assert.Equal(hash, json.RootElement.GetProperty("contentHash").GetString());
            }

            var retrieved = await client.GetAsync($"/api/experiences/{experienceId}/{version}/{hash}");
            Assert.Equal(HttpStatusCode.OK, retrieved.StatusCode);
            using (var json = JsonDocument.Parse(await retrieved.Content.ReadAsStringAsync()))
            {
                var actual = Convert.FromBase64String(json.RootElement.GetProperty("contentBase64").GetString()!);
                Assert.Equal(content, actual);
            }

            var unpublished = await client.DeleteAsync($"/api/experiences/{experienceId}/publication");
            Assert.Equal(HttpStatusCode.NoContent, unpublished.StatusCode);

            // Removing the mutable publication pointer must not remove immutable bytes.
            var retained = await client.GetAsync($"/api/experiences/{experienceId}/{version}/{hash}");
            Assert.Equal(HttpStatusCode.OK, retained.StatusCode);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    private sealed class LocalModeRestHostFactory(string root) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Repository:Mode"] = "Local",
                    ["Repository:LocalRoot"] = root,
                    ["Repository:WorkshopPublisherKey"] = "local-test-key"
                }));
        }
    }

    private sealed class RestHostFactory(
        IExperienceCatalog? catalog,
        IExperienceRepository? repository,
        bool configureWriteKey = false,
        long? maxExperienceArtifactRequestBytes = null) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Repository:Mode"] = "Local",
                    ["Repository:LocalRoot"] = Path.Combine(Path.GetTempPath(), "mbrepo-host-tests", Guid.NewGuid().ToString("N")),
                    ["Repository:WorkshopPublisherKey"] = configureWriteKey ? "test-write-key" : null,
                    ["Repository:MaxExperienceArtifactRequestBytes"] = maxExperienceArtifactRequestBytes?.ToString(System.Globalization.CultureInfo.InvariantCulture)
                }));

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IExperienceCatalog>();
                services.RemoveAll<IExperienceRepository>();
                if (catalog is not null)
                    services.AddSingleton(catalog);
                if (repository is not null)
                    services.AddSingleton(repository);
            });
        }
    }

    private sealed class FakeCatalog(
        ExperiencePublication? publication,
        Exception? getException = null) : IExperienceCatalog
    {
        private readonly Exception? _getException = getException;
        public ExperiencePublication? CurrentPublication { get; private set; } = publication;

        public ValueTask<ExperiencePublication?> GetPublishedAsync(
            ulong experienceId,
            CancellationToken cancellationToken = default)
        {
            if (_getException is not null)
                return ValueTask.FromException<ExperiencePublication?>(_getException);

            return ValueTask.FromResult(
                CurrentPublication?.ExperienceId == experienceId ? CurrentPublication : null);
        }

        public ValueTask PublishAsync(
            ExperiencePublication publication,
            CancellationToken cancellationToken = default)
        {
            CurrentPublication = publication;
            return ValueTask.CompletedTask;
        }

        public ValueTask UnpublishAsync(
            ulong experienceId,
            CancellationToken cancellationToken = default)
        {
            if (CurrentPublication?.ExperienceId == experienceId)
                CurrentPublication = null;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class FakeExperienceRepository(object? result) : IExperienceRepository
    {
        private object? _result = result;
        public bool WasRead { get; private set; }
        public bool WasWritten { get; private set; }

        public ValueTask<ExperienceArtifact?> GetAsync(
            ExperienceArtifactAddress address,
            CancellationToken cancellationToken = default)
        {
            WasRead = true;
            if (_result is Exception exception)
                return ValueTask.FromException<ExperienceArtifact?>(exception);
            var artifact = _result as ExperienceArtifact;
            return ValueTask.FromResult(
                artifact is not null && artifact.Address == address ? artifact : null);
        }

        public ValueTask PutAsync(
            ExperienceArtifact artifact,
            CancellationToken cancellationToken = default)
        {
            WasWritten = true;
            if (_result is Exception exception)
                return ValueTask.FromException(exception);

            _result = artifact;
            return ValueTask.CompletedTask;
        }
    }
}
