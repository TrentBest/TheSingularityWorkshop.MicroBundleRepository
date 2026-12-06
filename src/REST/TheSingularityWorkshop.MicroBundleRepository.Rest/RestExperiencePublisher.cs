using System.Net;
using System.Text.Json;
using TheSingularityWorkshop.FSM_REST;
using TheSingularityWorkshop.MicroBundleRepository.Core;

namespace TheSingularityWorkshop.MicroBundleRepository.Rest;

/// <summary>
/// Publishes opaque Experience artifacts and their publication pointers through the repository REST API.
/// The payload format remains host-owned; this client only transports bytes and verifies repository readback.
/// </summary>
public sealed class RestExperiencePublisher
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IRestTransport _transport;
    private readonly RestExperienceClient _reader;
    private readonly Uri _baseUri;
    private readonly string? _writeApiKey;

    public RestExperiencePublisher(Uri baseUri, IRestTransport transport, string? writeApiKey = null)
    {
        ArgumentNullException.ThrowIfNull(baseUri);
        ArgumentNullException.ThrowIfNull(transport);
        if (!baseUri.IsAbsoluteUri)
            throw new ArgumentException("The repository REST URI must be absolute.", nameof(baseUri));

        _baseUri = baseUri.AbsoluteUri.EndsWith("/", StringComparison.Ordinal)
            ? baseUri
            : new Uri(baseUri.AbsoluteUri + "/", UriKind.Absolute);
        _transport = transport;
        _writeApiKey = string.IsNullOrWhiteSpace(writeApiKey) ? null : writeApiKey;
        _reader = new RestExperienceClient(_baseUri, transport);
    }

    /// <summary>
    /// Stores immutable Experience bytes and verifies that the repository returns the exact same bytes.
    /// </summary>
    public async ValueTask PutAsync(
        ExperienceArtifact artifact,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(artifact);

        var address = artifact.Address;
        if (!IsValidAddress(address))
            throw new ArgumentException("The Experience artifact address is invalid.", nameof(artifact));

        var dto = new ExperienceArtifactWriteDto(
            address.ExperienceId,
            address.Version,
            address.ContentHash,
            Convert.ToBase64String(artifact.Content.ToArray()));

        var response = await _transport.SendAsync(
            new RestRequest(
                "PUT",
                CreateArtifactUri(address),
                Headers: CreateWriteHeaders(),
                ContentType: "application/json",
                Body: JsonSerializer.Serialize(dto, JsonOptions)),
            cancellationToken);
        EnsureSuccess(response, "Experience artifact upload");

        var stored = await _reader.GetArtifactAsync(address, cancellationToken);
        if (stored is null || !stored.Content.Span.SequenceEqual(artifact.Content.Span))
            throw new InvalidDataException("The repository did not return the exact immutable Experience bytes that were uploaded.");
    }

    /// <summary>
    /// Moves the mutable publication pointer to an already stored immutable artifact and verifies the pointer readback.
    /// </summary>
    public async ValueTask PublishAsync(
        ExperiencePublication publication,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(publication);
        var address = publication.Address;
        if (!IsValidAddress(address))
            throw new ArgumentException("The Experience publication address is invalid.", nameof(publication));

        var dto = new ExperiencePublicationWriteDto(address.Version, address.ContentHash);
        var response = await _transport.SendAsync(
            new RestRequest(
                "PUT",
                new Uri(_baseUri, $"api/experiences/{address.ExperienceId}/publication"),
                Headers: CreateWriteHeaders(),
                ContentType: "application/json",
                Body: JsonSerializer.Serialize(dto, JsonOptions)),
            cancellationToken);
        EnsureSuccess(response, "Experience publication");

        var published = await _reader.GetPublishedAddressAsync(address.ExperienceId, cancellationToken);
        if (published != address)
            throw new InvalidDataException("The repository publication pointer did not resolve to the requested immutable Experience address.");
    }

    /// <summary>
    /// Removes the mutable publication pointer while preserving immutable artifact bytes.
    /// </summary>
    public async ValueTask UnpublishAsync(
        ulong experienceId,
        CancellationToken cancellationToken = default)
    {
        if (experienceId == 0)
            throw new ArgumentOutOfRangeException(nameof(experienceId));

        var response = await _transport.SendAsync(
            new RestRequest(
                "DELETE",
                new Uri(_baseUri, $"api/experiences/{experienceId}/publication"),
                Headers: CreateWriteHeaders()),
            cancellationToken);
        EnsureSuccess(response, "Experience unpublication");

        if (await _reader.GetPublishedAddressAsync(experienceId, cancellationToken) is not null)
            throw new InvalidDataException("The repository still reports a publication after unpublishing the Experience.");
    }

    private static bool IsValidAddress(ExperienceArtifactAddress address) =>
        address.ExperienceId != 0 &&
        !string.IsNullOrWhiteSpace(address.Version) &&
        !address.Version.Contains('/') &&
        !address.Version.Contains('\\') &&
        address.ContentHash is { Length: 64 } &&
        string.Equals(address.ContentHash, address.ContentHash.ToLowerInvariant(), StringComparison.Ordinal) &&
        address.ContentHash.All(Uri.IsHexDigit);

    private Dictionary<string, string>? CreateWriteHeaders() =>
        _writeApiKey is null
            ? null
            : new Dictionary<string, string> { ["X-Workshop-Publisher-Key"] = _writeApiKey };

    private Uri CreateArtifactUri(ExperienceArtifactAddress address) =>
        new(
            _baseUri,
            $"api/experiences/{address.ExperienceId}/{Uri.EscapeDataString(address.Version)}/{address.ContentHash}");

    private static void EnsureSuccess(RestResponse response, string operation)
    {
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"{operation} failed with HTTP {response.StatusCode}: {response.Body}");
    }

    private sealed record ExperienceArtifactWriteDto(
        ulong ExperienceId,
        string Version,
        string ContentHash,
        string ContentBase64);

    private sealed record ExperiencePublicationWriteDto(string Version, string ContentHash);
}
