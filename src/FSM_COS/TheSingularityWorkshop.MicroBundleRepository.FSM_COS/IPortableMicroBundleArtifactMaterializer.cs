#if WORKSHOP_USE_REPOSITORY_SOURCES
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.MicroBundleRepository.Core;

namespace TheSingularityWorkshop.MicroBundleRepository.FSM_COS;

/// <summary>
/// Materializes a portable MicroBundle without requiring its Domain runtime ID in advance.
/// </summary>
/// <remarks>
/// The materialized bundle supplies its own Domain-owned numeric ID. The caller must
/// independently allocate a platform-local slot and record the explicit binding.
/// Repository-local storage IDs are never returned through this contract.
/// </remarks>
public interface IPortableMicroBundleArtifactMaterializer
{
    /// <summary>
    /// Materializes exactly one portable bundle whose ontology and exact version match
    /// the requested reference. The artifact bytes must already have passed repository
    /// SHA-256 verification.
    /// </summary>
    IPortableMicroBundle Materialize(
        MicroBundleArtifact artifact,
        PortableMicroBundleReference expectedIdentity);
}
#endif
