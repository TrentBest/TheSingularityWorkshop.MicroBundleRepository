using System.Security.Cryptography;
using TheSingularityWorkshop.MicroBundleRepository.Core;

namespace TheSingularityWorkshop.MicroBundleRepository.Local;

/// <summary>
/// Stores immutable Experience artifacts in a content-addressed filesystem layout.
/// </summary>
/// <remarks>
/// Writes use a same-directory temporary file, flush its contents, then move it into
/// place without overwrite. The final create is atomic on filesystems that provide
/// atomic same-volume rename semantics. Concurrent writers for the same address
/// converge on the first complete file; an existing file is always re-read and verified.
/// </remarks>
public sealed class FileSystemExperienceRepository : IExperienceRepository
{
    private readonly string _root;

    /// <summary>Creates an Experience repository rooted at the supplied directory.</summary>
    public FileSystemExperienceRepository(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        _root = Path.GetFullPath(root);
        Directory.CreateDirectory(_root);
    }

    /// <inheritdoc />
    public async ValueTask<ExperienceArtifact?> GetAsync(
        ExperienceArtifactAddress address,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(address);
        cancellationToken.ThrowIfCancellationRequested();

        var path = GetArtifactPath(address);
        if (!File.Exists(path))
            return null;

        var content = await File.ReadAllBytesAsync(path, cancellationToken);
        return new ExperienceArtifact(address, content);
    }

    /// <inheritdoc />
    public async ValueTask PutAsync(
        ExperienceArtifact artifact,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(artifact);
        cancellationToken.ThrowIfCancellationRequested();

        var path = GetArtifactPath(artifact.Address);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        // CreateNew is the final immutability guard. Temporary files are placed in
        // the destination directory so the final move stays on the same filesystem.
        var temporaryPath = path + ".tmp-" + Guid.NewGuid().ToString("N");
        try
        {
            await using (var stream = new FileStream(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                options: FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await stream.WriteAsync(artifact.Content, cancellationToken);
                await stream.FlushAsync(cancellationToken);
                stream.Flush(flushToDisk: true);
            }

            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                File.Move(temporaryPath, path, overwrite: false);
            }
            catch (IOException) when (File.Exists(path))
            {
                // Another writer may have won the create-only race. The address is
                // immutable, so accept only the exact verified bytes already stored.
                var existing = await GetAsync(artifact.Address, cancellationToken);
                if (existing is null ||
                    !existing.Content.Span.SequenceEqual(artifact.Content.Span))
                {
                    throw new InvalidDataException(
                        "The existing Experience artifact address does not contain the requested verified bytes.");
                }
            }
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    private string GetArtifactPath(ExperienceArtifactAddress address)
    {
        ValidateAddress(address);

        var candidate = Path.GetFullPath(Path.Combine(
            _root,
            "artifacts",
            address.ExperienceId.ToString(System.Globalization.CultureInfo.InvariantCulture),
            address.Version,
            address.ContentHash + ".experience"));

        EnsureContained(candidate);
        return candidate;
    }

    private void EnsureContained(string candidate)
    {
        var prefix = _root.EndsWith(Path.DirectorySeparatorChar)
            ? _root
            : _root + Path.DirectorySeparatorChar;
        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        if (!candidate.StartsWith(prefix, comparison))
            throw new ArgumentException("The Experience artifact path must remain inside the configured root.");
    }

    internal static void ValidateAddress(ExperienceArtifactAddress address)
    {
        if (address.ExperienceId == 0)
            throw new ArgumentOutOfRangeException(nameof(address), "Experience ID must be nonzero.");

        var version = address.Version;
        if (string.IsNullOrWhiteSpace(version) ||
            version is "." or ".." ||
            !string.Equals(version, version.Trim(), StringComparison.Ordinal) ||
            version.Any(character =>
                char.IsWhiteSpace(character) ||
                char.IsControl(character) ||
                character is '<' or '>' or ':' or '"' or '/' or '\\' or '|' or '?' or '#' or '*' or '%'))
        {
            throw new ArgumentException(
                "Experience version must be a canonical, single portable storage-safe segment.",
                nameof(address));
        }

        if (address.ContentHash is null ||
            address.ContentHash.Length != 64 ||
            address.ContentHash.Any(character =>
                character is not (>= '0' and <= '9') and not (>= 'a' and <= 'f')))
        {
            throw new ArgumentException("Experience content hash must be a lowercase SHA-256 hexadecimal value.", nameof(address));
        }
    }
}
