# MicroBundle Repository Architecture

The repository is the durable supply boundary for MicroBundle artifacts.

It does **not** define capability semantics, choose dependency meaning, compose bundles, arbitrate dependencies, execute a runtime, host Experiences, or provide query/database semantics.

## Boundary

```text
MicroBundleDomain
  capability ontology + exact-version declarations
          |
          v
Experience / published portable manifest
  ontology + version (+ SHA-256 where supplied/required)
          |
          v
   platform-local cache / FSM_COS
  ontology -> local runtime slot
          |
          | missing exact artifact revision
          v
MicroBundleRepository
  portable identity -> private storage address
  verify immutable bytes -> deliver
          |
          v
 filesystem / Azure / REST transport
          |
          v
 verified immutable artifact bytes
          |
          v
 host materializer / FSM_COS
  dependency closure, projection validation,
  atomic staging, composition and arbitration
          |
          v
   RuntimeAssembly
          |
          v
    FSM_Execution
   execution boundaries
   nested execution
```

The repository is a supply and integrity boundary. The platform cache and FSM_COS own local resolution and composition; FSM_Execution owns execution boundaries.

## Artifact identity

An immutable artifact revision has the portable identity:

```text
(canonical ontology, exact version, SHA-256)
```

The repository maps that identity to its existing repository-local address:

```text
MicroBundleArtifactAddress(localBundleId, version, contentHash)
```

The local numeric ID is allocated by one repository. It is a storage locator, not a globally portable MicroBundle identity, and must not be authored into an Experience manifest. A Repository A handle is not meaningful in Repository B unless that repository independently allocates its own binding. The current REST identity-binding DTO returns this repository-scoped `BundleId` alongside ontology, version, and digest so callers can use the repository's numeric compatibility routes; it is an opaque local locator, not a secret and not a portable identifier. Consumers must retain the portable tuple as the cross-repository reference.

Do not silently substitute this repository-local address for the existing domain/runtime identity in `MicroBundleDescriptor.Id` or `MicroBundleDependencyRequest.BundleId`. These are three distinct namespaces:

- **Portable revision identity:** canonical ontology + exact version + SHA-256.
- **Repository storage address:** repository-private numeric locator for verified bytes.
- **Platform runtime index / Domain object identity:** platform-local FSM_COS slot and the existing Domain numeric object identity, explicitly reconciled by the materialization adapter.

The source-integrated FSM_COS adapter now resolves digest-pinned roots and transitive dependencies through the complete `IMicroBundleIdentityRepository.ResolveAsync(MicroBundleArtifactIdentity)` tuple. It materializes portable bundles, allocates platform-local ontology slots, records the explicit slot ↔ Domain-ID relationship, validates dependency and configuration projections, and publishes its in-memory catalog generation only after the full closure passes. The legacy numeric catalog remains available as a compatibility path. This portable adapter is source-integration-only and is not claimed as a released package surface.

The adapter currently rejects digestless roots and dependencies. A trusted resolver for a declaration containing only canonical ontology + exact version is a **proposed cross-repository contract**, not an implemented endpoint: it may select only one immutable revision and must return its SHA-256; zero matches is not found, and multiple distinct digests are ambiguous and fail closed. No inventory ordering, timestamps, arbitrary selection, or implicit `latest` is permitted. Domain owns declaration semantics, Repository owns exact revision resolution and byte verification, and FSM_COS owns dependency closure and platform-local slots. See [Repository issue #24](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/24), [MicroBundleDomain issue #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28), and [FSM_COS issue #51](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/51).

The SHA-256 is not merely metadata. The repository computes it from supplied bytes and verifies the immutable artifact before exposing a binding. It proves byte identity, not publisher authenticity or execution safety.

## Azure layout and durable identity index

The Azure adapter uses a private Blob container for immutable artifact bytes and a separate durable identity index. The portable identity is not encoded as a globally meaningful numeric ID in the blob path.

```text
microbundles/
├── identity/
│   ├── identity-bindings.json
│   └── reservations/
│       └── {repositoryLocalId}
└── artifacts/
    └── {repositoryLocalId}/
        └── {version}/
            └── {sha256}.bundle
```

For an ontology-addressed write, the adapter computes SHA-256 from the supplied bytes, allocates a repository-local numeric ID, writes the immutable artifact first, and then conditionally commits the `(ontology, exact version, SHA-256) -> local ID` binding using Azure ETag conditions. Competing writers re-read and retry against the latest index snapshot. ID reservation blobs prevent a numeric write and a portable-identity allocation from claiming the same local ID.

If the index commit fails after the immutable artifact write, an unreferenced artifact blob may remain; no portable binding is exposed until the artifact exists and the conditional index update succeeds. The index is a purpose-built identity-binding record, not a general-purpose query database or dependency catalog.

The filesystem adapter provides the corresponding durable identity-binding file and exclusive lock-file coordination. Both adapters keep repository-local IDs private to that repository. The artifact path remains deterministic once a local address is resolved.

## What Azure does not do

Azure Blob Storage does not:

- resolve MicroBundle dependencies
- arbitrate bundles
- decide Experience composition
- maintain RuntimeAssembly state
- become the MicroBundle catalog
- become a general-purpose application database

Those concerns belong elsewhere in the architecture.

## Artifact representation and materialization

The repository contract is deliberately format-agnostic. It stores, retrieves, and verifies opaque bytes addressed by portable revision identity and the repository's private storage address. It does not define a MicroBundle executable format or require a serialization or runtime-loading package.

A host may choose to interpret the returned bytes as a compiled assembly, a serialized document, or another representation. That interpretation belongs after repository retrieval, in a host-owned adapter. The current Workshop assembly materializer is kept in the separate FSM_COS integration package rather than Core, the storage adapters, or the REST transport package.

```text
portable artifact identity + opaque bytes
                  |
                  v
       repository / transport
                  |
                  v
        verified immutable bytes
                  |
                  v
       host-specific materializer
                  |
                  v
          FSM_COS composition
                  |
                  v
           FSM_Execution
```

A matching SHA-256 proves that the bytes match the requested content identity; it does **not** prove that the payload is trustworthy or safe to execute. Hosts must apply publisher trust and execution-isolation policy before loading executable content. The current assembly materializer's default load-context behavior remains a separate runtime-isolation concern, not a reason to move materialization into the repository.

## Simulation-scale artifact delivery

See [Artifact Delivery at Simulation Scale](SIMULATION_SCALE.md) for the distinction between immutable capability artifacts and high-frequency simulation state, including integrity, materialization, caching, and checkpoint boundaries.

## Experience artifacts

Experiences use the same durable delivery pattern without coupling storage to the WebForge Experience model.

```text
Published Experience definition / publication pointer
          |
          v
IExperienceRepository + IExperienceCatalog
          |
          v
filesystem / Azure storage
          |
          v
verified opaque Experience bytes
          |
          v
host-owned manifest interpretation and activation
          |
          v
FSM_COS dependency closure / composition
          |
          v
FSM_Execution
```

Experience artifact identity is:

- Experience ID
- explicit version
- SHA-256 content identity

The Azure layout is:

```text
experiences/
└── artifacts/
    └── {experienceId}/
        └── {version}/
            └── {sha256}.experience
```

The repository stores opaque serialized bytes. It does not own IExperience, GUI behavior, MicroBundle execution, or composition policy. This keeps published Experience storage usable by WebForge and other hosts.

The REST package separates the read-only `RestExperienceClient` from the typed `RestExperiencePublisher`. The publisher transports an existing `ExperienceArtifact`, sends the Workshop publisher credential, and verifies exact artifact and publication-pointer readback. It does not serialize, deserialize, or prescribe the Experience payload; that contract belongs to the producer/host.

Local REST tests prove the upload → publish → lookup → retrieve → unpublish lifecycle and retained immutable bytes. The REST host rejects declared oversized Experience uploads before JSON/Base64 binding; the streaming request-body cap is applied where the hosting server supports it. Azure adapter behavior is covered by source/tests, but live Azure operational proof and deployed Kestrel/proxy/chunked-body verification remain open.

A published Experience can be stored, retrieved, and read back; **end-to-end portable Experience manifest interpretation, FSM_COS activation, and host lifecycle integration are not yet claimed complete**. Publication pointers remain separate from immutable artifact identity, and public retrieval is read-only. Mutation requires the Workshop publisher authorization boundary.

The Local filesystem implementation and its consistency limits are documented in [Local Experience artifact providers](LOCAL_EXPERIENCE_PROVIDERS.md). It uses create-only immutable artifact files and a separately locked, last-writer-wins publication pointer; it does not claim compare-and-swap semantics or parent-directory fsync durability.


## Federation boundary and current scope

The Core contract can be implemented by independently operated repositories, but that interoperability does not itself create a federation service. The current repository does not provide a federated directory, source admission, trust/licensing policy, cross-repository routing, or failover. Those responsibilities belong to a separate federation/governance layer. See [Repository federation: boundary and implementation status](FEDERATION_STATUS.md) for the explicit implemented-versus-proposed boundary.
