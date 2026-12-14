# MicroBundleRepository.FSM_COS

FSM_COS integration adapters for artifacts delivered by MicroBundleRepository.

This package is deliberately separate from the Core, storage, and REST delivery packages. It owns the composition-facing bridge:

- maps an explicit **runtime MicroBundle ID** to a **repository-local artifact address** on the legacy numeric path;
- retrieves and verifies artifact bytes through the REST repository client;
- materializes the expected runtime MicroBundle;
- preloads the exact-version dependency closure before synchronous FSM_COS catalog access.

## Identity boundary

The legacy adapter accepts an explicit mapping:

```text
runtime/domain ID -> MicroBundleArtifactAddress(repository-local storage ID, version, SHA-256)
```

The key and the address's `BundleId` are intentionally independent. The adapter verifies the materialized bundle's `IMicroBundle.Id` and `MicroBundleDescriptor.Id` against the runtime key. It never assumes the repository's local storage handle is the runtime identity.

The source of the runtime-to-portable mapping remains owned by the Domain/host integration contract. See [MicroBundleDomain issue #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28).

## Portable source-integration path

When the ecosystem is built with `WorkshopUseRepositorySources=true`, the additive `RestPortableMicroBundleCatalog` path is available:

1. A root is supplied as canonical ontology + exact version + SHA-256.
2. The catalog calls `RestMicroBundleRepository.ResolveArtifactAsync` for that complete tuple; it does not enumerate inventory or choose an arbitrary revision.
3. The REST adapter resolves the durable binding and returns it together with the artifact fetched for verification. `MicroBundleArtifact` validates the downloaded bytes against the requested SHA-256, and the catalog reuses those same bytes for materialization—there is one identity lookup and one artifact-payload fetch per closure member, not a second download.
4. `IPortableMicroBundleArtifactMaterializer` discovers the bundle's Domain-owned numeric ID from the materialized `IPortableMicroBundle`; no numeric ID is supplied in advance.
5. The catalog validates the complete portable dependency projection against provisional, non-persistent slot values, including both Domain numeric dependency projections, exact versions, and configuration bytes.
6. Only after that validation passes does FSM_COS independently allocate stable platform-local ontology slots, record the explicit slot ↔ Domain ID bindings, and publish the staged catalog generation.

The portable catalog exposes `TryResolveDomainId(ontology, out domainId)` for hosts that still need to construct the numeric compatibility `RuntimeManifest`. For the direct repository-source path, pass the portable roots and returned `Bindings` to FSM_COS as a `PortableRuntimeManifest` through `FsmCos.ExecutePortable`; the caller no longer performs the ontology-to-Domain-ID translation. The catalog implements the existing `IMicroBundleCatalog` after preload, preserving the current composition kernel.

**Fail-closed boundary:** this first slice requires SHA-256 on every root and transitive dependency. Digestless resolution is intentionally rejected; there is no inventory-order fallback. Conflicting revisions for one ontology, missing artifacts, identity/version/hash mismatches, duplicate Domain IDs, unbound dependencies, and dependency-projection mismatches abort before the staged catalog is published.

The portable interface and catalog are source-integration-only for now because the released Domain/FSM_COS package surface does not yet contain the required development contracts. This does not change the existing package-consumer path or authorize a NuGet release.

Dependency-projection and duplicate-Domain-ID failures are detected before any persistent slot assignment is written. Slot allocation itself is still a sequence of individually durable compare-and-swap writes rather than one batch transaction; cancellation or a storage failure during that short allocation phase can leave unused slots reserved. In all cases, no partially materialized catalog generation is published or activated. A future batch slot transaction can tighten the remaining persistence boundary.

The REST identity resolver exposes `ResolveArtifactAsync`, which returns the verified `MicroBundleIdentityBinding` and its `MicroBundleArtifact` together. The portable catalog consumes that result directly, avoiding a duplicate artifact-payload transfer while preserving the `MicroBundleArtifact` SHA-256 validation. The REST-specific regression verifies the two-request identity-plus-payload exchange; the two-artifact closure regression verifies four total requests rather than the former six.

## Assembly materialization

`AssemblyMicroBundleArtifactMaterializer` is a starter implementation for artifacts whose content is a managed .NET assembly. Other artifact formats can provide another materializer.

Assembly loading uses the default .NET load context in this initial adapter. **Materialization executes bundle code in-process with the host's privileges. Only materialize artifacts from trusted publishers; SHA-256 proves byte integrity, not code safety or publisher identity, and the Workshop publisher key is not a sandbox.** Unloadable per-Experience isolation and dependency resolver policy remain separate lifecycle work.

## Usage

For the legacy numeric path, construct a `RestMicroBundleCatalog` with a REST repository client, an explicit runtime-ID-to-repository-address map, and a materializer. Call `PreloadClosureAsync` before handing the catalog to synchronous FSM_COS composition.

For the portable source-integration path, construct a `RestPortableMicroBundleCatalog` with a REST repository client, portable materializer, and persistent `PlatformMicroBundleSlotIndex`. Call `PreloadClosureAsync` with digest-pinned portable roots, obtain its `Bindings`, and pass the catalog plus binding set to FSM_COS composition.

This package does not own artifact storage, publisher authorization, semantic identity allocation, or Experience publication policy.
