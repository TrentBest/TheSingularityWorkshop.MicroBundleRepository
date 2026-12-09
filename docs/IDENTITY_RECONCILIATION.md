# Portable MicroBundle Artifact Identity

This document separates portable immutable artifact identity from Repository storage addresses and platform-local runtime indexes. It records what is implemented, what is only source-integrated, and which cross-repository contracts remain proposed.

## Portable revision identity

The portable revision key is the complete tuple:

```text
(canonical ontology, exact version, SHA-256)
```

- **Ontology** identifies the capability independently of a repository. It is a canonical hierarchical identifier, not a display label, assembly name, URL, or filesystem path.
- **Version** selects the exact declared artifact version.
- **SHA-256** verifies the exact artifact bytes.

The ontology value here is the canonical capability/artifact identifier (for example, `TheSingularityWorkshop.Renderer`). It is not the older nine-layer integer `OntologySignature` used as a semantic coordinate in Architect / Singularity Hub, and it is not the numeric runtime/domain ID. MicroBundleDomain documents this distinction in its [Identity Model](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/docs/IDENTITY_MODEL.md#ontology-identifier-is-not-an-ontology-signature). The current contracts define no conversion between these concepts.

The digest is an integrity value. It does not authenticate a publisher or authorize publication.

## Three independent identity namespaces

```text
portable revision:
  canonical ontology + exact version + SHA-256
             |
             | repository-owned durable binding
             v
Repository-local storage address:
  private numeric locator + exact version + digest
             |
             | verified immutable bytes
             v
platform cache / FSM_COS:
  platform-local ontology slot <-> explicit Domain runtime ID
```

A numeric handle allocated by Repository A is not assumed to be meaningful in Repository B. It must not be advertised as portable semantic identity or serialized into an Experience manifest. An FSM_COS slot is likewise local to a platform cache/runtime and may differ across machines.

The materialization adapter explicitly records the relationship between a platform-local slot and the existing Domain runtime object ID. It does not assume numeric equality and never reuses a Repository handle. The legacy numeric Domain/FSM_COS APIs remain a compatibility surface; the additive portable path does not silently reinterpret existing numeric manifests.

Ownership is deliberately divided:

- **MicroBundleDomain — What:** capability identity, declaration meaning, and dependency semantics.
- **MicroBundleRepository — Where:** immutable artifact storage, repository-private bindings, byte verification, REST delivery, and Workshop publisher authorization.
- **FSM_COS — How:** platform-local ontology slots, dependency closure, staging, composition, and arbitration.
- **FSM_Execution — Execute:** runtime execution boundaries.
- **Experience authoring/host — Publish and activate:** manifest authoring, explicit publication, host-specific interpretation, and activation lifecycle.

## Validation invariants

A valid binding preserves exact version and content-hash agreement between portable identity and local address. Artifact bytes must hash to the declared SHA-256 before a binding can be trusted.

The durable mapping must be one-to-one for the complete portable revision key and local address. Duplicate, conflicting, corrupt, or partially committed index state must fail closed. An artifact that exists without a committed binding is an unbound artifact, not a resolvable identity.

Ordinary filesystem writes are create-only: byte-identical retries are idempotent; conflicting/corrupt bytes at an existing address are rejected without overwriting the stored artifact. The Local read-through cache has a separate, scoped repair path that accepts replacement bytes only after the origin artifact matches the requested complete address and SHA-256.

Concurrent writers require storage-native coordination: filesystem writers need cross-process exclusion/atomic index replacement; Azure writers need conditional updates/reservations. Live Azure concurrency/operational proof remains an open release-readiness item.

## Current implementation in development

The portable identity and publisher implementation is integrated into canonical `development` through the ordered merge chain:

1. [PR #39 — durable portable revision identity and local bindings](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/39), merged at `85a6be638edcff576508ec856a7a6003c2c4ca64`.
2. [PR #40 — REST identity endpoints and Workshop publisher authorization](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/40), merged at `cb211d3585d0253b79f60f31291864cba1a8307d`.
3. [PR #41 — authenticated identity-aware publisher CLI](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/41), merged at `a25c272195d329d912f6e31926eb79b5`.

The integrated implementation includes durable filesystem/Azure bindings, additive REST ingestion and exact-identity resolution, Workshop-only mutation authorization, and the identity-aware publisher CLI. Remote publishing requires HTTPS except for loopback development; the authenticated CLI does not follow redirects.

### Portable FSM_COS source-integration path

The separate `TheSingularityWorkshop.MicroBundleRepository.FSM_COS` integration package retains its numeric compatibility catalog and has an additive source-integration portable path. With `WorkshopUseRepositorySources=true`, `RestPortableMicroBundleCatalog`:

1. Resolves digest-pinned portable roots and transitive dependencies through `RestMicroBundleRepository.ResolveArtifactAsync(MicroBundleArtifactIdentity)`; the returned resolution pairs the complete identity binding with the artifact bytes fetched for that identity.
2. Reuses the returned `MicroBundleArtifact` for materialization. Its constructor validates the actual downloaded bytes against the address SHA-256, so the materialization path performs one identity lookup and one artifact-payload fetch per closure member without repeating the payload transfer.
3. Independently validates the materialized portable ontology, exact version, and any supplied digest against the verified artifact.
4. Allocates platform-local ontology slots and records explicit slot ↔ Domain-ID bindings.
5. Validates portable dependencies against the materialized Domain descriptor and runtime request projections, including exact versions and configuration bytes.
6. Publishes the in-memory catalog generation only after the full closure passes validation.

The source-integrated FSM_COS adapter suite has 23 tests. Coverage includes two-node transitive closure, slot/Domain-ID reconciliation, dependency/configuration parity, cycle handling, missing transitive artifact bytes, cancellation, digestless-root rejection, and materializer identity mismatch. A regression proves that dependency-projection mismatch is rejected before persistent slot allocation and leaves the slot store empty. The REST suite additionally proves `ResolveArtifactAsync` returns a hash-verified artifact with one identity lookup plus one payload fetch; the two-artifact closure regression now expects four requests rather than six. Persistent slot assignment itself remains a sequence of individual durable writes rather than a batch transaction; cancellation or storage failure during that allocation phase can leave unused slots reserved, but no partial catalog generation is published.

This portable source path is conditional on the development Domain/FSM_COS source contracts and is not claimed as part of the released package surface. The REST delivery package remains independent of Domain/FSM_COS.

### Digestless trusted revision resolution — proposed, not implemented

The current portable catalog deliberately rejects digestless roots and dependencies. The cross-repository proposal is narrowly scoped:

- Domain defines canonical ontology normalization and exact-version declaration semantics; configuration remains separate from artifact identity.
- Repository may resolve exactly (canonical ontology, exact version) to one immutable revision and return its SHA-256.
- Zero matching revisions means not found. More than one distinct digest means ambiguous and fails closed.
- No inventory order, timestamps, arbitrary hash choice, or implicit `latest` selection is permitted.
- Repository retrieves and verifies the exact digest-pinned artifact; FSM_COS then performs normal dependency closure and platform-local slot mapping.
- A declaration that already includes a digest bypasses this fallback and resolves the complete tuple directly.

This is an additive contract proposal, not an implemented REST endpoint or a new API version. Confirmation is still required across [MicroBundleDomain issue #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28), [Repository issue #24](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/24), and [FSM_COS issue #51](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/51).

## Experience artifact boundary

Core provides Experience artifact and publication-catalog contracts. Local and Azure adapters store immutable Experience bytes and publication pointers separately. REST provides read-only public retrieval and Workshop-authorized publisher mutations. The typed `RestExperiencePublisher` transports an existing `ExperienceArtifact` and verifies exact artifact and publication-pointer readback; it does not own Experience serialization.

Local REST host tests cover upload → publish → lookup → retrieve → unpublish → retained bytes. The host rejects declared oversized Experience requests before JSON/Base64 binding, and sets a server body-size cap for streaming requests where the hosting server supports it. The regression `Artifact_WriteRejectsDeclaredOversizedRequestBeforeStorageAccess` asserts HTTP 413 without repository read/write.

A published Experience can be stored, retrieved, and read back; **portable Experience manifest interpretation, end-to-end FSM_COS activation, and host lifecycle integration are not yet claimed complete**. Live Azure operational proof and deployed Kestrel/proxy/chunked-body verification also remain open.

## Exact-head evidence

At development revision `692515fc720a96fadb5151d59780cb95843b9cab`:

- Build/Test [#48236832958](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/48236832958) passed; both standard and source-integration jobs succeeded.
- Package verification [#48236833174](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/48236833174) passed; package publication was skipped.
- CiAi Repository Observation [#48236832921](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/48236832921) passed.
- Pages artifact and pinned CiAi contract validation [#48236833549](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/48236833549) passed; branch-pair gate and deployment were skipped.
- Sith Policy [#48236833018](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/48236833018) failed because the live inventory contains six noncanonical branches rather than exactly `development` + `master`.

This is exact-head evidence for the single-fetch implementation candidate. Documentation and Pages-source refreshes are subsequent commits and require their own exact-revision workflow evidence. No package publication or Pages deployment is implied.

## Explicitly out of scope

This repository does not decide:

- what an ontology identifier means;
- which capability dependencies are semantically required;
- whether an artifact publisher is trusted or a payload is safe to execute;
- which revision an Experience should publish;
- how FSM_COS composes, arbitrates, or activates a capability;
- whether an unreferenced artifact may be deleted.

Those require their owning contracts and explicit policy.

## Remaining acceptance path

1. Obtain explicit Domain/Repository/FSM_COS agreement on the digestless exact-version resolver semantics before adding an interface or REST route.
2. Add the portable Experience manifest → host interpretation → FSM_COS activation path without serializing Repository handles or runtime slots.
3. Prove full consumer composition across Repository → platform cache → FSM_COS → Domain runtime, including transitive dependencies and legacy numeric compatibility.
4. Prove local-slot persistence/restart, collision handling, concurrent registration, and failed-stage reservation behavior.
5. Complete live Azure operational proof, including conditional-write/concurrency behavior.
6. Verify deployed Kestrel/proxy/chunked request-size enforcement, cancellation, and complete REST failure mapping.
7. Review assembly load-context isolation and host execution policy.
8. Keep package publication, release, and Pages deployment separately gated until explicitly authorized.

## Related

- [Repository architecture](ARCHITECTURE.md)
- [Evidence-backed domain map](DOMAIN_MAP.md)
- [MicroBundleDomain identity model](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/docs/IDENTITY_MODEL.md)
