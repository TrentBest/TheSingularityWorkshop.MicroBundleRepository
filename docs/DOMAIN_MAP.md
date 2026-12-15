# MicroBundle domain map

> Evidence-backed map of the current MicroBundle lifecycle across MicroBundleDomain, MicroBundleRepository, FSM_COS composition, and FSM_Execution. This is an implementation inventory, not a claim that every proposed lifecycle stage exists.

**Status vocabulary:** **Implemented + unit-tested** means source and a corresponding test exist in this branch; **implemented, proof incomplete** means source exists but the checked-in tests do not prove the whole production path; **proposed / gap** means it must not be presented as working behavior.

## Ownership map

| Concern | Owner | Evidence | Current status |
|---|---|---|---|
| Capability identity, version, dependencies, providers, load/arbitration contract | [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/IMicroBundle.cs) | [Domain architecture](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/docs/ARCHITECTURE.md) | Implemented; independent of repository/host |
| Authoring description and configurable fields | MicroBundleDomain | [MicroBundleDefinition.cs](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/MicroBundleDefinition.cs) | Implemented; schema/default ownership and Experience override-only rule still tracked in [Domain #11](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/11) |
| Immutable MicroBundle artifact address and SHA-256 verification | Repository Core | [Address](../src/Core/TheSingularityWorkshop.MicroBundleRepository.Core/MicroBundleArtifactAddress.cs) · [Artifact](../src/Core/TheSingularityWorkshop.MicroBundleRepository.Core/MicroBundleArtifact.cs) · [tests](../tests/Core/TheSingularityWorkshop.MicroBundleRepository.Core.Tests/MicroBundleArtifactTests.cs) | Implemented + unit-tested |
| Durable MicroBundle bytes | Repository Core + Local/Azure adapters | [contract](../src/Core/TheSingularityWorkshop.MicroBundleRepository.Core/IMicroBundleRepository.cs) · [local adapter](../src/Local/TheSingularityWorkshop.MicroBundleRepository.Local/FileSystemMicroBundleIdentityRepository.cs) · [Azure adapter](../src/Azure/TheSingularityWorkshop.MicroBundleRepository.Azure/AzureMicroBundleRepository.cs) | Ordinary filesystem and Azure writes are create-only at content-addressed paths; byte-identical retries are idempotent and conflicting existing bytes fail closed. The Local read-through cache has a separate repair path that replaces a corrupt cache entry only from origin bytes verified against the requested SHA-256. Local regression tests cover write immutability and cache recovery; live Azure proof remains separately tracked |
| Artifact inventory | Observer contract + REST host | [REST host](../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Host/Program.cs) · [observer contract](../src/Core/TheSingularityWorkshop.MicroBundleRepository.Core/IMicroBundleRepositoryObserver.cs) | MicroBundle inventory route exists; not a semantic dependency catalog |
| Read-through artifact cache | Local adapter | [cache](../src/Local/TheSingularityWorkshop.MicroBundleRepository.Local/CachingMicroBundleRepository.cs) · [tests](../tests/Local/TheSingularityWorkshop.MicroBundleRepository.Local.Tests/CachingMicroBundleRepositoryTests.cs) | Persistent cache is keyed by the complete immutable artifact address; verified hits avoid origin reads; misses fetch and persist verified origin bytes; corrupt cache entries are repaired only from a matching verified origin artifact; writes go to origin before warming cache. Publication-pointer caching and eviction policy are not part of this adapter |
| Immutable Experience bytes | Repository Core + Local/Azure adapters | [contract](../src/Core/TheSingularityWorkshop.MicroBundleRepository.Core/IExperienceRepository.cs) · [filesystem adapter](../src/Local/TheSingularityWorkshop.MicroBundleRepository.Local/FileSystemExperienceRepository.cs) · [Azure adapter](../src/Azure/TheSingularityWorkshop.MicroBundleRepository.Azure/AzureExperienceRepository.cs) | Local mode persists immutable Experience artifacts under Repository:LocalRoot; Azure mode uses its separately configured Experience container. Exact-address reads validate content identity; host tests cover Local lifecycle and byte integrity. Live Azure execution and end-to-end host activation remain open |
| Mutable current-publication pointer | Repository Core + Local/Azure catalogs + REST host | [contract](../src/Core/TheSingularityWorkshop.MicroBundleRepository.Core/IExperienceCatalog.cs) · [filesystem catalog](../src/Local/TheSingularityWorkshop.MicroBundleRepository.Local/FileSystemExperienceCatalog.cs) · [Azure catalog](../src/Azure/TheSingularityWorkshop.MicroBundleRepository.Azure/AzureExperienceCatalog.cs) · [host routes](../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Host/Program.cs) | GET/PUT/DELETE publication routes and host tests exist; Azure and filesystem-backed Local modes register Experience artifact/catalog adapters; local REST lifecycle tests cover immutable upload, publication lookup, retrieval, unpublish, and byte retention; end-to-end consumer composition/activation proof remains open |
| REST transport for MicroBundle bytes | REST host | [Program.cs](../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Host/Program.cs) | GET/list/PUT routes, Workshop-only mutation authorization, and request limits are implemented and host-tested; deployment origin/key rotation and live hostile-network validation remain operational gates |
| Experience artifact retrieval/publication through REST | REST read client + typed publisher + repository REST host | [read client](../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest/RestExperienceClient.cs) · [typed publisher](../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest/RestExperiencePublisher.cs) · [publisher tests](../tests/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Tests/RestExperiencePublisherTests.cs) · [host routes](../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Host/Program.cs) · [tracked gap #22](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/22) | Read client resolves publication and verifies immutable GET bytes; typed publisher sends the Workshop credential, uploads opaque bytes, and verifies artifact/pointer readback. Local mode is wired to filesystem-backed adapters and Azure mode to the Experience container. Host tests cover Local upload→publish→retrieve→unpublish→retain; publisher tests cover authorization header, exact-byte readback, pointer readback, and unpublish confirmation. Live Azure execution and end-to-end composition/activation remain open |
| Artifact materialization into IMicroBundle | Separate FSM_COS integration package | [materializer contract](../src/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS/IMicroBundleArtifactMaterializer.cs) · [portable materializer](../src/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS/IPortableMicroBundleArtifactMaterializer.cs) · [portable catalog](../src/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS/RestPortableMicroBundleCatalog.cs) · [portable tests](../tests/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests/RestPortableMicroBundleCatalogTests.cs) | Numeric compatibility catalog remains; additive source-integration path resolves SHA-pinned portable roots and transitive dependencies, verifies Repository bytes and returned bundle identity, allocates platform-local slots, records explicit slot ↔ Domain-ID bindings, validates dependency projection/configuration, and publishes only a complete catalog generation. Digestless resolution and Experience-manifest activation remain open; source path is not yet in the released package surface |
| Dependency closure, arbitration, convergence, RuntimeAssembly | FSM_COS | [FSM_COS repository](https://github.com/TrentBest/FSM_COS) | Composition owner; consumes verified artifacts and produces the runtime; not repository or execution responsibility |
| Runtime execution and explicit/nested execution boundaries | FSM_Execution | [FSM_Execution repository](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) | Execution owner; consumes the composed runtime; not artifact storage or composition responsibility |
| Host activation and visual manifestation | WebPage / AnyApp / other hosts | [WebPage](https://github.com/TrentBest/WebPage) · [AnyApp](https://github.com/TrentBest/AnyApp) | Consumer layer; must not be artifact authority |
| Pages visitor experience | Repository + StoryBuilder + CiAi | [experience source](../site/index.html) · [destination declaration](../site/destination.json) · [Pages workflow](../.github/workflows/pages.yml) · [StoryBuilder brief](coordination/StoryBuilderExperienceBrief.md) | Candidate static cinematic and evidence surface; exact-SHA build/provenance and CiAi contract validation are wired; deployment requires manual dispatch with deploy=true and has not occurred |

## Identity reconciliation status

The portable artifact identity implementation is now part of canonical `development`:

- [PR #39](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/39) — durable `(ontology, exact version, SHA-256)` identity and repository-local numeric bindings; merged.
- [PR #40](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/40) — REST ingestion/resolution and Workshop-only publisher authorization; merged.
- [PR #41](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/41) — authenticated identity-aware publisher CLI; merged.

The repository maps portable artifact revisions to private storage handles. It does not redefine `MicroBundleDescriptor.Id` or prove numeric dependency closure. The remaining cross-repository runtime mapping is tracked in [MicroBundleDomain issue #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28) and [MicroBundleDomain's normative identity model](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/docs/IDENTITY_MODEL.md). Do not equate repository-local handles with runtime/domain identifiers.

Current exact-head verification at `70fda3a3e6aa7a3cf7476faa38901e59493a248f`: [Build and Test #49458248807](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49458248807) passed both standard and source-integrated build/test jobs; [Package verification #49458248887](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49458248887) passed Core, Azure, REST, FSM_COS integration package builds and clean-consumer validation; [CiAi Repository Observation #49458248760](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49458248760) passed; [Pages artifact build and pinned CiAi manifest/progress/admission validation #49458249130](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49458249130) passed. Package publication and Pages deployment were skipped by their canonical-branch-pair gates. [Sith Policy #49458248776](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49458248776) remains a pre-publication branch-count failure because eight branches remain; the six noncanonical branches are preserved pending owner review. The exact-head regression coverage for concurrent preload rejection and failed-materialization retry remains in [Build/Test #49441981392](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49441981392) at the earlier implementation commit. Federation scope is explicitly bounded in [FEDERATION_STATUS.md](FEDERATION_STATUS.md).

## Lifecycle: what exists versus what remains

1. **Author capability** — implement `IMicroBundle` and its descriptor/dependencies/load/arbitration contract. See [first MicroBundle guide](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/docs/adventures/01-your-first-microbundle.md).
2. **Describe configuration** — `MicroBundleDefinition` exposes inspectable fields, defaults, bounds and optional stable parameter IDs. The rule that an Experience carries overrides rather than duplicating capability-owned schema is an explicit architectural requirement ([Domain #11](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/11)).
3. **Package artifact** — portable revision identity is `(ontology, exact version, SHA-256)` and maps to a repository-local numeric storage address. The repository verifies the hash when constructing `MicroBundleArtifact`; a hash proves byte identity, not publisher identity or authorization. The storage handle is not `MicroBundleDescriptor.Id`.
4. **Store/retrieve MicroBundle** — `IMicroBundleRepository` has deterministic Get/Put. Local filesystem and Azure implementations exist. The REST host exposes `GET /api/microbundles`, `GET /api/microbundles/{bundleId}/{version}/{contentHash}`, and `PUT` at the latter path.
5. **Resolve an Experience selection** — development maps `GET /api/experiences/{experienceId}/publication` and `GET /api/experiences/{experienceId}/{version}/{contentHash}` and wires Azure-backed Experience storage/catalog in Azure mode. Local mode uses filesystem-backed Experience artifact and publication stores under Repository:LocalRoot; Azure mode uses a separate configured Experience container. Host contract tests pass in current-head CI; end-to-end proof remains open.
6. **Materialize a portable closure and compose** — the additive source-integration catalog resolves SHA-pinned portable roots and transitive dependencies through the complete `(ontology, exact version, SHA-256)` tuple, verifies artifact bytes, independently checks the materializer's returned portable identity, allocates platform-local slots, records explicit slot ↔ Domain-ID bindings, and validates portable-to-Domain dependency/configuration projection before publishing a complete in-memory catalog generation. The current runtime manifest/host still needs an explicit portable Experience-manifest handoff and candidate activation lifecycle; digestless trusted-catalog resolution is not implemented. Track [MicroBundleDomain #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28), repository [#22](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/22), and [FSM_COS #51](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/51).
7. **Activate and operate** — host activation, update/unpublish behavior, retention, provenance/audit, retry policy and live Azure deployment require separate proof. Unpublishing an Experience pointer is designed not to delete immutable bytes.

## Immutable artifact versus mutable publication

```text
Immutable MicroBundle artifact                 Mutable Experience publication
(bundleId, version, SHA-256)                    (experienceId -> artifact address)
            |                                                |
            v                                                v
    artifacts/{id}/{version}/{hash}                publications/{experienceId}
            |                                                |
            +-- bytes do not change                           +-- pointer may move
            +-- hash identifies bytes                        +-- unpublish removes pointer
            +-- can be retained                               +-- does not imply artifact deletion
```

Do not conflate:
- **identity** (which exact bytes),
- **publication** (which artifact is currently selected),
- **inventory** (what bytes a repository reports storing),
- **ontology coverage** (which semantic ranges a node can serve),
- **placement** (where a node/storage endpoint lives),
- **composition** (what gets loaded and how it interacts).

Inventory, ontology coverage, and placement are different queries; see [#16](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/16) and [#15](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/15).

## Coverage matrix and open contracts

| Area | Evidence-backed status | Decision or proof still needed |
|---|---|---|
| Hash/integrity | Artifact constructors compute SHA-256 and reject mismatch | Add corruption-path tests for each adapter and REST mapping |
| Publisher authenticity | Not provided by SHA-256 alone | Define trusted publisher/signature or provenance policy; decide who may PUT/publish |
| REST access control | Every MicroBundle and Experience mutation requires `Repository:WorkshopPublisherKey` via `X-Workshop-Publisher-Key`; missing server configuration returns 503 and missing/incorrect caller credentials return 401. CORS is opt-in through `Repository:AllowedCorsOrigins` | Deployment must configure the intended trusted origins and protect/rotate the Workshop publisher credential; verify network exposure and secret handling. CORS is not authorization |
| Payload limits | MicroBundle PUT has a configurable `Repository:MaxMicroBundleRequestBytes` cap (default 16 MiB) and server request-body enforcement; Azure Experience reads/writes have configurable artifact caps (default 10 MiB) | Verify deployment-level streaming/chunked enforcement and live Azure read behavior; review buffering, concurrency and request-duration limits |
| Local immutability | Filesystem writes are now write-once at content-addressed paths; repeat writes succeed only for byte-identical content, and conflicting/corrupt pre-existing bytes fail closed. | Implemented + unit-tested; live filesystem crash/power-loss and cross-provider parity remain separate operational concerns |
| Experience REST | Publication lookup, immutable GET, authenticated PUT/DELETE, read client, typed publisher with readback verification, and host/publisher tests exist; exact-head Build/Test, Package, CiAi observation, and Pages/contract checks passed at `f8a5c3ca8f029421e6e691f247314ce79ac24608` | Prove live Azure read-limit behavior and the complete publication → immutable bytes → verification → composition/activation path, including failed-candidate retention |
| Artifact cache | `CachingMicroBundleRepository` provides a persistent read-through cache keyed by the complete immutable artifact address. Cache hits are SHA-256 verified; misses retrieve from origin; corrupt entries are repaired only from a verified matching origin artifact; writes reach origin before cache warming. Local tests cover cold reads, restart reuse, corruption recovery, version/hash separation, cancellation, and failed origin writes | Publication-pointer freshness, cache eviction/size policy, and host-level offline behavior remain separate policy decisions |
| Publication concurrency | Azure catalog writes the publication blob | Define atomic/concurrent update expectations and conditional writes/versioning |
| Artifact lifecycle | Unpublish leaves artifact bytes | Define retention, tombstones, garbage collection, legal/audit needs before deletion behavior |
| Observability | MicroBundle observer reports artifact address/size/modified time | Define stable operational event, retry/failure, audit and health semantics |
| Azure proof | Azure adapter and live-test source exist; no live run asserted here | Record a successful run against an explicitly provisioned development account before claiming cloud validation |
| End-to-end Moniker | [#20](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/20) tracks ID reconciliation and delivery | Reconcile WebPage 2110 vs Experience 3101 / wave-motion 3102 before publishing; then prove download → verify → materialize → compose → activate |

## Recommended next vertical slice

Keep the first proven slice deliberately narrow:

1. Create a test artifact with a known ID/version/hash.
2. PUT it to local repository storage, then GET by the complete address.
3. Verify exact bytes and rejection of corrupted bytes.
4. Fetch it through the REST endpoint and materialize it using the composition-side materializer.
5. Extend and integrate the existing Experience publication-pointer lookup and immutable GET; do not treat route-level tests as end-to-end consumer proof.
6. Compose the retrieved MicroBundle through FSM_COS and prove the host consumes that result.
7. Repeat against Azure only after a configured integration environment is available.

The source of truth is the code and tests linked above. The diagram in [microbundle-lifecycle.svg](images/microbundle-lifecycle.svg) is a visual index, not a substitute for tests.


## Current preload-staging verification — 2026-12-15 UTC

The portable catalog staging guard now has explicit regression coverage for both concurrent admission and retry after a failed staging attempt:

- A second preload caller arriving while the first is blocked in repository I/O is rejected before issuing another repository request or reserving platform slots.
- A materializer failure releases the in-progress guard; the failed attempt leaves no slot assignment or published catalog binding, and a subsequent attempt can successfully preload the closure.

Exact-head Build and Test [#49441981392](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49441981392) passed both the standard test job and the source-integrated build/test job at [036e1b6](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/036e1b6a78b9776b25328a1bc9ec1a87415667bf). Package verification, CiAi observation, and Pages artifact validation passed on the immediately preceding documentation candidate [2172ac4](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/2172ac45f83ff8c151557e9daefe2a79a54f57d4); the Pages deployment and package publication jobs were skipped. Subsequent visitor-copy and branch-audit documentation commits have their own CI/Pages workflows pending and are not represented as passed here.

The latest live branch inventory is eight refs: `development`, `master`, and six noncanonical branches. The refreshed [branch reconciliation audit](BRANCH_RECONCILIATION.md) compares all six against development head `abd5b791e39149bfd2ed6062bf89c55eb26d9389`; none is approved for deletion in that refresh. Sith policy remains fail-closed until the owner manually reconciles the exact canonical pair.
