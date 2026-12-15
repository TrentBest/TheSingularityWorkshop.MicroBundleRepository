# REST package release readiness

> **Current development checkpoint: 2026-12-15.** The portable identity / REST authorization / publisher CLI stack remains integrated into canonical `development` through PR #39, #40, and #41. Current active work also includes filesystem-backed Experience storage in Local REST mode and the explicit pre-publication Sith gate.

**Current assessment: not release-ready.** Daily development, build/test, package verification, Pages artifact assembly, and source integration continue independently of Sith compliance. The remaining work is cross-repository runtime identity proof, clean external package-consumer validation, production Azure/deployment evidence, assembly isolation, and first-release preparation. Sith is required only at the publication/deployment boundary.

## Integrated implementation and verification

| Area | Current evidence | Status |
|---|---|---|
| Portable revision identity | Canonical `(ontology, exact version, SHA-256)` maps durably to a non-zero repository-local storage address. Existing numeric artifact-address, observer, and paginated catalog contracts remain. | Integrated |
| Filesystem persistence | Exclusive cross-process lock, immutable-byte verification, atomic index replacement, and fail-closed corrupt-index behavior. Parent-directory fsync is not implemented; the documented durability limitation remains. | Integrated and tested |
| Azure persistence | ETag-conditional index writes and per-ID conditional reservation blobs coordinate identity allocation. Older Azure writers that do not participate in reservations must be quiesced/migrated before mixed-version concurrent writes. | Integrated; Azurite-tested; live migration unproven |
| REST identity API | Ingest, forward resolution, and reverse resolution endpoints are available. | Integrated and host-tested |
| Mutation authorization | All MicroBundle and Experience mutations require `Repository:WorkshopPublisherKey` / `X-Workshop-Publisher-Key`. Missing server configuration fails closed; the former generic write-key header grants no authority. | Integrated and host-tested |\n| Storage failure translation | Filesystem `IOException` and Azure `RequestFailedException` are translated at the REST host boundary to a generic retryable `503`; provider details are logged server-side and not returned to callers. `OperationCanceledException` is not included in the storage-failure filter. | Implemented; filesystem regression tests passed on prior exact head; Azure exception/no-leak regression added at `fecb801f` and awaits CI |
| Publisher CLI | `publish <ontology> <version> <input-file>`; repository allocates the local ID; client validates returned identity and reads exact bytes back. Credential is environment-supplied, never a CLI argument. | Integrated and process-tested |
| Publisher transport security | Remote publishing requires HTTPS; HTTP is allowed only for loopback development. Redirects are disabled on the credential-bearing client. | Integrated; regression-tested |
| FSM_COS integration package | Separate `TheSingularityWorkshop.MicroBundleRepository.FSM_COS` package owns runtime catalog/materialization. Its explicit runtime-ID → repository-address map is tested with different numeric IDs; assembly materialization verifies both runtime and descriptor IDs. | Integrated; standard/source tests passed |
| Post-merge standard build/test | [Build and Test #44876122487](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/44876122487): **154/154 tests passed** on the new FSM_COS integration checkpoint. | Passed |
| Post-merge source integration | Same workflow: **156/156 source-integrated tests passed**, including the current MicroBundleDomain/FSM source integration path. | Passed |
| Post-merge package verification | [Package #44876122493](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/44876122493): verification, build, tests, and Core/Azure/REST/FSM_COS integration package packing passed. Publish job was skipped; **no NuGet package was published**. | Passed; publication skipped |
| Branch policy | Live inventory has 8 branches: `development`, `master`, `docs/visual-readme`, `feature/ontology-address-mapping`, `fix/repository-boundary`, `release-prep/core-1.0.0`, `release-prep/rest-1.0.0`, and `work/microbundle-artifact-discovery`. Four are manual owner-deletion candidates; two remain retained pending unique-content decisions. Draft PRs #21 and #31 remain open. | Pre-publication gate only; does not block development validation |

The current exact-head standard test matrix is Core 43, FSM_COS integration 10, Local 44, Azure 29, REST client 21, REST Host 27, and CLI 6 (**180/180**). The source-integrated matrix is Core 43, FSM_COS integration 23, Local 44, Azure 29, REST client 21, REST Host 27, and CLI 6 (**193/193**). Azure identity integration tests use Azurite; they do not establish a live production-account migration or mixed-version writer safety.

## Package publication posture

This is a **first-publication package line**, not an update to existing MicroBundleRepository packages:

| Package | Source version | Target | NuGet status |
|---|---|---|---|
| `TheSingularityWorkshop.MicroBundleRepository.Core` | `0.1.0-alpha.1` | .NET 10 | Not listed in publisher profile |
| `TheSingularityWorkshop.MicroBundleRepository.Azure` | `0.1.0-alpha.1` | .NET 10 | Not listed in publisher profile |
| `TheSingularityWorkshop.MicroBundleRepository.Rest` | `0.1.0-alpha.2` | .NET 10 | Not listed in publisher profile |
| `TheSingularityWorkshop.MicroBundleRepository.FSM_COS` | `0.1.0-alpha.1` | .NET 10 | Not listed in publisher profile |

The [publisher's NuGet profile](https://www.nuget.org/profiles/TheSingularityWorkshop) lists the published MicroBundleDomain, FSM_REST, and FSM_COS dependencies, but does not list these MicroBundleRepository package IDs. Treat the repository packages as unpublished until a direct package/version lookup proves otherwise. Successful packing is not publication.

The package-based build consumes published `MicroBundleDomain 1.0.1`, `FSM_REST 0.1.0-alpha.4`, and `FSM_COS 0.1.0-alpha.6`; the source-integration lane separately validates the current source checkouts. Before first publication, finalize the intended alpha versions and verify a clean external consumer restore/build.

## Remaining release blockers

1. **Resolve the Domain/runtime identity seam.** The repository maps portable revision identity to a repository-local storage address. It does not redefine `MicroBundleDescriptor.Id` or prove mapping to `MicroBundleDependencyRequest.BundleId` / FSM_COS numeric dependency closure. [MicroBundleDomain issue #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28) and [the Domain identity model](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/docs/IDENTITY_MODEL.md) define the cross-repository proof obligations. Keep portable semantic identity, runtime/domain identity, and repository-local storage handles distinct until the mapping and consumer tests are complete.
2. **Prove clean external package consumption.** Restore/build a clean consumer using the exact intended package versions, and validate the .NET 10 target and dependency graph. Source-integrated builds and package-based builds prove different things.
3. **Complete live Azure operational validation.** Azurite covers deterministic integration behavior, not production storage migration. Quiesce or migrate older Azure writers before enabling concurrent writes under the new reservation protocol.
4. **Complete deployment security/operations proof.** Verify trusted CORS origins, request-size enforcement (including chunked requests), secret provisioning/rotation, and failure behavior in the actual deployment configuration. CORS is not authorization.
5. **Finalize assembly isolation and dependency resolution.** The initial `AssemblyMicroBundleArtifactMaterializer` loads into the default .NET load context. Before production use with multiple bundle revisions or private dependencies, define per-Experience isolation, dependency resolution, and unload policy. Materialization executes code in-process; only trusted publisher artifacts may be loaded.
6. **Satisfy Sith branch policy before publication.** Reduce the live inventory from 8 branches to exactly `master` + `development`. The current [branch audit](BRANCH_RECONCILIATION.md) identifies four owner-deletion candidates and two branches retained pending unique-content decisions. The owner performs any branch deletion. This gate does not block development, integration, build/test, package verification, or Pages artifact validation.
7. **Prepare the first release correctly.** Finalize package versions, align the release branch according to the repository's package-aware release policy, run final exact-head build/test/pack, and obtain explicit owner authorization before any NuGet publication.

## Current disposition

**Implementation and the separate FSM_COS adapter are integrated; the repository is not release-ready.** The latest exact development commit is [`fecb801f01b32abf341c443baaf8c9b301d56cad`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/fecb801f01b32abf341c443baaf8c9b301d56cad). It adds an Azure `RequestFailedException` regression proving that provider failures become a generic retryable 503 and that private provider details are not exposed in the HTTP response. This new test is awaiting exact-head CI; do not treat it as passed yet. Its parent, [`14de6350ff578d9524cfe27d964c98dcd7d5577e`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/14de6350ff578d9524cfe27d964c98dcd7d5577e), passed Package verification [#49459787141](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49459787141) and Pages build plus CiAi repository/progress-contract validation [#49459787392](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49459787392). The main standard test job passed in Build and Test [#49459787219](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49459787219); source integration was still running at the last check. CiAi observation was also still running. Pages deployment and package publication were skipped, and Sith Policy [#49459787095](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49459787095) failed because six noncanonical branches remain. The repository is not release-ready: live Azure migration, deployment-level security/limit verification, cross-repository identity/dependency policy, end-to-end FSM_COS composition and activation, clean external package compatibility, and Sith branch reconciliation remain open.**Release controls:** no NuGet publication, release, deployment, branch deletion, or `master` rewrite has been performed. Package publication remains hard-disabled. If enabled later, its `sith-publication-gate` runs only for an explicit manual publish request and must pass before publishing. The Pages deploy job likewise requires its explicit manual dispatch, build, CiAi contract validation, and Sith publication gate. The `development` Sith report is read-only; the pre-existing `master` copy still contains a scheduled/default-branch badge commit path with `contents: write`. It was not modified and requires owner-authorized reconciliation before any `master` update.

---

## Historical checklist (superseded by the current integration checkpoint)

## 1. Domain map: ownership and boundaries

| Domain concern | Owner | REST package responsibility | Do not move into REST |
|---|---|---|---|
| Capability identity, schema, defaults, providers and dependency declarations | [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) | Transport the declared identity/manifest without redefining its semantics | Authoritative schema/default policy |
| Immutable MicroBundle bytes | MicroBundleRepository Core + storage adapters | Expose exact-address retrieval and authorized write operations; preserve identity and integrity errors | Guessing a hash or silently selecting a different version |
| Artifact inventory / pagination | Repository observer/catalog contract | Expose inventory as inventory, with explicit page/filter semantics | Treating inventory as a semantic dependency resolver |
| Immutable Experience bytes | Core `IExperienceRepository` + storage adapter | Expose retrieval by complete `(experienceId, version, contentHash)` after host wiring | Owning Experience behavior or composition |
| Current Experience publication | Core `IExperienceCatalog` + storage adapter | Expose a read-only publication lookup for consumers | Selecting “latest” by listing blobs or mutating publication from public read routes |
| Dependency closure, materialization policy, arbitration and RuntimeAssembly | FSM_COS / composition integration | Keep transport DTOs and errors suitable for the composition-side caller; coordinate seam placement | Making REST the composition engine |
| Candidate activation, active Experience retention, user-facing recovery | WebPage / consumer host | Return explicit outcomes so consumers can preserve the current active Experience when a candidate fails | Host UI state and activation policy |
| Physical persistence | Local/Azure repository adapters | Delegate through Core contracts; preserve cancellation and failure semantics | Azure-specific paths in consumer code |
| Authentication, authorization, limits and operational policy | REST host/deployment boundary | Enforce and document the chosen policy consistently | Assuming CORS is authorization |

Architecture invariant: **MicroBundleDomain = What; MicroBundleRepository = Where; FSM_COS = How; WebPage = consumer/experience.** REST is a transport boundary, not a second domain or composition layer.

## 2. Current implementation inventory

Evidence inspected:
- [REST host Program.cs on development](../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Host/Program.cs)
- [REST client package README](../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest/README.md)
- [REST client tests](../../tests/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Tests/RestMicroBundleRepositoryTests.cs)
- [Core domain map](DOMAIN_MAP.md)
- [REST package project/version/dependencies](../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest/TheSingularityWorkshop.MicroBundleRepository.Rest.csproj)

| Capability | Current evidence on `development` | Release assessment |
|---|---|---|
| Exact MicroBundle GET by `(bundleId, version, contentHash)` | Host route and REST client exist; client tests cover successful materialization, 404, PUT and identity mismatch | Partial; add host-level HTTP contract and corruption/error mapping tests |
| MicroBundle PUT | Host route and client method exist; base64 DTO and Core artifact verify hash | Not production-ready until authentication/authorization, size bounds, collision behavior and failure mappings are proven |
| MicroBundle inventory | Host `GET /api/microbundles` returns observer inventory | This development route is an unpaginated observation list; the separate draft PR #21 changes the contract to paginated identity discovery. Do not describe that candidate as integrated/released |
| Experience publication lookup and mutation | Development host exposes GET/PUT/DELETE `/api/experiences/{experienceId}/publication`; PUT requires an existing integrity-verified immutable artifact; DELETE removes only the pointer. Host tests cover read, publication ordering, and unpublish retention. | Host tests cover Azure-independent REST contracts and the Local filesystem upload→publish→retrieve→unpublish→retain lifecycle; typed publisher tests cover authenticated upload, exact-byte readback, pointer readback, and unpublish confirmation. Concurrent authorized publishers are last-write-wins (no compare-and-swap); live Azure and end-to-end consumer evidence remain missing |
| Immutable Experience GET/PUT | Development host exposes exact-address GET and authenticated PUT; PUT verifies SHA-256, persists, then reads back and compares bytes. Host tests cover exact GET, missing artifact, malformed hash, integrity failure, upload read-back, hash mismatch, and declared oversized authorized writes rejected with 413 before repository access. | Exact-head Build and Test passes these cases; chunked request-size enforcement under deployed Kestrel/proxy and live Azure behavior remain open |
| MicroBundle `(bundleId, version)` → trusted hash | Inventory can show stored addresses; no canonical selection rule is documented | Unresolved domain contract |
| Error behavior | Malformed address and not-found remain distinct; storage `IOException` and Azure `RequestFailedException` are mapped centrally to 503 without provider detail. Experience read/write/catalog failure tests cover filesystem failures. | Improved; Azure exception-specific no-leak regression now added; exact-head CI pending. MicroBundle route-level storage-failure host coverage and cancellation behavior remain explicit follow-up work |
| Security/limits | All MicroBundle and Experience mutations require Repository:WorkshopPublisherKey / X-Workshop-Publisher-Key; missing configuration returns 503 and invalid/missing caller credentials return 401. Declared and streaming request-body limits are enforced by the host. | Authorization and request-size behavior are covered by host tests; exact deployment origin configuration and hostile-network/streaming verification remain operational gates |
| Release validation | Code checkpoint `6358720` passed all 52 tests across four test assemblies and source integration. Current documentation head `d735fa7` also passed both required workflows. | Evidence: [current Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39321974469) and [current Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39321974465). End-to-end proof and final package compatibility remain open |

The REST package project currently declares version `0.1.0-alpha.2`, references `FSM_REST 0.1.0-alpha.4`, `FSM_COS 0.1.0-alpha.6`, and `MicroBundleDomain 1.0.1`. These are source declarations only. Before release, verify each dependency exists on NuGet and is API-compatible with the exact commit being packed.

**Boundary warning:** the REST client project currently references FSM_COS and contains `IMicroBundleArtifactMaterializer` / `RestMicroBundleCatalog` composition-facing types. Review whether these belong in a separate composition integration assembly so the transport adapter does not pull composition policy into the REST package. Do not break consumers blindly; document the dependency graph and stage any split with compatibility tests.

## 3. WebPage consumer contract required

WebPage's request is recorded in [WebPage's MicroBundleRepositoryLLM.md](https://github.com/TrentBest/WebPage/blob/development/docs/coordination/MicroBundleRepositoryLLM.md); the reciprocal response is [WebPageLLM.md](coordination/WebPageLLM.md). These are requirements and coordination records, not proof of implemented routes.

### 3.1 Resolve the current publication pointer

Proposed route: `GET /api/experiences/{experienceId}/publication`

- `200 OK`: return the exact published address: `experienceId`, `version`, `contentHash` (and optionally a canonical immutable artifact URI).
- `404 Not Found`: the Experience has no current publication.
- `400 Bad Request`: malformed identifier/address.
- `5xx`: storage/service failure; never disguise it as “not published”.
- The answer must come from `IExperienceCatalog.GetPublishedAsync`, not “largest version”, blob enumeration, or a mutable source-control URL.

### 3.2 Retrieve immutable Experience bytes

Proposed route: `GET /api/experiences/{experienceId}/{version}/{contentHash}`

- Validate the full address before storage access.
- Retrieve only the exact immutable artifact through `IExperienceRepository.GetAsync`.
- Verify the returned identity and SHA-256 before returning success.
- Return `404` for an absent exact artifact; use a client error for malformed address and a service/integrity error for corruption or storage failure.
- Keep response DTOs/versioning documented. Bound decoded bytes, encoded payloads, request body and memory consumption. Azure Experience artifact reads use a configurable pre-buffer/streaming byte cap. The authorized-write middleware rejects declared oversized requests before JSON/Base64 binding and sets `IHttpMaxRequestBodySizeFeature` for streaming bodies where supported; deployed Kestrel/proxy behavior for chunked bodies and response buffering still require operational proof.

### 3.3 Resolve every selected MicroBundle deterministically

**Cross-repository contract finding (2026-10-29):** the current public shapes do not yet express a complete dependency pin. `MicroBundleDomain.MicroBundleDependency` carries only `BundleId`; `FSM_COS.RuntimeManifestDependency` carries only `(BundleId, DependencyId)`; `MicroBundleManifestEntry` adds a requested version for a root entry, while `MicroBundleReference` can carry `(BundleId, Version, ContentHash)`. Repository retrieval requires the full `(BundleId, Version, SHA-256)` address. Therefore a dependency edge alone cannot state its required version or hash, and the repository cannot infer a canonical address from that edge without a separately defined trusted resolution policy. This is a real contract gap, not merely missing REST plumbing. Keep Domain/Repository ontology-agnostic and do not let the REST package own composition policy.

The existing exact retrieval route requires `(bundleId, version, contentHash)`, while a selection may identify only `(bundleId, version)`. The current `RestMicroBundleCatalog` receives a caller-supplied `IReadOnlyDictionary<ulong, MicroBundleArtifactAddress>` and recursively follows dependency bundle IDs through that map; it does not resolve addresses from inventory or prove that each dependency's requested version/hash matches a manifest pin. The preload operation now stages newly materialized bundles and commits the closure only after all dependencies succeed, preventing a failed preload from leaving a partially resolvable candidate in the resident catalog. Thus deterministic behavior currently depends on the caller providing a complete, correct address map for the whole dependency closure. Resolve and test this before WebPage integration is called complete. Choose and test one of:

1. **Manifest pinning:** every Experience pins each dependency's complete immutable address, including SHA-256; or
2. **Trusted catalog resolution:** repository catalog returns one canonical address for a bundle/version and explicitly rejects ambiguous versions with multiple hashes.

Do not let WebPage guess hashes, select an arbitrary inventory match, or follow mutable branch URLs. If both models are needed, specify precedence and conflict behavior.

### 3.4 Preserve the active Experience on failure

REST must expose distinguishable outcomes for unpublished/not found, malformed address, integrity mismatch, unavailable storage/service, and authorization failure. The consumer must be able to retrieve and verify a candidate first, compose it through FSM_COS, and activate only after successful composition. A failed candidate must not force the host to discard its current active Experience.

## 4. Release checklist — implementation, proof, documentation

### A. Freeze the public contract
- [ ] Decide the stable route names, HTTP verbs, DTOs, content types and API compatibility/versioning policy.
- [ ] Specify all status codes and error response shape for malformed IDs, missing pointer/artifact, hash mismatch/corrupt bytes, ambiguous dependency address, unauthorized writes, storage outage, cancellation and oversized requests.
- [ ] Decide whether inventory is observer-only or a supported discovery API; keep inventory distinct from semantic dependency resolution.
- [ ] Decide the canonical `(bundleId, version)` to hash rule (manifest pinning or trusted resolver).
- [ ] Define publication update concurrency semantics and cache freshness/ETag or equivalent policy if consumers need it.

### B. Implement the missing Experience endpoints
- [x] Register `IExperienceCatalog` and `IExperienceRepository` in both Azure and Local modes; Local uses filesystem-backed artifact and publication stores under `Repository:LocalRoot`, with REST lifecycle coverage.
- [x] Add publication lookup and immutable Experience GET routes on `development`.
- [x] Validate address shape and verify bytes through `ExperienceArtifact` before success.
- [x] Add initial host-level contract tests for publication lookup, unpublished response, immutable artifact bytes, malformed hash, missing artifact, and invalid Experience ID.
- [ ] Confirm any subsequent test extension passes CI and expand coverage for storage failures, corruption, cancellation and limits.
- [x] Enforce a configurable Azure Experience read/write byte limit before and during buffering (`Repository:MaxExperienceArtifactBytes`, default 10 MiB); host-level mapping and tests still need verification. The host's response check remains as a secondary guard.
- [x] Keep publication pointer changes separate from immutable artifact storage. Authenticated DELETE removes only the pointer; immutable bytes remain retrievable.
- [x] Add authenticated Experience artifact PUT with route/body identity matching, Base64 decoding, SHA-256 validation, storage write, and read-back verification.
- [x] Add authenticated publication PUT that refuses to move the pointer until the immutable artifact exists and is integrity-verified; read the pointer back before success.
- [x] Apply a separate configurable JSON/Base64 request-body limit (`Repository:MaxExperienceArtifactRequestBytes`, default 14 MiB) and decoded artifact limit (`Repository:MaxExperienceArtifactBytes`, default 10 MiB). Deployment verification for chunked bodies remains open.
- [ ] Add deterministic publication concurrency semantics (current adapter contract is last-write-wins; no compare-and-swap).
- [ ] Add deterministic error translation; unexpected storage errors must not leak internals or be mapped to false 404 responses.
- [ ] Keep composition/materialization in the appropriate FSM_COS integration boundary, not in a REST controller.

### C. Secure the host before exposing writes
- [ ] Decide deployment/network exposure and authentication policy.
- [ ] Authorize PUT and any publication mutation explicitly; read-only public retrieval, if chosen, must not imply anonymous write access.
- [x] Replace unrestricted CORS with an explicit, opt-in origin/method/header policy where browser access requires CORS. Empty `Repository:AllowedCorsOrigins` grants no cross-origin browser access; the allow-list is read from final host configuration. Verified by host tests on commit `0c73f9dd` and successful [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39185338890) and [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39185338921). The checklist update itself also passed on `bb2a1a09`: [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39185560729), [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39185560503). CORS is not authorization.
- [ ] Complete request-body, decoded artifact, response-size, concurrency and request-duration limit coverage. `Artifact_WriteRejectsDeclaredOversizedRequestBeforeStorageAccess` passes CI and verifies `413` before JSON binding with no repository read/write; `IHttpMaxRequestBodySizeFeature` is set for streaming/chunked bodies, but that server-level path still needs deployed Kestrel/proxy verification.
- [ ] Ensure cancellation reaches storage operations and large payloads do not require avoidable duplicate buffers.
- [ ] Test hostile inputs, malformed base64, path/route edge cases, oversized payloads, unauthorized writes and storage failures.
- [ ] Decide whether SHA-256 alone is sufficient for the threat model; if publisher authenticity matters, document signature/provenance and trust-root policy separately.

### D. Test the real HTTP boundary
- [x] Initial HTTP host tests: publication success/not-published, immutable artifact response bytes, malformed hash rejected before storage access, missing artifact, invalid Experience ID.
- [ ] Expand host tests to DI/startup failure, storage failure, corruption, cancellation and limits.
- [x] Publication tests: published pointer, no publication, missing immutable artifact, successful pointer movement, and unpublish retaining immutable bytes.
- [ ] Add tests for unauthorized/wrong-key responses on every Experience mutation, corrupt/missing artifact pointer and concurrent publishers.
- [ ] Integrity tests: mismatched address/hash must never produce a successful response.
- [ ] Error tests: storage unavailable, timeout/cancellation, malformed DTO, bad base64, oversized body and permission denial.
- [ ] Inventory tests: filtering, ordering guarantees if any, page size, opaque continuation token round-trip, invalid token, end-of-list and cancellation.
- [ ] Azure tests: create-only/idempotent write behavior, collision with differing bytes/metadata, listing pagination and cancellation. Keep cloud tests explicitly opt-in; report their status honestly.
- [x] Add REST client tests for publication lookup, unpublished outcome, immutable retrieval, and corrupt-byte rejection; current-head CI passed these tests on 2026-10-19 (see the current checkpoint above).
- [ ] Extend REST client tests for reserved-character escaping, response DTO compatibility, identity mismatch, non-success status mapping, and cancellation propagation.
- [ ] End-to-end test: publication lookup → immutable Experience retrieval and hash verification → exact MicroBundle address resolution/retrieval → FSM_COS materialization/composition → host activation only on success.

### E. Reconcile the candidate discovery branch
- [ ] Review [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/21) separately from `development`; it is draft and diverged, not an integrated release.
- [ ] Reconcile the paginated `GET /api/microbundles` proposal with the existing unpaginated observer DTO contract. Decide whether this is a breaking change, a versioned route, or a documented compatible migration.
- [ ] Verify exact bundle/version filters, pagination token semantics, cancellation and Azure paging with tests executed on the final candidate commit.
- [ ] Review optional semantic-address metadata and prove it does not silently change immutable identity or hash behavior.
- [ ] Reconcile candidate Experience routes and dependencies with the WebPage contract above.
- [ ] Do not merge/rebase wholesale; the candidate was recorded as substantially diverged. Preserve unique tests/docs while selecting a reviewable implementation.
- [ ] Keep the NuGet publish gate disabled until explicit release approval.

### F. Package, compatibility and release proof
- [ ] Confirm intended package version and release notes; do not infer publication from the `.csproj` version.
- [ ] Verify dependency package versions exist and compile against the intended public APIs; run both package-based and source-integrated solutions.
- [ ] Build the explicit solution in Release and run all tests from a clean checkout.
- [ ] Run package verification/pack and inspect the produced `.nupkg`: package ID/version, README, XML docs, target framework, dependency graph and included files.
- [ ] Check API compatibility for any changed route, DTO, interface or package dependency.
- [x] Record CI evidence: `efcd2cbad43061e2c8841d46f7e9e898be714192` — [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39179142427) and [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39179142357) succeeded. [ ] Verify current-head workflows for any further test changes and repeat for the release candidate after end-to-end tests land.
- [ ] Review license, security posture, README, XML documentation, changelog/release notes and package metadata.
- [ ] Publish only after explicit approval; verify the resulting NuGet package page and perform a clean consumer restore/build/smoke test.
- [ ] Update this checklist and the domain map with evidence, not intention, after each gate passes.

## 5. Suggested implementation order

1. **Contract first — partial:** Experience publication DTO/status semantics and immutable addressing are implemented. Remaining contract work is dependency-hash resolution with WebPage, MicroBundleDomain and FSM_COS owners.
2. **Experience REST vertical slice — implemented in source and exact-head verified:** publication GET/PUT/DELETE, immutable GET, Local/Azure host registration, `RestExperienceClient`, and typed `RestExperiencePublisher` have host/publisher tests. Build/Test #47728640307, Package #47728640341, CiAi observation #47728640322, and Pages artifact/contract validation #47728640699 passed at `752c640678b2e79401b10075cda8cdc399ba61b3`.
3. **Integrity and failure behavior:** retain coverage for corrupt bytes, absent pointer/artifact, storage failure, cancellation, unauthorized/wrong-key mutation, concurrency, and oversized requests; close remaining gaps with tests.
4. **Security:** publisher authorization and opt-in CORS are defined; verify deployment secret handling, rotation, and network exposure before public use.
5. **Discovery branch reconciliation:** retain the unique published-Experience enumeration idea for a paginated/provider-parity decision; no old branch implementation is merged wholesale. Sith remains a pre-publication gate, not a development blocker.
6. **End-to-end consumer proof:** retrieval → verification → composition → activation while preserving current active Experience on failure.
7. **Package validation:** exact-commit CI, package inspection, dependency/API compatibility, clean consumer test.
8. **Release decision:** update the checklist to show evidence; obtain explicit approval before publication.

## 6. Release gate

The REST package is releasable only when all required items above are either completed with linked evidence or explicitly declared out of scope with a documented consumer-compatible decision. Experience publication/retrieval endpoints, the Local filesystem lifecycle test, the typed `RestExperiencePublisher` with readback verification, and the declared-oversize request rejection test are implemented and exact-head Build/Test, Package verification, CiAi observation, and Pages artifact/contract validation passed at `752c640678b2e79401b10075cda8cdc399ba61b3` (runs #47728384836, #47728384787, #47728384851, and #47728385554 respectively). Expanded failure-path coverage, deterministic dependency hash resolution, deployment-level security/limit verification, live Azure proof, end-to-end composition/activation, exact release-candidate compatibility, and the final Sith publication gate remain **open**.

Related tracking: [issue #22 — immutable Experience retrieval through REST](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/22), [issue #10 — published Experience browsing](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/10), [issue #9 — first vertical slice](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/9), [issue #16 — inventory/ontology coverage/placement](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/16), and [issue #20 — zeroth Moniker](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/20).

This document is a working checklist, not a release approval and not evidence that any unchecked item has been implemented.



## Verification history and current disposition

The dated checkpoints below are condensed audit history; the summary and implementation inventory above are authoritative for current status.

| Milestone | Evidence | What it establishes (and does not establish) |
|---|---|---|
| Address-map identity guard (`82271089`, regression test `7b162797`) | [Build/Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39203052887), [Package](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39203052856), [regression Build/Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39203067246), [regression Package](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39203067232) | Rejects disagreement between map key and immutable address identity; does not choose the correct dependency hash. |
| Concurrent preload atomicity (`d056631a`, `ecbffebb`) | [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39275320275), [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39275320137) | Conflicting concurrent closures fail closed; no retry/merge policy is defined. |
| Cancellation atomicity (`ea3dfb80`, refined by `bf47e44b`) | [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39278539302), [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39278539175) | Cancellation is checked before commit and failed preload stays unresolved. The lock-contention test still uses broad `ThreadState.WaitSleepJoin` evidence, which does not prove the worker is waiting on this specific monitor. |
| Coverage collector correction (`529a7c12`, `6358720b`) | [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39320677860), [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39320677873) | Four test assemblies passed 52 tests with zero failures; logs showed no missing-collector warnings. Package artifacts were built for verification only. |
| Previous documentation checkpoint (`cab389d0`) | [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39321546705), [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39321546688) | Both required workflows passed at that checkpoint; `test` and `source-integration` passed; `verify` passed; `publish` was skipped. Superseded by the current documentation checkpoint below. |
| Prior documentation checkpoint (`d735fa75`) | [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39321974469), [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39321974465) | Both required workflows passed at that checkpoint; superseded by the later documentation reconciliation. |

| Current documentation checkpoint (`23e43b0c`) | [Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39325912503), [Package verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/39325912531) | Both required workflows passed; `test` and `source-integration` passed; package `verify` passed and `publish` was skipped. This verifies the documentation checkpoint only, not the open integration/security/release gates. |

**Current disposition: NOT RELEASE-READY.** The exact-head source `752c640678b2e79401b10075cda8cdc399ba61b3` passed Build/Test #47728640307 (181 standard tests and 194 source-integrated tests, zero failures), Package verification #47728640341, CiAi observation #47728640322, and Pages artifact/contract validation #47728640699. The Local cache-repair regression is included in the passing suite; ordinary repository writes remain create-only. The Pages instrument now explains this boundary and distinguishes ConstructorBots' RTS domain from an optional future artifact handoff. Sith #515 still reports eight branches, but this is a pre-publication gate and does not block development. The additive portable catalog still requires digest pins; digestless trusted-catalog selection, unavailable-storage/cycle/projection-failure proof, portable Experience-manifest handoff, end-to-end host activation, live Azure evidence, and final package compatibility remain open. No package was published and no Pages deployment occurred.