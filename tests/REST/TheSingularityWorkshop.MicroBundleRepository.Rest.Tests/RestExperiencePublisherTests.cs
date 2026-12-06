using System.Security.Cryptography;
using System.Text.Json;
using TheSingularityWorkshop.FSM_REST;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.Rest;
using Xunit;

namespace TheSingularityWorkshop.MicroBundleRepository.Rest.Tests;

public sealed class RestExperiencePublisherTests
{
    [Fact]
    public async Task PutAsync_sends_publisher_key_and_verifies_exact_readback_bytes()
    {
        var content = new byte[] { 3, 5, 8, 13, 21 };
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        var address = new ExperienceArtifactAddress(3101, "1.0.0", hash);
        var artifact = new ExperienceArtifact(address, content);

        var transport = new StubTransport(request =>
        {
            if (request.Method == "PUT")
            {
                Assert.Equal($"https://repository.test/api/experiences/3101/1.0.0/{hash}", request.Uri.ToString());
                Assert.Equal("test-publisher-key", request.Headers!["X-Workshop-Publisher-Key"]);
                Assert.Equal("application/json", request.ContentType);
                using var body = JsonDocument.Parse(request.Body);
                Assert.Equal(3101UL, body.RootElement.GetProperty("experienceId").GetUInt64());
                Assert.Equal("1.0.0", body.RootElement.GetProperty("version").GetString());
                Assert.Equal(hash, body.RootElement.GetProperty("contentHash").GetString());
                Assert.Equal(Convert.ToBase64String(content), body.RootElement.GetProperty("contentBase64").GetString());
                return new RestResponse(204, "No Content", new Dictionary<string, string>(), string.Empty);
            }

            Assert.Equal("GET", request.Method);
            Assert.Equal($"https://repository.test/api/experiences/3101/1.0.0/{hash}", request.Uri.ToString());
            return new RestResponse(200, "OK", new Dictionary<string, string>(), JsonSerializer.Serialize(new
            {
                experienceId = 3101,
                version = "1.0.0",
                contentHash = hash,
                contentBase64 = Convert.ToBase64String(content)
            }));
        });

        var publisher = new RestExperiencePublisher(
            new Uri("https://repository.test"),
            transport,
            writeApiKey: "test-publisher-key");

        await publisher.PutAsync(artifact);
    }

    [Fact]
    public async Task PublishAsync_moves_and_verifies_the_publication_pointer()
    {
        var content = new byte[] { 2, 4, 6 };
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        var address = new ExperienceArtifactAddress(3102, "2.1.0", hash);
        var publication = new ExperiencePublication(address);

        var transport = new StubTransport(request =>
        {
            if (request.Method == "PUT")
            {
                Assert.Equal("https://repository.test/api/experiences/3102/publication", request.Uri.ToString());
                Assert.Equal("test-publisher-key", request.Headers!["X-Workshop-Publisher-Key"]);
                using var body = JsonDocument.Parse(request.Body);
                Assert.Equal("2.1.0", body.RootElement.GetProperty("version").GetString());
                Assert.Equal(hash, body.RootElement.GetProperty("contentHash").GetString());
                return new RestResponse(200, "OK", new Dictionary<string, string>(), string.Empty);
            }

            Assert.Equal("GET", request.Method);
            Assert.Equal("https://repository.test/api/experiences/3102/publication", request.Uri.ToString());
            return new RestResponse(200, "OK", new Dictionary<string, string>(), JsonSerializer.Serialize(new
            {
                experienceId = 3102,
                version = "2.1.0",
                contentHash = hash
            }));
        });

        var publisher = new RestExperiencePublisher(
            new Uri("https://repository.test"),
            transport,
            writeApiKey: "test-publisher-key");

        await publisher.PublishAsync(publication);
    }

    [Fact]
    public async Task PublishAsync_rejects_a_different_publication_readback()
    {
        var content = new byte[] { 7, 11, 13 };
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        var address = new ExperienceArtifactAddress(3103, "1.0.0", hash);
        var publication = new ExperiencePublication(address);

        var transport = new StubTransport(request =>
        {
            if (request.Method == "PUT")
                return new RestResponse(200, "OK", new Dictionary<string, string>(), string.Empty);

            return new RestResponse(200, "OK", new Dictionary<string, string>(), JsonSerializer.Serialize(new
            {
                experienceId = 3103,
                version = "0.9.0",
                contentHash = new string('a', 64)
            }));
        });

        var publisher = new RestExperiencePublisher(
            new Uri("https://repository.test"),
            transport,
            writeApiKey: "test-publisher-key");

        await Assert.ThrowsAsync<InvalidDataException>(() => publisher.PublishAsync(publication).AsTask());
    }

    [Fact]
    public async Task UnpublishAsync_removes_and_verifies_the_publication_pointer()
    {
        var transport = new StubTransport(request =>
        {
            if (request.Method == "DELETE")
            {
                Assert.Equal("https://repository.test/api/experiences/3104/publication", request.Uri.ToString());
                Assert.Equal("test-publisher-key", request.Headers!["X-Workshop-Publisher-Key"]);
                return new RestResponse(204, "No Content", new Dictionary<string, string>(), string.Empty);
            }

            Assert.Equal("GET", request.Method);
            return new RestResponse(404, "Not Found", new Dictionary<string, string>(), string.Empty);
        });

        var publisher = new RestExperiencePublisher(
            new Uri("https://repository.test"),
            transport,
            writeApiKey: "test-publisher-key");

        await publisher.UnpublishAsync(3104);
    }

    [Fact]
    public async Task Write_without_publisher_key_fails_closed()
    {
        var transport = new StubTransport(request =>
        {
            Assert.Null(request.Headers);
            return new RestResponse(503, "Service Unavailable", new Dictionary<string, string>(), "writes disabled");
        });
        var content = new byte[] { 1 };
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        var publisher = new RestExperiencePublisher(
            new Uri("https://repository.test"),
            transport);

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            publisher.PutAsync(new ExperienceArtifact(new ExperienceArtifactAddress(3105, "1.0.0", hash), content)).AsTask());
    }

    private sealed class StubTransport(Func<RestRequest, RestResponse> responder) : IRestTransport
    {
        public Task<RestResponse> SendAsync(
            RestRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(responder(request));
    }
}
