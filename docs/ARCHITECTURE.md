# MicroBundle Repository Architecture

The repository is the durable supply boundary for MicroBundle artifacts.

It does **not** compose bundles, arbitrate dependencies, execute a runtime, host Experiences, or provide query/database semantics.

## Boundary

```text
Experience / published manifest
          |
          v
   local bundle cache
          |
          | missing artifact
          v
IMicroBundleRepository
          |
          v
Azure Blob Storage
          |
          v
 verified artifact bytes
          |
          v
       FSM_COS
   dependency closure
   load once
   arbitration
   convergence
          |
          v
   RuntimeAssembly
          |
          v
    FSM_Execution
   execution boundaries
   nested execution
```

## Artifact identity

An immutable artifact revision has the portable identity:

```text
(ontology, exact version, SHA-256)
```

The repository maps that identity to its existing repository-local address:

```text
MicroBundleArtifactAddress(localBundleId, version, contentHash)
```

The local numeric ID is allocated by one repository. It is a storage locator, not a globally portable MicroBundle identity, and must not be authored into an Experience manifest.

Do not silently substitute this repository-local address for the existing domain/runtime identity in `MicroBundleDescriptor.Id` or `MicroBundleDependencyRequest.BundleId`. The repository binding establishes portable-revision-to-storage-address mapping; it does not, by itself, establish the mapping to the domain/runtime ID used by FSM_COS dependency closure.

That cross-boundary contract remains tracked in [MicroBundleDomain issue #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28). Until the contract and its consumer tests are complete, treat portable artifact identity, repository-local storage address, and domain/runtime identity as distinct values.

The SHA-256 is not merely metadata. The repository computes it from supplied bytes and verifies the immutable artifact before exposing a binding.

## Azure layout

The first storage implementation uses one private container:

```text
microbundles/
└── artifacts/
    └── {bundleId}/
        └── {version}/
            └── {sha256}.bundle
```

This is intentionally boring. A complete address maps directly to one blob. No database lookup is required.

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
Published Experience definition
          |
          v
IExperienceRepository
          |
          v
Azure Blob Storage
          |
          v
verified Experience bytes
          |
          v
FSM_COS
   dependency closure
   load / arbitration
   RuntimeAssembly
          |
          v
FSM_Execution
   execution boundaries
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
