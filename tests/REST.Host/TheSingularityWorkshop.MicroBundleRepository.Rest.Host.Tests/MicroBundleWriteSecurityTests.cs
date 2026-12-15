using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using Xunit;

namespace TheSingularityWorkshop.MicroBundleRepository.Rest.Host.Tests;

public sealed class MicroBundleWriteSecurityTests
{
    [Fact]
    public async Task Put_ReturnsServiceUnavailableWhenWriteAuthorizationIsNotConfigured()
    {
        using var factory = new RestHostFactory();
        using var client = factory.CreateClient();

        using var response = await client.PutAsync(
            "/api/microbundles/42/1.0.0/" + new string('a', 64),
            new StringContent("{\"bundleId\":42,\"version\":\"1.0.0\",\"contentHash\":\""
                + new string('a', 64) + "\",\"contentBase64\":\"\"}"));

        Assert.True(response.StatusCode == HttpStatusCode.ServiceUnavailable, $"Expected ServiceUnavailable, received {response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
    }

    [Fact]
    public async Task Put_RejectsMissingWriteKeyBeforeReadingRequestBody()
    {
        using var factory = new RestHostFactory(configureKey: true);
        using var client = factory.CreateClient();

        using var response = await client.PutAsync(
            "/api/microbundles/42/1.0.0/" + new string('a', 64),
            new StringContent("{\"bundleId\":42,\"version\":\"1.0.0\",\"contentHash\":\""
                + new string('a', 64) + "\",\"contentBase64\":\"\"}"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }


    [Fact]
    public async Task Put_RejectsIncorrectWriteKey()
    {
        using var factory = new RestHostFactory(configureKey: true);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "incorrect-key");

        using var response = await client.PutAsync(
            "/api/microbundles/42/1.0.0/" + new string('a', 64),
            new StringContent("{}"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Put_RejectsLegacyGenericRepositoryWriteKey()
    {
        using var factory = new RestHostFactory(configureKey: true);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Repository-Write-Key", "test-only-write-key");

        using var response = await client.PutAsync(
            "/api/microbundles/42/1.0.0/" + new string('a', 64),
            new StringContent("{}"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Put_RejectsDeclaredOversizedBodyBeforeJsonBinding()
    {
        using var factory = new RestHostFactory(configureKey: true, maxRequestBytes: 64);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "test-only-write-key");

        using var content = new StringContent(new string('x', 1024), Encoding.UTF8, "application/json");
        using var response = await client.PutAsync(
            "/api/microbundles/42/1.0.0/" + new string('a', 64),
            content);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
    }

    [Fact]
    public async Task Put_AcceptsConfiguredWriteKeyAndStoresVerifiedArtifact()
    {
        using var factory = new RestHostFactory(configureKey: true);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "test-only-write-key");

        var bytes = Encoding.UTF8.GetBytes("authorized write integration test");
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var contentBase64 = Convert.ToBase64String(bytes);
        var body = System.Text.Json.JsonSerializer.Serialize(new
        {
            bundleId = 42,
            version = "1.0.0",
            contentHash = hash,
            contentBase64
        });

        using var response = await client.PutAsync(
            $"/api/microbundles/42/1.0.0/{hash}",
            new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var getResponse = await client.GetAsync($"/api/microbundles/42/1.0.0/{hash}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var responseBody = await getResponse.Content.ReadAsStringAsync();
        Assert.Contains(contentBase64, responseBody, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PortableIdentity_PutAndResolveExposeOnlyVerifiedRepositoryBinding()
    {
        using var factory = new RestHostFactory(configureKey: true);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Workshop-Publisher-Key", "test-only-write-key");

        var bytes = Encoding.UTF8.GetBytes("portable identity host integration");
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var request = System.Text.Json.JsonSerializer.Serialize(new
        {
            ontology = "workshop/example",
            version = "1.0.0",
            contentBase64 = Convert.ToBase64String(bytes)
        });

        using var put = await client.PutAsync(
            "/api/microbundles/identity",
            new StringContent(request, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        using var bindingJson = System.Text.Json.JsonDocument.Parse(await put.Content.ReadAsStringAsync());
        var bundleId = bindingJson.RootElement.GetProperty("bundleId").GetUInt64();
        Assert.NotEqual(0UL, bundleId);
        Assert.Equal(hash, bindingJson.RootElement.GetProperty("contentHash").GetString());

        using var byIdentity = await client.GetAsync(
            $"/api/microbundles/identity?ontology=workshop%2Fexample&version=1.0.0&contentHash={hash}");
        Assert.Equal(HttpStatusCode.OK, byIdentity.StatusCode);

        using var byId = await client.GetAsync($"/api/microbundles/identity/{bundleId}");
        Assert.Equal(HttpStatusCode.OK, byId.StatusCode);

        using var artifact = await client.GetAsync($"/api/microbundles/{bundleId}/1.0.0/{hash}");
        Assert.Equal(HttpStatusCode.OK, artifact.StatusCode);
        Assert.Contains(Convert.ToBase64String(bytes), await artifact.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task PortableIdentity_PutRequiresWorkshopPublisherCredential()
    {
        using var factory = new RestHostFactory(configureKey: true);
        using var client = factory.CreateClient();

        var request = System.Text.Json.JsonSerializer.Serialize(new
        {
            ontology = "workshop/unauthorized",
            version = "1.0.0",
            contentBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("no"))
        });
        using var response = await client.PutAsync(
            "/api/microbundles/identity",
            new StringContent(request, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PortableIdentity_ResolveReturnsServiceUnavailableWhenIdentityStorageFails()
    {
        using var factory = new RestHostFactory(failIdentityResolution: true);
        using var client = factory.CreateClient();
        var hash = new string('a', 64);

        using var response = await client.GetAsync(
            $"/api/microbundles/identity?ontology=workshop%2Fexample&version=1.0.0&contentHash={hash}");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("temporarily unavailable", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("private identity storage detail", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Cors_DoesNotGrantCrossOriginAccessWhenNoOriginsAreConfigured()
    {
        using var factory = new RestHostFactory();
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add("Origin", "https://untrusted.example");

        using var response = await client.SendAsync(request);

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Cors_AllowsConfiguredOriginOnly()
    {
        using var factory = new RestHostFactory(allowedCorsOrigin: "https://webpage.example");
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add("Origin", "https://webpage.example");

        using var response = await client.SendAsync(request);

        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var origins));
        Assert.Equal("https://webpage.example", origins!.Single());
    }

    [Fact]
    public async Task IdentityInventory_ReturnsBoundedEmptyPage()
    {
        using var factory = new RestHostFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/microbundles/identities?pageSize=25&bundleId=18446744073709551615");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"items\":[]", body, StringComparison.Ordinal);
        Assert.Contains("\"continuationToken\":null", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task IdentityInventory_RejectsVersionFilterWithoutBundleId()
    {
        using var factory = new RestHostFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/microbundles/identities?version=1.0.0");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private sealed class RestHostFactory(bool configureKey = false, string? allowedCorsOrigin = null, long? maxRequestBytes = null, bool failIdentityResolution = false) : WebApplicationFactory<Program>
    {
        private readonly string _localRoot = Path.Combine(
            Path.GetTempPath(), "mbrepo-write-tests", Guid.NewGuid().ToString("N"));

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                var settings = new Dictionary<string, string?>
                {
                    ["Repository:Mode"] = "Local",
                    ["Repository:LocalRoot"] = _localRoot,
                    ["Repository:AllowedCorsOrigins:0"] = allowedCorsOrigin,
                ["Repository:MaxMicroBundleRequestBytes"] = maxRequestBytes?.ToString(System.Globalization.CultureInfo.InvariantCulture)
                };
                if (configureKey)
                    settings["Repository:WorkshopPublisherKey"] = "test-only-write-key";
                configuration.AddInMemoryCollection(settings);
            });

            if (failIdentityResolution)
            {
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IMicroBundleIdentityRepository>();
                    services.AddSingleton<IMicroBundleIdentityRepository, FailingIdentityRepository>();
                });
            }
        }
    }

    private sealed class FailingIdentityRepository : IMicroBundleIdentityRepository
    {
        private static IOException StorageFailure() => new("private identity storage detail");

        public ValueTask<MicroBundleIdentityBinding> PutAsync(
            string ontology, string version, ReadOnlyMemory<byte> content, CancellationToken cancellationToken = default) =>
            ValueTask.FromException<MicroBundleIdentityBinding>(StorageFailure());

        public ValueTask<MicroBundleIdentityBinding?> ResolveAsync(
            MicroBundleArtifactIdentity identity, CancellationToken cancellationToken = default) =>
            ValueTask.FromException<MicroBundleIdentityBinding?>(StorageFailure());

        public ValueTask<MicroBundleIdentityBinding?> ResolveAsync(
            ulong bundleId, CancellationToken cancellationToken = default) =>
            ValueTask.FromException<MicroBundleIdentityBinding?>(StorageFailure());

        public ValueTask<MicroBundleArtifact?> GetAsync(
            MicroBundleArtifactAddress address, CancellationToken cancellationToken = default) =>
            ValueTask.FromException<MicroBundleArtifact?>(StorageFailure());

        public ValueTask PutAsync(
            MicroBundleArtifact artifact, CancellationToken cancellationToken = default) =>
            ValueTask.FromException(StorageFailure());
    }
}
