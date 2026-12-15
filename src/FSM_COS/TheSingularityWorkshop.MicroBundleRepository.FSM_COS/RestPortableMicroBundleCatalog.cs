#if WORKSHOP_USE_REPOSITORY_SOURCES
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.Rest;

namespace TheSingularityWorkshop.MicroBundleRepository.FSM_COS;

/// <summary>
/// Resolves a digest-pinned portable dependency closure, materializes it, and publishes
/// explicit platform-slot-to-Domain-ID bindings as one in-memory catalog generation.
/// </summary>
/// <remarks>
/// This first portable REST path deliberately requires SHA-256 on every root and transitive
/// dependency. It never selects an artifact from an inventory page or guesses a digest.
/// Repository resolution verifies the immutable bytes; the materializer independently checks
/// the requested portable identity. Slot assignments are platform-local and are persisted
/// separately from Repository addresses and Domain runtime IDs.
/// </remarks>
public sealed class RestPortableMicroBundleCatalog : IMicroBundleCatalog
{
    private readonly RestMicroBundleRepository _repository;
    private readonly IPortableMicroBundleArtifactMaterializer _materializer;
    private readonly PlatformMicroBundleSlotIndex _slotIndex;
    private readonly object _gate = new();
    private IReadOnlyDictionary<ulong, IMicroBundle> _loaded =
        new Dictionary<ulong, IMicroBundle>();
    private PlatformMicroBundleDomainBindingSet? _bindings;
    private bool _preloadInProgress;

    public RestPortableMicroBundleCatalog(
        RestMicroBundleRepository repository,
        IPortableMicroBundleArtifactMaterializer materializer,
        PlatformMicroBundleSlotIndex slotIndex)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _materializer = materializer ?? throw new ArgumentNullException(nameof(materializer));
        _slotIndex = slotIndex ?? throw new ArgumentNullException(nameof(slotIndex));
    }

    /// <summary>Gets the published binding set after a successful preload.</summary>
    public PlatformMicroBundleDomainBindingSet? Bindings
    {
        get
        {
            lock (_gate)
                return _bindings;
        }
    }

    /// <summary>
    /// Resolves and stages the complete transitive portable closure. Nothing becomes visible
    /// through this catalog until every artifact is verified, materialized, mapped, and its
    /// portable dependency projection has passed validation.
    /// </summary>
    public async Task<PlatformMicroBundleDomainBindingSet> PreloadClosureAsync(
        IEnumerable<PortableMicroBundleReference> rootReferences,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rootReferences);
        var roots = rootReferences.ToArray();
        if (roots.Length == 0)
            throw new ArgumentException("At least one portable root reference is required.", nameof(rootReferences));

        lock (_gate)
        {
            if (_preloadInProgress || _bindings is not null || _loaded.Count != 0)
                throw new InvalidOperationException(
                    "This portable catalog is already staging or contains a published closure. Use an isolated catalog to stage another Experience.");

            _preloadInProgress = true;
        }

        try
        {
            return await PreloadClosureCoreAsync(roots, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            lock (_gate)
                _preloadInProgress = false;
        }
    }

    private async Task<PlatformMicroBundleDomainBindingSet> PreloadClosureCoreAsync(
        PortableMicroBundleReference[] roots,
        CancellationToken cancellationToken)
    {
        var pending = new Queue<PortableMicroBundleReference>(roots);
        var revisionsByOntology = new Dictionary<string, PortableMicroBundleReference>(StringComparer.Ordinal);
        var staged = new Dictionary<string, (PortableMicroBundleReference Reference, IMicroBundle Bundle, string VerifiedSha256)>(StringComparer.Ordinal);

        while (pending.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var reference = pending.Dequeue();
            if (!reference.IsValid)
                throw new InvalidOperationException("The portable dependency closure contains an invalid reference.");
            if (reference.Sha256 is null)
                throw new InvalidOperationException(
                    $"Portable reference '{reference.Ontology}' version '{reference.Version}' has no SHA-256 pin. " +
                    "Digestless catalog selection is not enabled for this materialization path.");

            if (revisionsByOntology.TryGetValue(reference.Ontology, out var previous))
            {
                if (previous != reference)
                    throw new InvalidOperationException(
                        $"The portable closure requests conflicting immutable revisions for ontology '{reference.Ontology}'.");
                continue;
            }
            revisionsByOntology.Add(reference.Ontology, reference);

            var identity = new MicroBundleArtifactIdentity(
                reference.Ontology,
                reference.Version,
                reference.Sha256);
            var resolution = await _repository.ResolveArtifactAsync(identity, cancellationToken);
            if (resolution is null)
                throw new InvalidOperationException(
                    $"The Repository has no immutable artifact binding for '{reference.Ontology}' version '{reference.Version}'.");

            var repositoryBinding = resolution.Binding;
            var artifact = resolution.Artifact;
            if (repositoryBinding.Identity != identity ||
                !string.Equals(repositoryBinding.Address.Version, reference.Version, StringComparison.Ordinal) ||
                !string.Equals(repositoryBinding.Address.ContentHash, reference.Sha256, StringComparison.Ordinal))
                throw new InvalidOperationException(
                    $"The Repository returned an artifact binding that differs from portable reference '{reference.Ontology}'.");

            if (!string.Equals(artifact.Address.Version, reference.Version, StringComparison.Ordinal) ||
                !string.Equals(artifact.Address.ContentHash, reference.Sha256, StringComparison.Ordinal))
                throw new InvalidOperationException(
                    $"The downloaded Repository artifact does not match portable reference '{reference.Ontology}'.");

            var portable = _materializer.Materialize(artifact, reference);
            ArgumentNullException.ThrowIfNull(portable);

            // Materializers are an extension boundary: independently verify that the object
            // they return actually declares the portable identity that was resolved.
            var materializedIdentity = portable.PortableIdentity;
            if (!string.Equals(materializedIdentity.Ontology, reference.Ontology, StringComparison.Ordinal) ||
                !string.Equals(materializedIdentity.Version, reference.Version, StringComparison.Ordinal) ||
                (materializedIdentity.Sha256 is not null &&
                 !string.Equals(materializedIdentity.Sha256, artifact.Address.ContentHash, StringComparison.Ordinal)))
                throw new InvalidOperationException(
                    $"Materialized bundle identity does not match portable reference '{reference.Ontology}'.");

            if (portable.Id == 0 || portable.Descriptor.Id != portable.Id ||
                !string.Equals(portable.Descriptor.Version, reference.Version, StringComparison.Ordinal))
                throw new InvalidOperationException(
                    $"Materialized portable bundle '{reference.Ontology}' has an invalid Domain ID or exact version.");

            staged.Add(reference.Ontology, (reference, portable, artifact.Address.ContentHash));

            var dependencies = portable.PortableDependencies
                ?? throw new InvalidOperationException(
                    $"Portable MicroBundle '{reference.Ontology}' returned no dependency declarations.");
            foreach (var dependency in dependencies)
            {
                if (!dependency.IsValid)
                    throw new InvalidOperationException(
                        $"Portable MicroBundle '{reference.Ontology}' declares an invalid dependency.");
                if (dependency.Reference.Sha256 is null)
                    throw new InvalidOperationException(
                        $"Portable MicroBundle '{reference.Ontology}' has digestless dependency '{dependency.Reference.Ontology}'.");
                pending.Enqueue(dependency.Reference);
            }
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Validate the complete portable closure before mutating the durable platform slot
        // index. Provisional, unique slots are sufficient here because dependency projection
        // depends on ontology and Domain-ID bindings, not the eventual platform-local numbers.
        var provisionalBindings = new List<PlatformMicroBundleDomainBinding>(staged.Count);
        ulong provisionalSlot = 1;
        foreach (var entry in staged.Values)
        {
            cancellationToken.ThrowIfCancellationRequested();
            provisionalBindings.Add(new PlatformMicroBundleDomainBinding(
                entry.Reference.Ontology,
                new PlatformMicroBundleSlot(provisionalSlot++),
                entry.Bundle.Id,
                entry.Bundle,
                entry.Reference.Version,
                entry.VerifiedSha256));
        }

        var provisionalBindingSet = new PlatformMicroBundleDomainBindingSet(provisionalBindings);
        provisionalBindingSet.ValidatePortableDependencyProjection(
            staged.Values.Select(entry => entry.Bundle));

        // Reserve the complete validated closure in one durable snapshot write. A
        // cancellation or persistence failure must not leave only a prefix of the
        // candidate's new ontology-to-slot assignments behind.
        cancellationToken.ThrowIfCancellationRequested();
        var slots = _slotIndex.ResolveOrAssignMany(staged.Keys);
        var bindings = new List<PlatformMicroBundleDomainBinding>(staged.Count);
        foreach (var entry in staged.Values)
        {
            bindings.Add(new PlatformMicroBundleDomainBinding(
                entry.Reference.Ontology,
                slots[entry.Reference.Ontology],
                entry.Bundle.Id,
                entry.Bundle,
                entry.Reference.Version,
                entry.VerifiedSha256));
        }

        var bindingSet = new PlatformMicroBundleDomainBindingSet(bindings);
        var loaded = staged.Values.ToDictionary(entry => entry.Bundle.Id, entry => entry.Bundle);
        lock (_gate)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_bindings is not null || _loaded.Count != 0)
                throw new InvalidOperationException(
                    "This portable catalog already contains a published closure. Use an isolated catalog to stage another Experience.");

            _loaded = loaded;
            _bindings = bindingSet;
        }

        return bindingSet;
    }

    /// <summary>Resolves the Domain runtime ID explicitly bound to a portable ontology.</summary>
    public bool TryResolveDomainId(string canonicalOntology, out ulong domainBundleId)
    {
        lock (_gate)
        {
            if (_bindings is not null &&
                _bindings.TryGetByOntology(canonicalOntology, out var binding) &&
                binding is not null)
            {
                domainBundleId = binding.DomainBundleId;
                return true;
            }
        }

        domainBundleId = 0;
        return false;
    }

    public bool TryResolve(ulong bundleId, string version, out IMicroBundle? bundle)
    {
        lock (_gate)
        {
            if (_loaded.TryGetValue(bundleId, out bundle) &&
                string.Equals(bundle.Descriptor.Version, version, StringComparison.Ordinal))
                return true;

            bundle = null;
            return false;
        }
    }

    public bool TryResolve(ulong bundleId, out IMicroBundle? bundle)
    {
        lock (_gate)
            return _loaded.TryGetValue(bundleId, out bundle);
    }
}
#endif
