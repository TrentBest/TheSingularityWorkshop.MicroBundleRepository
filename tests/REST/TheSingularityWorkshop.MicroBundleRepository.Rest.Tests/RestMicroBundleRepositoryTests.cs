using System.Security.Cryptography;
using System.Text.Json;
using TheSingularityWorkshop.FSM_REST;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.Rest;
using Xunit;

namespace TheSingularityWorkshop.MicroBundleRepository.Rest.Tests;

public sealed class RestMicroBundleRepositoryTests
{
    [Fact]
    public async Task GetAsync_materializes_verified_artifact()
    {
        var content = new byte[] { 1, 2, 3, 5, 8 };
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        var address = new MicroBundleArtifactAddress(42, "1.0.0", hash);
        var dto = new MicroBundleArtifactDto(42, "1.0.0", hash, Convert.ToBase64String(content));

        var transport = new StubTransport(request =>
        {
            Assert.Equal("GET", request.Method);
            Assert.Equal(
                $"https://repository.test/api/microbundles/42/1.0.0/{hash}",
                request.Uri.ToString());

            return new RestResponse(
                200,
                "OK",
                new Dictionary<string, string>(),
                JsonSerializer.Serialize(dto));
        });

        var repository = new RestMicroBundleRepository(
            new Uri("https://repository.test"),
            transport);

        var artifact = await repository.GetAsync(address);

        Assert.NotNull(artifact);
        Assert.Equal(content, artifact!.Content.ToArray());
        Assert.Equal(address, artifact.Address);
    }

    [Fact]
    public async Task ResolveArtifactAsync_returns_verified_artifact_without_a_second_payload_fetch()
    {
        var content = new byte[] { 3, 1, 4, 1, 5, 9 };
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        var binding = new MicroBundleIdentityBindingDto("workshop/example", "1.2.3", hash, 81);
        var artifact = new MicroBundleArtifactDto(81, "1.2.3", hash, Convert.ToBase64String(content));
        var requestCount = 0;

        var transport = new StubTransport(request =>
        {
            requestCount++;
            if (request.Uri.AbsolutePath.EndsWith("/api/microbundles/identity", StringComparison.Ordinal))
            {
                Assert.Equal("GET", request.Method);
                Assert.Contains("ontology=workshop%3Aexample", request.Uri.Query, StringComparison.Ordinal);
                return new RestResponse(
                    200,
                    "OK",
                    new Dictionary<string, string>(),
                    JsonSerializer.Serialize(binding));
            }

            Assert.Equal("GET", request.Method);
            Assert.Equal($"https://repository.test/api/microbundles/81/1.2.3/{hash}", request.Uri.ToString());
            return new RestResponse(
                200,
                "OK",
                new Dictionary<string, string>(),
                JsonSerializer.Serialize(artifact));
        });

        var repository = new RestMicroBundleRepository(new Uri("https://repository.test/"), transport);
        var identity = new MicroBundleArtifactIdentity("workshop:example", "1.2.3", hash);

        var resolution = await repository.ResolveArtifactAsync(identity);

        Assert.NotNull(resolution);
        Assert.Equal(identity, resolution!.Binding.Identity);
        Assert.Equal(content, resolution.Artifact.Content.ToArray());
        Assert.Equal(2, requestCount);
    }

    [Fact]
    public async Task GetAsync_returns_null_for_not_found()
    {
        var transport = new StubTransport(_ =>
            new RestResponse(404, "Not Found", new Dictionary<string, string>(), string.Empty));

        var repository = new RestMicroBundleRepository(
            new Uri("https://repository.test/"),
            transport);

        var content = new byte[] { 1 };
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();

        var result = await repository.GetAsync(new MicroBundleArtifactAddress(1, "1.0.0", hash));

        Assert.Null(result);
    }


    [Fact]
    public async Task ListPageAsync_requests_identity_page_and_preserves_opaque_token()
    {
        const string token = "opaque+/= &next";
        var hash = new string('a', 64);
        var dto = new MicroBundleArtifactListPageDto(
            new[] { new MicroBundleArtifactIdentityDto(42, "1.0.0", hash) },
            "next-page-token");

        var transport = new StubTransport(request =>
        {
            Assert.Equal("GET", request.Method);
            Assert.Equal(
                "https://repository.test/api/microbundles/identities?pageSize=25&continuationToken=opaque%2B%2F%3D%20%26next&bundleId=42&version=1.0.0",
                request.Uri.AbsoluteUri);
            return new RestResponse(
                200,
                "OK",
                new Dictionary<string, string>(),
                JsonSerializer.Serialize(dto));
        });

        var repository = new RestMicroBundleRepository(new Uri("https://repository.test"), transport);
        var page = await repository.ListPageAsync(new MicroBundleArtifactListRequest(
            pageSize: 25,
            continuationToken: token,
            bundleId: 42,
            version: "1.0.0"));

        var address = Assert.Single(page.Items);
        Assert.Equal(42UL, address.BundleId);
        Assert.Equal("1.0.0", address.Version);
        Assert.Equal(hash, address.ContentHash);
        Assert.Equal("next-page-token", page.ContinuationToken);
    }

    [Fact]
    public async Task ListPageAsync_preserves_empty_page_with_continuation_token()
    {
        var dto = new MicroBundleArtifactListPageDto(
            Array.Empty<MicroBundleArtifactIdentityDto>(),
            "more-results");

        var transport = new StubTransport(_ =>
            new RestResponse(200, "OK", new Dictionary<string, string>(), JsonSerializer.Serialize(dto)));

        var repository = new RestMicroBundleRepository(new Uri("https://repository.test"), transport);
        var page = await repository.ListPageAsync(new MicroBundleArtifactListRequest());

        Assert.Empty(page.Items);
        Assert.Equal("more-results", page.ContinuationToken);
    }

    [Fact]
    public async Task PutAsync_sends_content_addressed_artifact()
    {
        var content = new byte[] { 13, 21, 34 };
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        var address = new MicroBundleArtifactAddress(9, "2.0.0", hash);
        var artifact = new MicroBundleArtifact(address, content);

        var transport = new StubTransport(request =>
        {
            Assert.Equal("PUT", request.Method);
            Assert.Equal(
                $"https://repository.test/api/microbundles/9/2.0.0/{hash}",
                request.Uri.ToString());
            Assert.NotNull(request.Headers);
            Assert.Equal("test-write-key", request.Headers!["X-Workshop-Publisher-Key"]);
            Assert.Contains(Convert.ToBase64String(content), request.Body, StringComparison.Ordinal);
            return new RestResponse(204, "No Content", new Dictionary<string, string>(), string.Empty);
        });

        var repository = new RestMicroBundleRepository(
            new Uri("https://repository.test"),
            transport,
            writeApiKey: "test-write-key");

        await repository.PutAsync(artifact);
    }

    [Fact]
    public async Task PutAsync_portable_identity_uploads_and_verifies_the_exact_artifact()
    {
        var content = new byte[] { 2, 3, 5, 7, 11 };
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        var binding = new MicroBundleIdentityBindingDto("workshop/example", "1.2.3", hash, 81);
        var artifact = new MicroBundleArtifactDto(81, "1.2.3", hash, Convert.ToBase64String(content));

        var transport = new StubTransport(request =>
        {
            if (request.Method == "PUT")
            {
                Assert.Equal("https://repository.test/api/microbundles/identity", request.Uri.ToString());
                Assert.Equal("test-write-key", request.Headers!["X-Workshop-Publisher-Key"]);
                Assert.Contains("workshop/example", request.Body, StringComparison.Ordinal);
                return new RestResponse(200, "OK", new Dictionary<string, string>(), JsonSerializer.Serialize(binding));
            }

            Assert.Equal("GET", request.Method);
            Assert.Equal($"https://repository.test/api/microbundles/81/1.2.3/{hash}", request.Uri.ToString());
            return new RestResponse(200, "OK", new Dictionary<string, string>(), JsonSerializer.Serialize(artifact));
        });

        var repository = new RestMicroBundleRepository(
            new Uri("https://repository.test"),
            transport,
            writeApiKey: "test-write-key");

        var result = await repository.PutAsync("workshop/example", "1.2.3", content);

        Assert.Equal(81UL, result.Address.BundleId);
        Assert.Equal("workshop/example", result.Identity.Ontology);
        Assert.Equal(hash, result.Identity.ContentHash);
    }

    [Fact]
    public async Task GetAsync_rejects_identity_mismatch()
    {
        var content = new byte[] { 1, 2 };
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        var address = new MicroBundleArtifactAddress(4, "1.0.0", hash);
        var dto = new MicroBundleArtifactDto(5, "1.0.0", hash, Convert.ToBase64String(content));

        var transport = new StubTransport(_ =>
            new RestResponse(
                200,
                "OK",
                new Dictionary<string, string>(),
                JsonSerializer.Serialize(dto)));

        var repository = new RestMicroBundleRepository(
            new Uri("https://repository.test"),
            transport);

        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.GetAsync(address).AsTask());
    }

    private sealed class StubTransport(
        Func<RestRequest, RestResponse> responder) : IRestTransport
    {
        public Task<RestResponse> SendAsync(
            RestRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(responder(request));
    }
}
