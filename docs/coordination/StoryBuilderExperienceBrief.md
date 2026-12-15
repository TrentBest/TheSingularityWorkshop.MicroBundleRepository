# MicroBundleRepository — StoryBuilder Pages Experience Brief

**Status:** current `development` candidate `df2202c8c2781befd32ad50e2bcbd5847a323880`; portable REST closure preload now reserves all platform-local ontology slots in one FSM_COS batch compare-and-swap write after artifact, materialized identity, and dependency-projection validation. Exact-head Build/Test [#49028079813](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49028079813), Package [#49028079787](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49028079787), CiAi Repository Observation [#49028079838](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49028079838), and Pages artifact/manifest validation [#49028080487](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49028080487) all passed. Sith Policy [#49028079793](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49028079793) remains fail-closed because extra branches remain. The Pages deployment job was skipped; no deployment or independent public-route verification is claimed.
**Repository owner:** MicroBundleRepository  
**Narrative/design coordinator:** StoryBuilder  
**Technical truth and evidence owner:** MicroBundleRepository  
**Related shared contract:** [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md)  
**Coordination issue:** [StoryBuilder #26](https://github.com/TrentBest/StoryBuilder/issues/26)

## Identity

- **Purpose:** Store, resolve, verify, and deliver immutable, versioned MicroBundle artifacts while keeping repository storage identity separate from portable capability identity and runtime composition.
- **Visitor:** A Workshop creator, capability author, integrator, or technically curious visitor.
- **After the opening:** The visitor should understand that a MicroBundle is a versioned artifact; its portable identity is canonical ontology + exact version + SHA-256; Repository maps that identity to a private storage address and verifies the bytes; FSM_COS—not Repository—owns dependency closure and composition.
- **Primary destination:** Repository-owned GitHub Pages destination; not yet deployed or publicly verified.
- **Return path:** Implemented as the Jazz Hands link in the site header, returning visitors to the shared StoryBuilder Pages experience; broader Workshop atlas continuity remains subject to StoryBuilder review.

## Opening cinematic — aligned to the shared 20–45 second sequence

| Beat | Visitor sees / hears | Purpose | Evidence classification |
|---|---|---|---|
| Arrival | An artifact capsule enters a dark Workshop intake instrument | Establish Repository as the artifact-delivery instrument | Illustrative scene framing |
| Purpose | Portable capability identity and the private storage boundary resolve | Explain why exact, immutable artifacts must travel without leaking local handles | Implemented contract |
| Composition | The artifact crosses clearly labelled Domain, Repository, FSM_COS, and execution boundaries | Explain how the Repository fits into the wider Workshop without claiming it composes or activates | Architecture |
| Proof | SHA-256 verification, create-only persistence, and scoped cache repair are shown beside exact-head workflow evidence | Demonstrate what is implemented and what has been verified | Implemented contract + exact-revision verification |
| Handoff | The visitor receives scene controls and direct links into the artifact dossier | Move from the short opening into source, tests, workflow evidence, and open gates | Implemented interaction |

**Narrative motif:** “Identity is the promise. Bytes are the evidence. Composition is another system's responsibility.”

## Navigation model

- **Primary mode:** Domain-specific instrument / guided artifact dossier.
- **Why not FPS/RPG:** The domain is immutable artifact delivery, identity reconciliation, storage integrity, and trust boundaries. First-person movement or click-to-move would add spectacle without making the implementation easier to understand.
- **Implemented opening controls:** Next/Previous scene, Skip / Explore now, Replay, keyboard navigation, and a visible evidence console. Interactive identity/verification inspection remains a planned extension.
- **Data rule:** Any interactive artifact or verification trace must be backed by a real, read-only fixture or an actual repository endpoint. Static sample values must be labelled illustrative; the public site must never expose publisher credentials or imply anonymous write access.

## Technical truth and evidence

| Visitor-facing claim | Classification | Implementation / evidence |
|---|---|---|
| Portable artifact revision is canonical ontology + exact version + SHA-256 | Implemented | [Identity reconciliation](../IDENTITY_RECONCILIATION.md) |
| Repository-local numeric storage handles are private and are not portable identity | Implemented | [Identity reconciliation](../IDENTITY_RECONCILIATION.md) |
| REST mutation requires the Workshop publisher credential and fails closed when it is not configured | Implemented | REST host Program.cs; host authorization tests |
| Typed REST producer uploads opaque Experience bytes and verifies exact artifact/publication readback | Implemented and exact-head verified by Build/Test #47728640307 and Package #47728640341 at `752c640678b2e79401b10075cda8cdc399ba61b3` | [RestExperiencePublisher](../../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest/RestExperiencePublisher.cs), [publisher tests](../../tests/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Tests/RestExperiencePublisherTests.cs) |
| Local read-through cache repairs corrupt cache bytes only from a matching origin artifact that validates against the requested SHA-256; ordinary repository writes remain create-only | Implemented and exact-head verified by Build/Test #47728640307 (181 standard tests; 194 source-integrated tests) | [cache adapter](../../src/Local/TheSingularityWorkshop.MicroBundleRepository.Local/CachingMicroBundleRepository.cs), [filesystem repair boundary](../../src/Local/TheSingularityWorkshop.MicroBundleRepository.Local/FileSystemMicroBundleIdentityRepository.cs), [regression tests](../../tests/Local/TheSingularityWorkshop.MicroBundleRepository.Local.Tests/CachingMicroBundleRepositoryTests.cs) |
| Authorized Experience writes reject declared oversized request bodies before JSON/Base64 binding; the host sets a server request-body cap for streaming bodies where supported | Implemented and exact-head verified by Build/Test #47728640307; `Artifact_WriteRejectsDeclaredOversizedRequestBeforeStorageAccess` verifies 413 with no repository read/write | [REST host middleware](../../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Host/Program.cs), [host regression test](../../tests/REST.Host/TheSingularityWorkshop.MicroBundleRepository.Rest.Host.Tests/ExperienceEndpointTests.cs) |
| Filesystem and Azure adapters implement the repository artifact contract | Implemented in source; live Azure proof remains separate | Core, Local, and Azure projects/tests |
| Local Experience artifact storage is immutable and SHA-256 verified; publication pointers persist separately with serialized last-writer-wins updates, race-safe concurrent reads, and bounded lock acquisition | Implemented and Build/Test verified on exact candidate `de17551995614f64d9cf778fac73b9048bc62e6a` by #48470141275 | [Local provider contract](../LOCAL_EXPERIENCE_PROVIDERS.md), [provider tests](../../tests/Local/TheSingularityWorkshop.MicroBundleRepository.Local.Tests/FileSystemExperienceProviderTests.cs) |
| Additive FSM_COS source integration resolves digest-pinned portable closure, verifies materialized identity, and validates both Domain dependency projections before publishing its in-memory catalog generation | Implemented in source; exact-head standard and source-integration jobs passed in Build/Test #48236832958. Regression coverage proves dependency-projection mismatch is rejected before persistent platform-slot allocation, leaving the slot store empty | [Portable catalog](../../src/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS/RestPortableMicroBundleCatalog.cs), [tests](../../tests/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests/RestPortableMicroBundleCatalogTests.cs), [ordering fix](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/0008e4fdaefe5f2085b54efd4436f80f7887e645), [regression assertion](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/7f49528d5963a3cec0e29b14591389a8e4bc2c19) |
| Portable resolution returns the verified artifact alongside its binding; FSM_COS reuses it rather than downloading the payload twice | Implemented and exact-head verified: REST regression asserts one identity lookup + one payload fetch; two-artifact closure regression asserts four requests rather than six in Build/Test #48236832958 | [REST resolution](../../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest/RestMicroBundleRepository.cs), [REST regression](../../tests/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Tests/RestMicroBundleRepositoryTests.cs), [closure request-count regressions](../../tests/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests/RestPortableMicroBundleCatalogTests.cs) |
| A published Experience can be retrieved and activated end-to-end by a host | Planned / unproven | Tracked cross-repository work; do not portray as complete |

## Visual, audio, and ownership boundaries

- **StoryBuilder:** shared visitor narrative grammar, continuity, scene sequencing, and Workshop handoff.
- **MicroBundleRepository:** artifact identity, storage/delivery explanation, source-backed evidence, and repository-specific authored assets.
- **MicroBundleDomain:** capability contracts and portable identity semantics.
- **FSM_COS:** dependency closure, local slot mapping, composition, and arbitration.
- **FSM_Execution:** runtime execution boundaries.
- **CiAi:** build/test/policy evidence and the reusable Pages artifact/deployment contract.
- **ConstructorBots:** potential producer of opaque, versioned Experience artifacts; `RestExperiencePublisher` provides the typed transport/readback path, while ConstructorBots retains ownership of its payload serialization and construction semantics. No runtime integration or dependency is claimed.
- **Renderer / Visualize:** optional future visual backends; no integration should be implied until source and test evidence establish it.
- **Audio:** optional original or appropriately licensed material only. No autoplay; sound-off must preserve the full explanation. Audio authoring/playback integration is not claimed.

## Pages delivery boundary

A repository-owned static site and Pages workflow now exist on development. Pushes and pull requests build and validate the static artifact, include the CiAi manifest/progress declarations, and stamp exact source SHA plus Actions run/attempt provenance. The workflow calls the pinned CiAi repository-contract validator and uses the pinned CiAi Pages deployer only for a manual dispatch on development with deploy=true. The current Artifact Exchange proof scene explains immutable SHA-256 Experience bytes, separate publication pointers, race-safe concurrent reads, bounded lock acquisition, and the last-writer-wins/no-CAS consistency boundary; it links directly to `docs/LOCAL_EXPERIENCE_PROVIDERS.md`. Exact-head Pages artifact assembly and CiAi manifest/progress validation passed in [run #48470141010](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/48470141010) at `de17551995614f64d9cf778fac73b9048bc62e6a`; both the canonical branch-pair gate and deployment were skipped. The CiAi observer wait was extended from 15 to 30 minutes in `a94766ca745e05e1fc47f494787498cd7114bf91`; it passed on the current candidate.

No deployment has occurred and no public route is claimed. Ordinary pushes and pull requests cannot deploy. The workflow must be available on the repository's default branch before GitHub's workflow_dispatch interface can be used for the development ref; no merge to master is authorized by this brief. No credentials or secrets are required for static build validation.

## Acceptance before promotion

- [ ] StoryBuilder reviews and accepts the shared narrative/handoff shape (latest implementation/evidence update posted to [issue #26](https://github.com/TrentBest/StoryBuilder/issues/26)).
- [ ] Repository owner reviews every technical claim and source reference.
- [ ] Opening has Skip, Replay, captions/transcript, reduced-motion behavior, and a sound-off equivalent.
- [ ] The visitor can inspect real source-backed evidence without exposing write credentials.
- [ ] Illustrative fixtures are visibly distinguished from live repository data.
- [ ] A responsive, keyboard-accessible instrument works at desktop and narrow widths.
- [x] Pages build provenance is generated with exact source SHA, workflow, run ID, and attempt; Pages artifact and pinned CiAi contract validation passed in run #48470141010.
- [ ] StoryBuilder accepts the destination and shared handoff grammar.
- [x] Exact-revision Build/Test #48470141275, Package #48470140759, CiAi observation #48470141314, and Pages artifact/contract validation #48470141010 passed at `de17551995614f64d9cf778fac73b9048bc62e6a`. Sith branch policy remains an owner-cleanup gate; no publication or deployment is claimed.
- [ ] Deployment is separately authorized; public route and runtime behavior are independently observed.

**Promotion:** Candidate only. Site source and manually gated build/deployment workflow exist on development; no Pages deployment, publication, or live browser-backed repository interaction is claimed.


## Portable slot reservation follow-up — 2026-12-12

The REST portable catalog now calls FSM_COS `PlatformMicroBundleSlotIndex.ResolveOrAssignMany` once, after the complete closure has been retrieved, materialized, digest-verified, and checked for portable/Domain dependency projection parity. The durable slot snapshot therefore advances once for a new multi-bundle closure rather than persisting a prefix one ontology at a time. Exact-head tests assert a two-node closure advances one revision and that cancellation after the atomic reservation but before catalog publication leaves the complete stable slot set reserved while the catalog remains unpublished. A complete unused slot batch may remain after late cancellation; no partial catalog generation becomes visible. This does not implement an atomic preload-plus-host-activation transaction or the direct portable Experience-manifest entry point.

## Repository preload staging update — 2026-12-15 UTC

The portable REST catalog now rejects concurrent or repeated preload attempts before repository I/O or durable slot allocation. The guard is claimed under the catalog gate, released in `finally`, and failed staging can therefore be retried with an isolated fresh attempt. The exact implementation is [RestPortableMicroBundleCatalog.cs](../../src/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS/RestPortableMicroBundleCatalog.cs).

The validated closure is projected and checked before the slot index is touched. Slot assignment then uses one complete-batch durable snapshot compare-and-swap operation. Cancellation semantics are intentionally precise:

- Cancellation before the batch write leaves the slot snapshot unchanged.
- Cancellation immediately after the batch write can leave the complete batch of ontology-to-slot reservations durable.
- In that latter case, the catalog publishes no binding set and exposes no loaded bundles. A later isolated attempt can reuse the stable reservations.
- No prefix of the candidate closure is durably assigned, and no partial catalog generation is published.

Regression coverage in [RestPortableMicroBundleCatalogTests.cs](../../tests/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests/RestPortableMicroBundleCatalogTests.cs) verifies pre-I/O reuse rejection, pre-reservation cancellation with no published bindings, and post-reservation cancellation with a complete two-entry slot snapshot but no published catalog bindings. The earlier exact-head Build/Test run [#49432017439](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49432017439) passed standard tests and source integration for the two implementation commits [e743498](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/e74349894b46228d5dedbc535e466ce5ede3f33e) and [e5fa002](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/e5fa0022b490d92ebe630d88849abae680ada40a).

The Pages proof station previously described slot allocation as individual writes. That statement was stale. Site commit [d81d5e2](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/d81d5e24224081ddd9a069968e162adc0c1d590e) now describes the single complete-batch write and the post-write cancellation reservation semantics. This is a source/documentation correction only; it does not itself rebuild or deploy Pages.

StoryBuilder should preserve the Repository's role as artifact delivery and integrity authority, while FSM_COS owns the platform-local slot projection and composition. The browser instrument remains an evidence-led teaching experience, not a live repository console or runtime activation surface.


## Concurrent preload and retry regression update — 2026-12-15 UTC

The portable catalog now has exact-head regression coverage for two additional staging guarantees:

- A second caller arriving while a preload is blocked inside repository I/O is rejected before it can issue another repository request, reserve slots, or publish bindings.
- A materializer failure releases the staging guard. The same catalog can be retried; the failed attempt leaves the slot index and published bindings unchanged, and the successful retry publishes the complete closure.

The tests are in [RestPortableMicroBundleCatalogTests.cs](../../tests/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests/RestPortableMicroBundleCatalogTests.cs). Exact-head Build and Test [#49441981392](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49441981392) passed both the standard test job and the source-integrated build/test job at [036e1b6](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/036e1b6a78b9776b25328a1bc9ec1a87415667bf). The Sith Policy check remains non-compliant because the repository has six noncanonical branches in addition to `development` and `master`; those branches remain untouched pending owner review. This source/test update did not run a Pages deployment or package publication.

The architecture guide was also corrected at [afbfaf9](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/afbfaf9d84626ce96bb4b100480d7d3c584befe9): Azure does not simply map a portable identity directly to an artifact path. The adapter persists a purpose-built identity-binding index and reservation blobs, commits immutable artifact bytes before the ETag-conditional binding update, and may leave an unreferenced artifact if the index commit fails. The index is not a general-purpose database or dependency catalog. The filesystem adapter uses its own durable index and lock-file coordination.

For the visitor experience, keep this as a source-backed explanation of repository integrity and staging guarantees. Do not present it as live repository inventory, live Azure status, an activated Experience, or a playable runtime. The latest Pages artifact validation remains the prior validated source revision; a fresh Pages build is still required after the current documentation commits, and deployment remains separately gated.


## Identity-boundary and visitor-proof refresh — 2026-12-15 UTC

The visitor-facing Purpose/Proof scenes and destination declaration were refreshed to explain the actual portable identity boundary:

- Portable revision identity is `(canonical ontology, exact version, SHA-256)`.
- The repository persists a repository-scoped numeric storage address. Its REST identity-binding DTO may return that local `BundleId` for repository-scoped compatibility routes; it is not a secret, a portable identity, a Domain runtime ID, or an FSM_COS platform slot.
- Azure writes immutable artifact bytes before its ETag-conditional identity-index commit. A failed index commit may leave an unreferenced artifact blob, but must not publish a false identity binding. The index is a purpose-built binding record, not a general-purpose database or dependency catalog.
- Filesystem mode uses a durable binding file and exclusive lock-file coordination; sudden-power-loss directory metadata durability remains explicitly bounded in the documentation.

The source-facing copy now says creators must not confuse repository-scoped handles with portable identity; it no longer implies the local handle is never visible in a REST response. The source/test evidence for concurrent preload rejection and failed-staging retry remains [Build/Test #49441981392](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49441981392). The refreshed static Pages artifact now needs its own exact-head validation; no deployment is claimed.

Branch reconciliation was refreshed at [870f4d4](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/870f4d4155204e850e0a25323a95c4d2b4fd95e8): six noncanonical branches remain divergent, none is approved for deletion in this audit, and the two open drafts #21/#31 have current selective-reconciliation comments. Keep the shared narrative clear that Repository is the “where” boundary; FSM_COS owns “how” composition; StoryBuilder owns visitor narrative and continuity.


## Federation scope guard — 2026-12-15 UTC

The repository contract is portable, but this repository does not currently implement a federation plane. The new [Federation status boundary](../FEDERATION_STATUS.md) explicitly distinguishes the implemented foundation (portable exact revision identity, repository-local binding, immutable byte delivery, SHA-256 verification, filesystem/Azure providers, REST transport) from future federation services (directory, admission, trust/licensing, cross-repository routing, failover, attestations).

For the visitor narrative:
- It is accurate to say that the Core contract can be implemented by independently operated repositories.
- It is not accurate to imply that this repository currently discovers, admits, authenticates, routes to, or fails over across arbitrary remote repositories.
- Keep external hosting as an architectural interoperability possibility, not a live federation feature.
- Keep the boundary intact: Repository delivers exact verified bytes; a future federation/governance layer selects admitted sources; FSM_COS resolves closure and composes; FSM_Execution executes.
- No live multi-repository federation, publisher attestation, credential exchange, or end-to-end Experience activation is proven by the static Pages experience.

This clarification is documentation-only. It does not add federation code, credentials, provider configuration, deployment, or package publication.


## Exact-head evidence handoff — 2026-12-15 UTC

The repository's current development candidate is [`70fda3a3e6aa7a3cf7476faa38901e59493a248f`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/commit/70fda3a3e6aa7a3cf7476faa38901e59493a248f). Its exact-head evidence is now complete:

- [Build and Test #49458248807](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49458248807): standard and source-integrated build/test jobs passed.
- [Package verification #49458248887](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49458248887): Core, Azure, REST, FSM_COS integration packages and clean-consumer validation passed; publication skipped.
- [CiAi observation #49458248760](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49458248760): passed.
- [Pages artifact and CiAi contract validation #49458249130](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49458249130): static experience artifact, repository manifest, weighted progress, and exact-commit AgentOnboarding admission validation passed; deployment skipped.
- [Sith Policy #49458248776](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49458248776): still fails closed because eight branches remain instead of the canonical `development` + `master` pair.

StoryBuilder may treat this as a validated source/artifact candidate, not a public deployment. The Repository's current experience is a guided static artifact dossier—not a live repository/Azure console, global federation service, playable runtime, or activated Experience. Keep the federation scope guard in [FEDERATION_STATUS.md](../FEDERATION_STATUS.md) authoritative. No Pages deployment, package publication, merge, or branch cleanup was performed.