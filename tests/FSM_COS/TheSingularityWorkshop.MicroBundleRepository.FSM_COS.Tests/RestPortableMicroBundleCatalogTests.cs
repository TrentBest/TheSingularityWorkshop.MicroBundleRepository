#if WORKSHOP_USE_REPOSITORY_SOURCES
using System.Security.Cryptography;
using System.Text.Json;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.FSM_REST;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.FSM_COS;
using TheSingularityWorkshop.MicroBundleRepository.Rest;
using Xunit;

namespace TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests;

public sealed class RestPortableMicroBundleCatalogTests
{
    [Fact]
    public async Task PreloadClosureAsync_resolves_transitive_portable_identity_and_publishes_explicit_bindings()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var transport = new ArtifactTransport(bytes, hash);
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var slotStore = new InMemorySlotStore();
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new FixedPortableMaterializer(hash),
            new PlatformMicroBundleSlotIndex(slotStore));

        var root = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            hash);

        var bindings = await catalog.PreloadClosureAsync([root]);

        // The portable manifest reaches FSM_COS without the caller translating ontology
        // roots into Domain numeric IDs or constructing the legacy RuntimeManifest.
        IPortableFsmCos cos = new FsmCos(catalog);
        var assembly = cos.ExecutePortable(
            new PortableRuntimeManifest(42, [root]),
            bindings);

        Assert.Equal(new ulong[] { 987656, 987655 }, assembly.Bundles.Select(bundle => bundle.Id));
        Assert.Equal(2, bindings.Bindings.Count);
        Assert.Equal(1, slotStore.Read().Revision);
        Assert.Equal(2, slotStore.Read().Assignments.Count);
        Assert.True(catalog.TryResolveDomainId(root.Ontology, out var rootDomainId));
        Assert.Equal(987655UL, rootDomainId);
        Assert.True(catalog.TryResolveDomainId("workshop:portable/dependency-fixture", out var dependencyDomainId));
        Assert.Equal(987656UL, dependencyDomainId);
        Assert.True(catalog.TryResolve(rootDomainId, root.Version, out var resolvedRoot));
        Assert.NotNull(resolvedRoot);
        Assert.Equal(hash, bindings.Bindings.Single(binding => binding.CanonicalOntology == root.Ontology).VerifiedSha256);
        Assert.Equal(4, transport.RequestCount);
    }

    [Fact]
    public async Task PreloadClosureAsync_rejects_reuse_before_repository_or_slot_index_side_effects()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var transport = new ArtifactTransport(bytes, hash);
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var slotStore = new InMemorySlotStore();
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new FixedPortableMaterializer(hash),
            new PlatformMicroBundleSlotIndex(slotStore));
        var root = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            hash);

        await catalog.PreloadClosureAsync([root]);
        var requestCountAfterFirstPreload = transport.RequestCount;
        var slotSnapshotAfterFirstPreload = slotStore.Read();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => catalog.PreloadClosureAsync([root]));

        Assert.Contains("already staging or contains a published closure", error.Message);
        Assert.Equal(requestCountAfterFirstPreload, transport.RequestCount);
        Assert.Same(slotSnapshotAfterFirstPreload, slotStore.Read());
        Assert.NotNull(catalog.Bindings);
    }

    [Fact]
    public async Task PreloadClosureAsync_rejects_concurrent_preload_before_second_repository_request()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var enteredFirstRequest = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseFirstRequest = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var transport = new ArtifactTransport(bytes, hash, afterRequestAsync: async requestCount =>
        {
            if (requestCount == 1)
            {
                enteredFirstRequest.TrySetResult(true);
                await releaseFirstRequest.Task;
            }
        });
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var slotStore = new InMemorySlotStore();
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new FixedPortableMaterializer(hash),
            new PlatformMicroBundleSlotIndex(slotStore));
        var root = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            hash);

        var firstPreload = catalog.PreloadClosureAsync([root]);
        await enteredFirstRequest.Task;

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => catalog.PreloadClosureAsync([root]));

        Assert.Contains("already staging or contains a published closure", error.Message);
        Assert.Equal(1, transport.RequestCount);
        Assert.Empty(slotStore.Read().Assignments);
        Assert.Null(catalog.Bindings);

        releaseFirstRequest.TrySetResult(true);
        var bindings = await firstPreload;

        Assert.Equal(2, bindings.Bindings.Count);
        Assert.Equal(4, transport.RequestCount);
        Assert.Equal(2, slotStore.Read().Assignments.Count);
    }

    [Fact]
    public async Task PreloadClosureAsync_failed_staging_can_be_retried_without_reserving_slots()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var transport = new ArtifactTransport(bytes, hash);
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var slotStore = new InMemorySlotStore();
        var materializer = new ThrowOnceMaterializer(hash);
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            materializer,
            new PlatformMicroBundleSlotIndex(slotStore));
        var root = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            hash);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => catalog.PreloadClosureAsync([root]));

        Assert.Contains("transient materializer fixture failure", error.Message);
        Assert.Null(catalog.Bindings);
        Assert.Empty(slotStore.Read().Assignments);
        Assert.False(catalog.TryResolveDomainId(root.Ontology, out _));

        var bindings = await catalog.PreloadClosureAsync([root]);

        Assert.Equal(2, bindings.Bindings.Count);
        Assert.NotNull(catalog.Bindings);
        Assert.Equal(2, slotStore.Read().Assignments.Count);
        Assert.True(catalog.TryResolveDomainId(root.Ontology, out _));
    }

    [Fact]
    public async Task PreloadClosureAsync_rejects_materializer_returning_a_different_portable_identity()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var transport = new ArtifactTransport(bytes, hash);
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new FixedPortableMaterializer(hash, returnMismatchedIdentity: true),
            new PlatformMicroBundleSlotIndex(new InMemorySlotStore()));
        var root = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            hash);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => catalog.PreloadClosureAsync([root]));

        Assert.Contains("Materialized bundle identity does not match", error.Message);
        Assert.Null(catalog.Bindings);
        Assert.False(catalog.TryResolveDomainId(root.Ontology, out _));
    }

    [Fact]
    public async Task PreloadClosureAsync_cancellation_during_transitive_resolution_does_not_publish_partial_bindings()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        using var cancellation = new CancellationTokenSource();
        var transport = new ArtifactTransport(bytes, hash, requestCount =>
        {
            if (requestCount == 4)
                cancellation.Cancel();
        });
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new FixedPortableMaterializer(hash),
            new PlatformMicroBundleSlotIndex(new InMemorySlotStore()));
        var root = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            hash);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => catalog.PreloadClosureAsync([root], cancellation.Token));

        Assert.Equal(4, transport.RequestCount);
        Assert.Null(catalog.Bindings);
        Assert.False(catalog.TryResolveDomainId(root.Ontology, out _));
        Assert.False(catalog.TryResolve(987655UL, out _));
    }

    [Fact]
    public async Task PreloadClosureAsync_cancellation_after_slot_reservation_leaves_only_the_complete_batch()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        using var cancellation = new CancellationTokenSource();
        var transport = new ArtifactTransport(bytes, hash);
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var slotStore = new InMemorySlotStore(() => cancellation.Cancel());
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new FixedPortableMaterializer(hash),
            new PlatformMicroBundleSlotIndex(slotStore));
        var root = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            hash);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => catalog.PreloadClosureAsync([root], cancellation.Token));

        var snapshot = slotStore.Read();
        Assert.Equal(1, snapshot.Revision);
        Assert.Equal(2, snapshot.Assignments.Count);
        Assert.Contains("workshop:portable/materializer-fixture", snapshot.Assignments.Keys);
        Assert.Contains("workshop:portable/dependency-fixture", snapshot.Assignments.Keys);
        Assert.Null(catalog.Bindings);
        Assert.False(catalog.TryResolveDomainId(root.Ontology, out _));
    }

    [Fact]
    public async Task PreloadClosureAsync_rejects_digestless_root_before_repository_access()
    {
        var transport = new ArtifactTransport([], string.Empty);
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new FixedPortableMaterializer(string.Empty),
            new PlatformMicroBundleSlotIndex(new InMemorySlotStore()));
        var root = new PortableMicroBundleReference("workshop:portable/materializer-fixture", "2.1.0");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => catalog.PreloadClosureAsync([root]));

        Assert.Contains("has no SHA-256 pin", error.Message);
        Assert.Equal(0, transport.RequestCount);
        Assert.Null(catalog.Bindings);
    }


    [Fact]
    public async Task PreloadClosureAsync_handles_a_dependency_cycle_without_retraversing_or_publishing_partial_bindings()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var transport = new ArtifactTransport(bytes, hash);
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new FixedPortableMaterializer(hash, dependencyCyclesToRoot: true),
            new PlatformMicroBundleSlotIndex(new InMemorySlotStore()));
        var root = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            hash);

        var bindings = await catalog.PreloadClosureAsync([root]);

        Assert.Equal(2, bindings.Bindings.Count);
        Assert.True(catalog.TryResolveDomainId(root.Ontology, out var rootDomainId));
        Assert.Equal(987655UL, rootDomainId);
        Assert.True(catalog.TryResolveDomainId("workshop:portable/dependency-fixture", out var dependencyDomainId));
        Assert.Equal(987656UL, dependencyDomainId);
        Assert.Equal(4, transport.RequestCount);
    }

    [Fact]
    public async Task PreloadClosureAsync_missing_transitive_artifact_bytes_does_not_publish_partial_bindings()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var transport = new ArtifactTransport(bytes, hash, missingArtifactStorageId: 701UL);
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new FixedPortableMaterializer(hash),
            new PlatformMicroBundleSlotIndex(new InMemorySlotStore()));
        var root = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            hash);

        var error = await Assert.ThrowsAsync<InvalidDataException>(
            () => catalog.PreloadClosureAsync([root]));

        Assert.Contains("identity binding points to a missing artifact", error.Message);
        Assert.Equal(4, transport.RequestCount);
        Assert.Null(catalog.Bindings);
        Assert.False(catalog.TryResolveDomainId(root.Ontology, out _));
        Assert.False(catalog.TryResolve(987655UL, out _));
    }

    [Fact]
    public async Task PreloadClosureAsync_rejects_runtime_dependency_projection_mismatch_before_publication()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var transport = new ArtifactTransport(bytes, hash);
        var repository = new RestMicroBundleRepository(new Uri("https://repository.example/"), transport);
        var slotStore = new InMemorySlotStore();
        var catalog = new RestPortableMicroBundleCatalog(
            repository,
            new FixedPortableMaterializer(hash, mismatchDependencyConfiguration: true),
            new PlatformMicroBundleSlotIndex(slotStore));
        var root = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            hash);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => catalog.PreloadClosureAsync([root]));

        Assert.Contains("runtime dependency request", error.Message);
        Assert.Null(catalog.Bindings);
        Assert.False(catalog.TryResolveDomainId(root.Ontology, out _));
        Assert.False(catalog.TryResolve(987655UL, out _));
        Assert.Empty(slotStore.Read().Assignments);
    }

    private sealed class FixedPortableMaterializer(
        string hash,
        bool returnMismatchedIdentity = false,
        bool dependencyCyclesToRoot = false,
        bool mismatchDependencyConfiguration = false) : IPortableMicroBundleArtifactMaterializer
    {
        public IPortableMicroBundle Materialize(
            MicroBundleArtifact artifact,
            PortableMicroBundleReference expectedIdentity)
        {
            if (!string.Equals(expectedIdentity.Sha256, artifact.Address.ContentHash, StringComparison.Ordinal))
                throw new InvalidOperationException("Test materializer received an artifact with a different digest.");

            return expectedIdentity.Ontology switch
            {
                "workshop:portable/materializer-fixture" => new CatalogRootBundle(
                    hash, returnMismatchedIdentity, mismatchDependencyConfiguration),
                "workshop:portable/dependency-fixture" => new CatalogDependencyBundle(hash, dependencyCyclesToRoot),
                _ => throw new InvalidOperationException("Unknown test portable identity.")
            };
        }
    }

    private sealed class ThrowOnceMaterializer(string hash) : IPortableMicroBundleArtifactMaterializer
    {
        private readonly FixedPortableMaterializer _inner = new(hash);
        private int _attempts;

        public IPortableMicroBundle Materialize(
            MicroBundleArtifact artifact,
            PortableMicroBundleReference expectedIdentity)
        {
            if (Interlocked.Increment(ref _attempts) == 1)
                throw new InvalidOperationException("transient materializer fixture failure");

            return _inner.Materialize(artifact, expectedIdentity);
        }
    }

    private sealed class CatalogRootBundle(
        string hash,
        bool returnMismatchedIdentity = false,
        bool mismatchDependencyConfiguration = false) : IPortableMicroBundle
    {
        private static readonly byte[] Configuration = [4, 8, 15, 16, 23, 42];

        public MicroBundleDescriptor Descriptor { get; } = new(
            987655,
            "2.1.0",
            [MicroBundleDependency.Pinned(987656, "3.0.0")]);
        public ulong Id => Descriptor.Id;
        public PortableMicroBundleReference PortableIdentity { get; } =
            new(returnMismatchedIdentity ? "workshop:portable/wrong-fixture" : "workshop:portable/materializer-fixture", "2.1.0");
        public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies { get; } =
            Array.AsReadOnly(new[]
            {
                new PortableMicroBundleDependency(
                    new PortableMicroBundleReference(
                        "workshop:portable/dependency-fixture",
                        "3.0.0",
                        hash),
                    Configuration)
            });
        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
            Array.AsReadOnly(new[]
            {
                MicroBundleDependencyRequest.Pinned(
                    987656,
                    "3.0.0",
                    mismatchDependencyConfiguration ? new byte[] { 0 } : Configuration)
            });

        public void Load(IMicroBundleLoadContext context) { }
        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex) => false;
    }

    private sealed class CatalogDependencyBundle(string hash, bool dependencyCyclesToRoot) : IPortableMicroBundle
    {
        private static readonly byte[] Configuration = [4, 8, 15, 16, 23, 42];

        public MicroBundleDescriptor Descriptor { get; } = new(
            987656,
            "3.0.0",
            dependencyCyclesToRoot
                ? [MicroBundleDependency.Pinned(987655, "2.1.0")]
                : Array.Empty<MicroBundleDependency>());
        public ulong Id => Descriptor.Id;
        public PortableMicroBundleReference PortableIdentity { get; } =
            new("workshop:portable/dependency-fixture", "3.0.0");
        public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies { get; } =
            dependencyCyclesToRoot
                ? Array.AsReadOnly(new[]
                {
                    new PortableMicroBundleDependency(
                        new PortableMicroBundleReference(
                            "workshop:portable/materializer-fixture",
                            "2.1.0",
                            hash),
                        Configuration)
                })
                : Array.Empty<PortableMicroBundleDependency>();
        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
            dependencyCyclesToRoot
                ? Array.AsReadOnly(new[]
                {
                    MicroBundleDependencyRequest.Pinned(987655, "2.1.0", Configuration)
                })
                : Array.Empty<MicroBundleDependencyRequest>();

        public void Load(IMicroBundleLoadContext context) { }
        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex) => false;
    }

    private sealed class ArtifactTransport(
        byte[] bytes,
        string hash,
        Action<int>? afterRequest = null,
        ulong? missingArtifactStorageId = null,
        Func<int, Task>? afterRequestAsync = null) : IRestTransport
    {
        public int RequestCount { get; private set; }

        public async Task<RestResponse> SendAsync(RestRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            RequestCount++;
            afterRequest?.Invoke(RequestCount);
            if (afterRequestAsync is not null)
                await afterRequestAsync(RequestCount).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();

            if (request.Uri.AbsolutePath.EndsWith("/api/microbundles/identity", StringComparison.Ordinal))
            {
                var query = ParseQuery(request.Uri.Query);
                var ontology = query["ontology"];
                var version = query["version"];
                var storageId = ontology == "workshop:portable/materializer-fixture" ? 700UL : 701UL;
                return Ok(JsonSerializer.Serialize(new
                {
                    ontology,
                    version,
                    contentHash = hash,
                    bundleId = storageId
                }));
            }

            if (request.Uri.AbsolutePath.Contains("/api/microbundles/", StringComparison.Ordinal))
            {
                var segments = request.Uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
                var storageId = ulong.Parse(segments[^3], System.Globalization.CultureInfo.InvariantCulture);
                var version = Uri.UnescapeDataString(segments[^2]);
                if (missingArtifactStorageId == storageId)
                    return new RestResponse(
                        404,
                        "Not Found",
                        new Dictionary<string, string>(),
                        string.Empty);

                return Ok(JsonSerializer.Serialize(new
                {
                    bundleId = storageId,
                    version,
                    contentHash = hash,
                    contentBase64 = Convert.ToBase64String(bytes)
                }));
            }

            return new RestResponse(
                404,
                "Not Found",
                new Dictionary<string, string>(),
                string.Empty);
        }

        private static Dictionary<string, string> ParseQuery(string query) =>
            query.TrimStart('?')
                .Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split('=', 2))
                .ToDictionary(
                    pair => Uri.UnescapeDataString(pair[0]),
                    pair => Uri.UnescapeDataString(pair.Length > 1 ? pair[1] : string.Empty),
                    StringComparer.Ordinal);

        private static RestResponse Ok(string body) =>
            new(200, "OK", new Dictionary<string, string>(), body);
    }

    private sealed class InMemorySlotStore(Action? afterWrite = null) : IPlatformMicroBundleSlotStore
    {
        private PlatformMicroBundleSlotSnapshot _snapshot =
            new(0, new Dictionary<string, PlatformMicroBundleSlot>(StringComparer.Ordinal));

        public PlatformMicroBundleSlotSnapshot Read() => _snapshot;

        public bool TryWrite(
            long expectedRevision,
            PlatformMicroBundleSlotSnapshot replacement,
            out PlatformMicroBundleSlotSnapshot current)
        {
            if (_snapshot.Revision != expectedRevision)
            {
                current = _snapshot;
                return false;
            }

            _snapshot = replacement;
            current = _snapshot;
            afterWrite?.Invoke();
            return true;
        }
    }
}

#endif
