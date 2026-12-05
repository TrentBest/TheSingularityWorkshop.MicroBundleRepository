using System.Reflection;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.MicroBundleRepository.Core;

namespace TheSingularityWorkshop.MicroBundleRepository.FSM_COS;

/// <summary>
/// Materializes a MicroBundle from an artifact whose content is a managed .NET assembly.
/// </summary>
/// <remarks>
/// The repository verifies the artifact hash before this boundary is reached.
/// The expected runtime ID is independent of the repository-local storage ID.
/// Loading the assembly executes its code in-process; callers must restrict this materializer
/// to trusted publishers. Hash verification is integrity, not code safety or sandboxing.
/// </remarks>
public sealed class AssemblyMicroBundleArtifactMaterializer :
    IMicroBundleArtifactMaterializer
#if WORKSHOP_USE_REPOSITORY_SOURCES
    , IPortableMicroBundleArtifactMaterializer
#endif
{
    public IMicroBundle Materialize(MicroBundleArtifact artifact, ulong expectedRuntimeId)
    {
        ArgumentNullException.ThrowIfNull(artifact);
        if (expectedRuntimeId == 0)
            throw new ArgumentOutOfRangeException(nameof(expectedRuntimeId));

        var candidates = GetLoadableTypes(LoadAssembly(artifact))
            .Where(type =>
                type is { IsAbstract: false, IsInterface: false } &&
                typeof(IMicroBundle).IsAssignableFrom(type) &&
                type.GetConstructor(Type.EmptyTypes) is not null)
            .Select(type => Activator.CreateInstance(type))
            .OfType<IMicroBundle>()
            .Where(bundle =>
                bundle.Id == expectedRuntimeId &&
                bundle.Descriptor.Id == expectedRuntimeId)
            .ToArray();

        return candidates.Length switch
        {
            1 => candidates[0],
            0 => throw new InvalidOperationException(
                $"Assembly artifact {artifact.Address} does not contain a public parameterless MicroBundle with runtime ID {expectedRuntimeId}."),
            _ => throw new InvalidOperationException(
                $"Assembly artifact {artifact.Address} contains multiple MicroBundles with runtime ID {expectedRuntimeId}.")
        };
    }

#if WORKSHOP_USE_REPOSITORY_SOURCES
    /// <inheritdoc />
    public IPortableMicroBundle Materialize(
        MicroBundleArtifact artifact,
        PortableMicroBundleReference expectedIdentity)
    {
        ArgumentNullException.ThrowIfNull(artifact);
        if (!expectedIdentity.IsValid)
            throw new ArgumentException("A valid portable MicroBundle identity is required.", nameof(expectedIdentity));

        if (!string.Equals(artifact.Address.Version, expectedIdentity.Version, StringComparison.Ordinal))
            throw new InvalidOperationException(
                $"Artifact {artifact.Address} does not match exact portable version '{expectedIdentity.Version}'.");

        if (expectedIdentity.Sha256 is not null &&
            !string.Equals(expectedIdentity.Sha256, artifact.Address.ContentHash, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Artifact {artifact.Address} does not match the SHA-256 pinned by portable identity '{expectedIdentity.Ontology}'.");
        }

        var candidates = GetLoadableTypes(LoadAssembly(artifact))
            .Where(type =>
                type is { IsAbstract: false, IsInterface: false } &&
                typeof(IPortableMicroBundle).IsAssignableFrom(type) &&
                type.GetConstructor(Type.EmptyTypes) is not null)
            .Select(type => Activator.CreateInstance(type))
            .OfType<IPortableMicroBundle>()
            .Where(bundle =>
                bundle.PortableIdentity.IsValid &&
                string.Equals(bundle.PortableIdentity.Ontology, expectedIdentity.Ontology, StringComparison.Ordinal) &&
                string.Equals(bundle.PortableIdentity.Version, expectedIdentity.Version, StringComparison.Ordinal) &&
                (bundle.PortableIdentity.Sha256 is null ||
                 string.Equals(bundle.PortableIdentity.Sha256, artifact.Address.ContentHash, StringComparison.Ordinal)) &&
                bundle.Id != 0 &&
                bundle.Descriptor.Id == bundle.Id &&
                string.Equals(bundle.Descriptor.Version, expectedIdentity.Version, StringComparison.Ordinal))
            .ToArray();

        return candidates.Length switch
        {
            1 => candidates[0],
            0 => throw new InvalidOperationException(
                $"Assembly artifact {artifact.Address} does not contain exactly one public parameterless portable MicroBundle matching '{expectedIdentity.Ontology}' version '{expectedIdentity.Version}' and the verified artifact digest."),
            _ => throw new InvalidOperationException(
                $"Assembly artifact {artifact.Address} contains multiple portable MicroBundles matching '{expectedIdentity.Ontology}' version '{expectedIdentity.Version}'.")
        };
    }
#endif

    private static Assembly LoadAssembly(MicroBundleArtifact artifact)
    {
        try
        {
            return Assembly.Load(artifact.Content.ToArray());
        }
        catch (BadImageFormatException exception)
        {
            throw new InvalidOperationException(
                $"Artifact {artifact.Address} does not contain a valid managed .NET assembly.",
                exception);
        }
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            throw new InvalidOperationException(
                $"Assembly '{assembly.FullName}' could not load all of its types; refusing partial MicroBundle discovery.",
                exception);
        }
    }
}
