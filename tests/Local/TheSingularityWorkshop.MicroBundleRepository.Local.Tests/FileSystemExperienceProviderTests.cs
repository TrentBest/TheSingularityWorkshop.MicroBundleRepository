using Xunit;
using System.Security.Cryptography;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.Local;

namespace TheSingularityWorkshop.MicroBundleRepository.Local.Tests;

public sealed class FileSystemExperienceProviderTests
{
    [Fact]
    public async Task Artifact_repository_round_trips_across_instances()
    {
        using var directory = new TemporaryDirectory();
        var content = "published Experience payload"u8.ToArray();
        var artifact = CreateArtifact(3010, "1.2.0", content);

        await new FileSystemExperienceRepository(directory.Path).PutAsync(artifact);
        var reopened = await new FileSystemExperienceRepository(directory.Path).GetAsync(artifact.Address);

        Assert.NotNull(reopened);
        Assert.Equal(artifact.Address, reopened.Address);
        Assert.Equal(content, reopened.Content.ToArray());
    }

    [Fact]
    public async Task Artifact_repository_returns_null_for_missing_address()
    {
        using var directory = new TemporaryDirectory();
        var artifact = CreateArtifact(3010, "1.2.0", "missing"u8.ToArray());

        var result = await new FileSystemExperienceRepository(directory.Path).GetAsync(artifact.Address);

        Assert.Null(result);
    }

    [Fact]
    public async Task Artifact_repository_detects_corruption_at_an_existing_address()
    {
        using var directory = new TemporaryDirectory();
        var artifact = CreateArtifact(3010, "1.2.0", "original"u8.ToArray());
        var path = Path.Combine(directory.Path, "artifacts", "3010", "1.2.0", artifact.Address.ContentHash + ".experience");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllBytesAsync(path, "corrupted"u8.ToArray());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            new FileSystemExperienceRepository(directory.Path).GetAsync(artifact.Address).AsTask());
    }

    [Fact]
    public async Task Artifact_repository_never_overwrites_corrupt_existing_content()
    {
        using var directory = new TemporaryDirectory();
        var artifact = CreateArtifact(3010, "1.2.0", "original"u8.ToArray());
        var path = Path.Combine(directory.Path, "artifacts", "3010", "1.2.0", artifact.Address.ContentHash + ".experience");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllBytesAsync(path, "corrupted"u8.ToArray());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            new FileSystemExperienceRepository(directory.Path).PutAsync(artifact).AsTask());

        Assert.Equal("corrupted"u8.ToArray(), await File.ReadAllBytesAsync(path));
    }

    [Theory]
    [InlineData("../escape")]
    [InlineData("nested/version")]
    [InlineData("..\\escape")]
    [InlineData("..")]
    [InlineData("has space")]
    [InlineData(" 1.0.0")]
    [InlineData("1#fragment")]
    [InlineData("1?query")]
    [InlineData("1<0")]
    [InlineData("1>0")]
    [InlineData("1:0")]
    [InlineData("1\"0")]
    [InlineData("1|0")]
    [InlineData("1*0")]
    [InlineData("1%2F0")]
    public async Task Artifact_repository_rejects_unsafe_version_path_segments(string version)
    {
        using var directory = new TemporaryDirectory();
        var artifact = CreateArtifact(3010, version, "payload"u8.ToArray());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            new FileSystemExperienceRepository(directory.Path).PutAsync(artifact).AsTask());

        Assert.False(File.Exists(Path.Combine(directory.Path, "escape", artifact.Address.ContentHash + ".experience")));
    }

    [Fact]
    public async Task Artifact_repository_honors_pre_cancelled_operations()
    {
        using var directory = new TemporaryDirectory();
        var artifact = CreateArtifact(3010, "1.2.0", "payload"u8.ToArray());
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var repository = new FileSystemExperienceRepository(directory.Path);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetAsync(artifact.Address, cancellation.Token).AsTask());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.PutAsync(artifact, cancellation.Token).AsTask());
    }

    [Fact]
    public async Task Concurrent_artifact_writers_converge_on_one_verified_immutable_file()
    {
        using var directory = new TemporaryDirectory();
        var artifact = CreateArtifact(3010, "1.2.0", "shared payload"u8.ToArray());
        var writers = Enumerable.Range(0, 8)
            .Select(_ => new FileSystemExperienceRepository(directory.Path).PutAsync(artifact).AsTask());

        await Task.WhenAll(writers);

        var files = Directory.GetFiles(
            Path.Combine(directory.Path, "artifacts", "3010", "1.2.0"),
            "*.experience");
        Assert.Single(files);
        var stored = await new FileSystemExperienceRepository(directory.Path).GetAsync(artifact.Address);
        Assert.NotNull(stored);
        Assert.Equal(artifact.Content.ToArray(), stored.Content.ToArray());
    }

    [Fact]
    public async Task Catalog_persists_publication_changes_across_instances()
    {
        using var directory = new TemporaryDirectory();
        var first = CreateArtifact(3010, "1.0.0", "first"u8.ToArray());
        var second = CreateArtifact(3010, "2.0.0", "second"u8.ToArray());

        var catalog = new FileSystemExperienceCatalog(directory.Path);
        await catalog.PublishAsync(new ExperiencePublication(first.Address));
        Assert.Equal(first.Address, (await new FileSystemExperienceCatalog(directory.Path)
            .GetPublishedAsync(3010))?.Address);

        await catalog.PublishAsync(new ExperiencePublication(second.Address));
        var reopened = await new FileSystemExperienceCatalog(directory.Path).GetPublishedAsync(3010);

        Assert.Equal(second.Address, reopened?.Address);
    }

    [Fact]
    public async Task Catalog_unpublish_removes_pointer_but_preserves_artifact_bytes()
    {
        using var directory = new TemporaryDirectory();
        var artifact = CreateArtifact(3010, "1.2.0", "keep these bytes"u8.ToArray());
        var repository = new FileSystemExperienceRepository(directory.Path);
        await repository.PutAsync(artifact);

        var catalog = new FileSystemExperienceCatalog(directory.Path);
        await catalog.PublishAsync(new ExperiencePublication(artifact.Address));
        await catalog.UnpublishAsync(3010);

        Assert.Null(await new FileSystemExperienceCatalog(directory.Path).GetPublishedAsync(3010));
        var stored = await repository.GetAsync(artifact.Address);
        Assert.NotNull(stored);
        Assert.Equal(artifact.Content.ToArray(), stored.Content.ToArray());
    }

    [Fact]
    public async Task Catalog_unpublish_is_idempotent()
    {
        using var directory = new TemporaryDirectory();

        var catalog = new FileSystemExperienceCatalog(directory.Path);
        await catalog.UnpublishAsync(3010);
        await catalog.UnpublishAsync(3010);

        Assert.Null(await catalog.GetPublishedAsync(3010));
    }

    [Fact]
    public async Task Catalog_rejects_publications_with_unsafe_artifact_addresses()
    {
        using var directory = new TemporaryDirectory();
        var artifact = CreateArtifact(3010, "../escape", "payload"u8.ToArray());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            new FileSystemExperienceCatalog(directory.Path)
                .PublishAsync(new ExperiencePublication(artifact.Address)).AsTask());
    }

    [Fact]
    public async Task Catalog_honors_pre_cancelled_operations()
    {
        using var directory = new TemporaryDirectory();
        var artifact = CreateArtifact(3010, "1.2.0", "payload"u8.ToArray());
        var catalog = new FileSystemExperienceCatalog(directory.Path);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            catalog.GetPublishedAsync(3010, cancellation.Token).AsTask());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            catalog.PublishAsync(new ExperiencePublication(artifact.Address), cancellation.Token).AsTask());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            catalog.UnpublishAsync(3010, cancellation.Token).AsTask());
    }

    [Fact]
    public async Task Concurrent_catalog_writes_leave_a_complete_publication_document()
    {
        using var directory = new TemporaryDirectory();
        var publications = Enumerable.Range(1, 8)
            .Select(index => new ExperiencePublication(
                CreateArtifact(3010, $"1.0.{index}", System.Text.Encoding.UTF8.GetBytes($"payload-{index}")).Address))
            .ToArray();

        await Task.WhenAll(publications.Select(publication =>
            new FileSystemExperienceCatalog(directory.Path).PublishAsync(publication).AsTask()));

        var stored = await new FileSystemExperienceCatalog(directory.Path).GetPublishedAsync(3010);
        Assert.NotNull(stored);
        Assert.Contains(stored.Address, publications.Select(publication => publication.Address));
    }

    [Fact]
    public async Task Catalog_readers_tolerate_concurrent_publish_and_unpublish()
    {
        using var directory = new TemporaryDirectory();
        var writer = new FileSystemExperienceCatalog(directory.Path);
        var reader = new FileSystemExperienceCatalog(directory.Path);
        var first = new ExperiencePublication(CreateArtifact(3010, "1.0.0", "first"u8.ToArray()).Address);
        var second = new ExperiencePublication(CreateArtifact(3010, "2.0.0", "second"u8.ToArray()).Address);
        await writer.PublishAsync(first);

        var readTask = Task.Run(async () =>
        {
            for (var index = 0; index < 200; index++)
            {
                var publication = await reader.GetPublishedAsync(3010);
                Assert.True(publication is null || publication.ExperienceId == 3010);
            }
        });

        var writeTask = Task.Run(async () =>
        {
            for (var index = 0; index < 50; index++)
            {
                await writer.UnpublishAsync(3010);
                await writer.PublishAsync(index % 2 == 0 ? second : first);
            }
        });

        await Task.WhenAll(readTask, writeTask);
    }

    [Fact]
    public async Task Catalog_lock_wait_fails_after_configured_timeout()
    {
        using var directory = new TemporaryDirectory();
        var lockPath = Path.Combine(directory.Path, "experience-publications.lock");
        await using var heldLock = new FileStream(
            lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);

        var catalog = new FileSystemExperienceCatalog(directory.Path, TimeSpan.FromMilliseconds(75));
        var publication = new ExperiencePublication(CreateArtifact(3010, "1.0.0", "payload"u8.ToArray()).Address);
        var started = System.Diagnostics.Stopwatch.StartNew();

        var exception = await Assert.ThrowsAsync<IOException>(() => catalog.PublishAsync(publication).AsTask());

        Assert.Contains("Timed out", exception.Message, StringComparison.Ordinal);
        Assert.True(started.Elapsed < TimeSpan.FromSeconds(2));
    }

    [Fact]
    public async Task Catalog_rejects_malformed_publication_json()
    {
        using var directory = new TemporaryDirectory();
        var path = Path.Combine(directory.Path, "publications", "3010.publication.json");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, "{not-json");

        await Assert.ThrowsAsync<InvalidDataException>(() =>
            new FileSystemExperienceCatalog(directory.Path).GetPublishedAsync(3010).AsTask());
    }

    private static ExperienceArtifact CreateArtifact(ulong experienceId, string version, byte[] content)
    {
        var hash = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        return new ExperienceArtifact(
            new ExperienceArtifactAddress(experienceId, version, hash),
            content);
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                "experience-provider-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, recursive: true);
        }
    }
}
