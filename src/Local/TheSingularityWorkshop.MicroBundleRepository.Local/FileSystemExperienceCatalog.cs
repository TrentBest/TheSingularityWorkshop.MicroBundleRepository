using System.Diagnostics;
using System.Text.Json;
using TheSingularityWorkshop.MicroBundleRepository.Core;

namespace TheSingularityWorkshop.MicroBundleRepository.Local;

/// <summary>
/// Persists the mutable current-publication pointer separately from immutable Experience bytes.
/// </summary>
/// <remarks>
/// Publication updates are serialized between cooperating processes with an exclusive lock
/// file and committed through same-directory replacement. This provides last-writer-wins
/// behavior, not compare-and-swap: the Core interface has no expected-current-value argument.
/// Readers observe the previous or next complete JSON document on filesystems that provide
/// atomic same-volume rename semantics. Lock-file coordination is intended for local filesystems.
/// </remarks>
public sealed class FileSystemExperienceCatalog : IExperienceCatalog
{
    private const string PublicationDirectoryName = "publications";
    private const string LockFileName = "experience-publications.lock";
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly string _root;
    private readonly string _publicationRoot;
    private readonly string _lockPath;
    private readonly TimeSpan _lockTimeout;
    private static readonly TimeSpan LockRetryInterval = TimeSpan.FromMilliseconds(25);

    /// <summary>Creates a publication catalog rooted at the supplied directory.</summary>
    public FileSystemExperienceCatalog(string root, TimeSpan? lockTimeout = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        _lockTimeout = lockTimeout ?? TimeSpan.FromSeconds(10);
        if (_lockTimeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(lockTimeout), "The publication lock timeout must be positive.");

        _root = Path.GetFullPath(root);
        _publicationRoot = Path.Combine(_root, PublicationDirectoryName);
        _lockPath = Path.Combine(_root, LockFileName);
        Directory.CreateDirectory(_publicationRoot);
    }

    /// <inheritdoc />
    public async ValueTask<ExperiencePublication?> GetPublishedAsync(
        ulong experienceId,
        CancellationToken cancellationToken = default)
    {
        ValidateExperienceId(experienceId);
        cancellationToken.ThrowIfCancellationRequested();

        var path = GetPublicationPath(experienceId);
        try
        {
            // Open directly rather than checking File.Exists first: an unpublish may
            // remove the pointer between an existence check and the subsequent open.
            await using var stream = new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read | FileShare.Delete,
                bufferSize: 4096,
                options: FileOptions.Asynchronous | FileOptions.SequentialScan);

            var publication = await JsonSerializer.DeserializeAsync<ExperiencePublication>(
                stream, JsonOptions, cancellationToken);

            if (publication?.Address is null || publication.ExperienceId != experienceId)
                throw new InvalidDataException("The persisted Experience publication is invalid or does not match its catalog key.");

            try
            {
                FileSystemExperienceRepository.ValidateAddress(publication.Address);
            }
            catch (ArgumentException exception)
            {
                throw new InvalidDataException("The persisted Experience publication contains an invalid artifact address.", exception);
            }

            return publication;
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            return null;
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("The persisted Experience publication is malformed.", exception);
        }
    }

    /// <inheritdoc />
    public async ValueTask PublishAsync(
        ExperiencePublication publication,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(publication);
        ValidateExperienceId(publication.ExperienceId);
        cancellationToken.ThrowIfCancellationRequested();

        // Reuse the artifact store's exact address validation before persisting a pointer.
        FileSystemExperienceRepository.ValidateAddress(publication.Address);
        var publicationPath = GetPublicationPath(publication.ExperienceId);
        var temporaryPath = publicationPath + ".tmp-" + Guid.NewGuid().ToString("N");

        await using var catalogLock = await AcquireLockAsync(cancellationToken);
        try
        {
            await using (var stream = new FileStream(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                options: FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await JsonSerializer.SerializeAsync(stream, publication, JsonOptions, cancellationToken);
                await stream.FlushAsync(cancellationToken);
                stream.Flush(flushToDisk: true);
            }

            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporaryPath, publicationPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    /// <inheritdoc />
    public async ValueTask UnpublishAsync(
        ulong experienceId,
        CancellationToken cancellationToken = default)
    {
        ValidateExperienceId(experienceId);
        cancellationToken.ThrowIfCancellationRequested();

        await using var catalogLock = await AcquireLockAsync(cancellationToken);
        var path = GetPublicationPath(experienceId);
        if (File.Exists(path))
            File.Delete(path);
    }

    private string GetPublicationPath(ulong experienceId)
    {
        var candidate = Path.GetFullPath(Path.Combine(
            _publicationRoot,
            experienceId.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".publication.json"));

        var prefix = _publicationRoot.EndsWith(Path.DirectorySeparatorChar)
            ? _publicationRoot
            : _publicationRoot + Path.DirectorySeparatorChar;
        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        if (!candidate.StartsWith(prefix, comparison))
            throw new ArgumentException("The Experience publication path must remain inside the configured root.");

        return candidate;
    }

    private async Task<FileStream> AcquireLockAsync(CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                return new FileStream(
                    _lockPath,
                    FileMode.OpenOrCreate,
                    FileAccess.ReadWrite,
                    FileShare.None,
                    bufferSize: 1,
                    options: FileOptions.WriteThrough);
            }
            catch (IOException exception)
            {
                var remaining = _lockTimeout - Stopwatch.GetElapsedTime(started);
                if (remaining <= TimeSpan.Zero)
                {
                    throw new IOException(
                        $"Timed out after {_lockTimeout} waiting for the Experience publication catalog lock.",
                        exception);
                }

                await Task.Delay(
                    remaining < LockRetryInterval ? remaining : LockRetryInterval,
                    cancellationToken);
            }
        }
    }

    private static void ValidateExperienceId(ulong experienceId)
    {
        if (experienceId == 0)
            throw new ArgumentOutOfRangeException(nameof(experienceId), "Experience ID must be nonzero.");
    }
}
