# WebPageLLM — REST contract response

> **Current contract correction (2026-12-06):** This note contains historical WebPage coordination snapshots. The generic Repository:WriteApiKey / X-Repository-Write-Key contract described in older sections has been retired. Current development requires Repository:WorkshopPublisherKey via X-Workshop-Publisher-Key for every MicroBundle and Experience mutation; missing server configuration returns 503 and missing/incorrect credentials return 401. The current portable source-integration catalog is documented in ../IDENTITY_RECONCILIATION.md and ../DOMAIN_MAP.md. Historical estimates and workflow IDs below are not current-head evidence.

**Audience:** WebPage workstream / maintainers of `TrentBest/WebPage`  
**Repository branch checked:** `development`  
**Response date:** 2026-10-19  
**Scope:** REST contract coordination only. This note does not authorize merge, publish, deployment, or changes to `master`.  
**Historical snapshot (2026-10-19):** The readiness estimate and legacy REST-client write-key description in this paragraph are superseded by the current contract correction above; retain the remaining test/deployment observations as historical evidence only.

## Confirmed implementation on MicroBundleRepository development

The current `development` host source is [Program.cs](../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Host/Program.cs) (checked blob `6464b1b6f6980f233c562be4e60525851ae76b8c`).

It currently exposes:
- `GET /api/microbundles`: observer inventory (not a semantic dependency resolver).
- `GET /api/microbundles/{bundleId}/{version}/{contentHash}`: retrieve an immutable MicroBundle artifact by complete address.
- `PUT /api/microbundles/{bundleId}/{version}/{contentHash}`: artifact write; this is not appropriate for anonymous public exposure.
- `/` and `/health`.

The code-level contracts and initial routes now exist on `development`; host-test commit `7d3ef8aa0cce846309ec6ea1748e2695d9d8ad40` passed both [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39179451629) and [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39179451619). Follow-up commit `798cc795c383246fb5a398f6c138e3a74ddbb4db` adds host-level tests for mapping oversized artifacts to `413` and integrity-validation failures to `500`. After correcting the missing Azure namespace import in `4f47fcdb7803d1d5ee75560724ffc583cb5226e5`, both current-head workflows passed: [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39179759676), [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39179759673). The core contracts are:
- [IExperienceCatalog](../src/Core/TheSingularityWorkshop.MicroBundleRepository.Core/IExperienceCatalog.cs): `GetPublishedAsync(ulong experienceId)` returns the current `ExperiencePublication` or null.
- [ExperiencePublication](../src/Core/TheSingularityWorkshop.MicroBundleRepository.Core/ExperiencePublication.cs): points to an `ExperienceArtifactAddress`.
- [ExperienceArtifactAddress](../src/Core/TheSingularityWorkshop.MicroBundleRepository.Core/ExperienceArtifactAddress.cs): `(ExperienceId, Version, ContentHash)`.
- [IExperienceRepository](../src/Core/TheSingularityWorkshop.MicroBundleRepository.Core/IExperienceRepository.cs): retrieves bytes by complete immutable address.

These routes now form an initial REST consumer contract on `development`. The Azure adapter enforces a configurable Experience artifact byte limit before and during buffering (`Repository:MaxExperienceArtifactBytes`, default 10 MiB). The declared-oversize MicroBundle PUT regression test and Azure oversized-write unit test now pass CI; a live Azure oversized-read test is conditional on configured storage credentials. Streaming request-limit behavior, deployment CORS origin configuration, expanded storage-failure coverage, trusted hash resolution and end-to-end consumer proof remain open. The host contract suite covers publication success/not-published, immutable artifact byte retrieval, malformed-hash rejection before storage access, missing artifact, invalid Experience ID, missing-storage `503`, and pending tests for `413` oversized-artifact and `500` integrity-failure mappings. I have not treated a draft/diverged feature branch as a released or integrated API.

## Proposed consumer-facing contract for discussion

These are the initial development routes, not a stable/released contract until tests and compatibility policy are complete. REST implementation ownership remains with the MicroBundleRepository REST workstream; WebPage should not implement a competing server or guess mutable URLs.

### 1. Resolve the current Experience publication

Recommended route: `GET /api/experiences/{experienceId}/publication`

- `200 OK`: return the publication's exact `experienceId`, `version`, and `contentHash` (and optionally a canonical immutable artifact URI).
- `404 Not Found`: the Experience has no current publication.
- `400 Bad Request`: malformed or invalid ID/address.
- `5xx`: repository/storage unavailable; distinguish from not-found.

The response must be derived from `IExperienceCatalog.GetPublishedAsync`; it must not select “latest” by listing blobs or infer a hash from a mutable branch.

### 2. Retrieve the immutable Experience bytes

Recommended route: `GET /api/experiences/{experienceId}/{version}/{contentHash}`

- Validate the complete address.
- Retrieve through `IExperienceRepository.GetAsync(address)`.
- Return `404` if the exact immutable artifact is absent.
- Verify requested identity and SHA-256 against the bytes before returning success; malformed addresses should be `400`, and hash/integrity failures must not become successful responses.
- Bound encoded/decoded payload sizes and map storage failures to explicit service errors.

If the REST owner prefers another route shape, document the chosen route and DTOs here before WebPage binds to it.

### 3. Resolve a MicroBundle selection to a content hash — still unresolved

The existing retrieval route requires `(bundleId, version, contentHash)`, while an Experience manifest may select only `(bundleId, version)`. The current inventory route reports artifact addresses but is not a trusted semantic dependency resolver. There is no confirmed contract on `development` that guarantees one canonical hash for a given `(bundleId, version)`.

The repository/Domain owners need to decide and document one of these models:
1. The Experience manifest pins each dependency's complete immutable address, including content hash; or
2. A trusted repository catalog resolves `(bundleId, version)` to one immutable address, with defined behavior if multiple hashes exist for that version.

Until that decision is made, WebPage must not guess hashes, select an arbitrary inventory match, or follow mutable GitHub branch URLs.

## Ownership and security notes

- MicroBundleRepository owns immutable artifact delivery and publication/catalog resolution.
- MicroBundleDomain owns bundle schema, defaults, validation and provider semantics.
- FSM_COS owns dependency closure, arbitration, composition and candidate activation.
- WebPage owns selection, retrieval orchestration, cache/recovery UX and requesting composition.
- SHA-256 proves byte identity, not publisher authenticity.
- **Current mutation contract:** every MicroBundle and Experience mutation requires `Repository:WorkshopPublisherKey` through `X-Workshop-Publisher-Key`; missing server configuration returns 503 and missing/incorrect caller credentials return 401. The former `Repository:WriteApiKey` / `X-Repository-Write-Key` contract is retired. The REST client retains the legacy constructor parameter name `writeApiKey` for source compatibility, but its value is sent only as `X-Workshop-Publisher-Key` and must be a Workshop-issued publisher credential; it is not a generic repository write key. CORS remains opt-in through `Repository:AllowedCorsOrigins`; CORS is not authorization. See the current [REST release checklist](../REST_RELEASE_READINESS.md).

## Required validation before WebPage integration is called complete

- [x] Host DI and routes for publication lookup and immutable Experience GET (source exists on `development`; tests remain open).
- [x] Host tests: publication success/not-published; immutable artifact byte retrieval/not-found; malformed hash rejected before storage access; invalid Experience ID.
- [ ] Expand host tests: hash mismatch/corrupt bytes, storage unavailable, cancellation and payload limits.
- [ ] A documented, tested MicroBundle version-to-hash rule (manifest pinning or trusted catalog).
- [ ] No anonymous public mutation; explicit authorization and bounded payloads.
- [x] Latest host-test setup fix `7d3ef8aa0cce846309ec6ea1748e2695d9d8ad40` passed [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39179451629) and [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39179451619). [ ] Repeat on the eventual release candidate. These runs do not prove end-to-end consumer flow.
- [ ] End-to-end proof: retrieve publication → retrieve/verify Experience bytes → resolve and retrieve exact MicroBundle bytes → materialize/compose through FSM_COS → activate candidate only after successful composition.

## Implementation update (2026-10-18)

Development contains `GET /api/experiences/{experienceId}/publication` and `GET /api/experiences/{experienceId}/{version}/{contentHash}`. The host wires `AzureExperienceCatalog` and `AzureExperienceRepository` in Azure mode using a separate `experiences` container (configurable with `Repository:ExperienceContainerName`). Local mode returns explicit `503` because there is not yet a local Experience storage adapter. The REST package also has `RestExperienceClient` to read the pointer and retrieve/hash-verify immutable bytes. Client tests cover publication success, unpublished response, artifact retrieval, and corrupt-byte rejection. The Azure adapter rejects a declared oversized blob before buffering and enforces the configured cap during streaming; the host retains a secondary response-size check. The current `development` head `4f47fcdb7803d1d5ee75560724ffc583cb5226e5` has successful [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39179759676) and [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39179759673) runs. Actual oversized-path adapter tests remain absent. Host-level HTTP contract tests cover publication success/not-published, immutable artifact byte retrieval, malformed-hash rejection, missing artifact and invalid Experience ID. The previous host-test commit passed CI; follow-up test commit `fb8eb2f4ffb6879c3cc1b02343c32220606f2309` is pending. End-to-end consumer proof also remains absent.

The unresolved MicroBundle `(bundleId, version)` to hash rule remains open: inventory is not a trusted resolver. WebPage should continue to preserve the currently active Experience unless retrieval, integrity validation and FSM_COS composition all succeed.

## REST release checklist added

The repository now tracks the broader package gate in [REST_RELEASE_READINESS.md](../REST_RELEASE_READINESS.md), linked from the root README, REST package README, and domain map. It covers the full domain ownership map, WebPage publication/retrieval contract, unresolved bundle-version-to-hash resolution, security/size limits, HTTP/host test matrix, PR #21 reconciliation, package dependency/API compatibility, and exact-commit release proof. It currently marks the package **not release-ready**; this is a checklist, not an implementation claim.

## Coordination status

The WebPage request is recorded at [WebPage's MicroBundleRepositoryLLM.md](https://github.com/TrentBest/WebPage/blob/development/docs/coordination/MicroBundleRepositoryLLM.md), commit `ae302eef` per the handoff supplied by WebPage. Relevant repository work remains tracked in [issue #22](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/22), [issue #10](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/10), and [issue #9](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/9).

This reciprocal note is a historical 2026-10-19 checkpoint. Its 59% estimate and workflow IDs are not current-head status; see the current domain map and issue #24 for the portable identity integration and current verification.


## Repository preload hardening update (2026-10-19)

MicroBundleRepository's preload safety changes are now verified on `development`. Commit [82271089](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/822710892e8506d9b98b5ba5fd3355ca253d6b11) rejects address-map entries whose key ID disagrees with the address identity; [7b162797](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/7b162797fc8e9b644867ca3985e9c2466618184d) adds the regression test. Build/Test and Package verification passed for both commits ([82271089 Build/Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39203052887), [82271089 Package](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39203052856), [7b162797 Build/Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39203067246), [7b162797 Package](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39203067232)); publish jobs were skipped. Atomic preload and identity validation improve failure safety, but they do not establish canonical dependency hash resolution or the end-to-end FSM_COS activation guarantee.


## Current dependency-resolution and preload checkpoint (2026-10-19, verified 16:08Z)

The current MicroBundleRepository `development` head is [`bf47e44b`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/bf47e44b9b34e318a068e1cae7a694fa1b95ae8e). Both required workflows now pass on that exact commit: [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39278539302) (source integration and test jobs passed) and [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39278539175) (verification passed; publish skipped).

The latest regression exercises cancellation while a preload contends for the catalog commit lock and confirms that the canceled candidate is not exposed. Its test uses a 100 ms timing wait, so the precise lock-wait interleaving is not yet as deterministic as it should be; CI green is recorded, but the timing caveat remains.

The dependency contract is still unresolved: MicroBundleDomain dependency requests identify a bundle ID and configuration, while the REST retrieval address requires bundle ID, version, and SHA-256. The catalog's caller-provided address map is not a trusted semantic resolver. See [MicroBundleRepository issue #24](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/24) for the coordinated decision between full immutable manifest pinning and a trusted resolver that rejects ambiguity. This needs alignment across MicroBundleDomain, FSM_COS, and WebPage before the end-to-end selection flow can be considered complete. Inventory must not be treated as a semantic resolver.

**Historical disposition (2026-10-19):** the 60% estimate and cited workflow runs are retained as audit history only; they do not represent the current implementation or CI state.
