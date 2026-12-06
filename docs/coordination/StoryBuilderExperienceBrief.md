# MicroBundleRepository — StoryBuilder Pages Experience Brief

**Status:** candidate Pages implementation on development; exact-head Build/Test #773, Package #761, CiAi observation #309, and Pages artifact/contract validation #72 passed at `f8a5c3ca8f029421e6e691f247314ce79ac24608`; StoryBuilder review and deployment authorization remain open  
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

## Opening cinematic — proposed 20–45 second sequence

| Beat | Visitor sees / hears | Purpose | Evidence classification |
|---|---|---|---|
| Threshold | An artifact capsule enters a dark Workshop intake instrument; identity fields resolve around it | Establish the repository as the artifact-delivery boundary | Illustrative scene framing |
| Reveal | Canonical ontology, exact version, and SHA-256 lock into one immutable revision seal | Explain portable identity without exposing local storage handles | Implemented contract; visual treatment illustrative |
| Verification | A byte stream is checked against its digest; mismatch visibly rejects the candidate | Explain integrity verification and fail-closed delivery | Implemented contract; live browser verification not yet connected |
| Handoff | Verified artifact moves across a clearly labelled boundary into the FSM_COS composition system | Explain Repository versus composition ownership | Architectural relationship; end-to-end host activation remains unverified |
| Invitation | Visitor opens an artifact dossier and explores identity, storage, verification, and evidence panels | Hand control to an explorable instrument | Planned interaction |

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
| Typed REST producer uploads opaque Experience bytes and verifies exact artifact/publication readback | Implemented and exact-head verified by Build/Test #773 and Package #761 at `f8a5c3ca8f029421e6e691f247314ce79ac24608` | [RestExperiencePublisher](../../src/REST/TheSingularityWorkshop.MicroBundleRepository.Rest/RestExperiencePublisher.cs), [publisher tests](../../tests/REST/TheSingularityWorkshop.MicroBundleRepository.Rest.Tests/RestExperiencePublisherTests.cs) |
| Local read-through cache repairs corrupt cache bytes only from a matching origin artifact that validates against the requested SHA-256; ordinary repository writes remain create-only | Implemented and exact-head verified by Build/Test #773 (180 standard tests; 193 source-integrated tests) | [cache adapter](../../src/Local/TheSingularityWorkshop.MicroBundleRepository.Local/CachingMicroBundleRepository.cs), [filesystem repair boundary](../../src/Local/TheSingularityWorkshop.MicroBundleRepository.Local/FileSystemMicroBundleIdentityRepository.cs), [regression tests](../../tests/Local/TheSingularityWorkshop.MicroBundleRepository.Local.Tests/CachingMicroBundleRepositoryTests.cs) |
| Filesystem and Azure adapters implement the repository artifact contract | Implemented in source; live Azure proof remains separate | Core, Local, and Azure projects/tests |
| Additive FSM_COS source integration resolves digest-pinned portable closure and validates the materialized identity and dependency projection before publishing its in-memory catalog generation | Implemented in source; Build/Test #773 passed the source-integration suite (23 FSM_COS adapter tests), including cycle, missing-transitive-artifact, and dependency-projection mismatch cases | [Portable catalog](../../src/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS/RestPortableMicroBundleCatalog.cs), [tests](../../tests/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests/RestPortableMicroBundleCatalogTests.cs) |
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

A repository-owned static site and Pages workflow now exist on development. Pushes and pull requests build and validate the static artifact, include the CiAi manifest/progress declarations, and stamp exact source SHA plus Actions run/attempt provenance. The workflow calls the pinned CiAi repository-contract validator and uses the pinned CiAi Pages deployer only for a manual dispatch on development with deploy=true.

No deployment has occurred and no public route is claimed. Ordinary pushes and pull requests cannot deploy. The workflow must be available on the repository's default branch before GitHub's workflow_dispatch interface can be used for the development ref; no merge to master is authorized by this brief. No credentials or secrets are required for static build validation.

## Acceptance before promotion

- [ ] StoryBuilder reviews and accepts the shared narrative/handoff shape.
- [ ] Repository owner reviews every technical claim and source reference.
- [ ] Opening has Skip, Replay, captions/transcript, reduced-motion behavior, and a sound-off equivalent.
- [ ] The visitor can inspect real source-backed evidence without exposing write credentials.
- [ ] Illustrative fixtures are visibly distinguished from live repository data.
- [ ] A responsive, keyboard-accessible instrument works at desktop and narrow widths.
- [x] Pages build provenance is generated with exact source SHA, workflow, run ID, and attempt; Pages artifact and pinned CiAi contract validation passed in run #72.
- [ ] StoryBuilder accepts the destination and shared handoff grammar.
- [x] Exact-revision Build/Test #773 (180 standard tests; 193 source-integrated tests), Package verification #761, CiAi observation #309, and Pages artifact/contract validation #72 passed at `f8a5c3ca8f029421e6e691f247314ce79ac24608`.
- [ ] Deployment is separately authorized; public route and runtime behavior are independently observed.

**Promotion:** Candidate only. Site source and manually gated build/deployment workflow exist on development; no Pages deployment, publication, or live browser-backed repository interaction is claimed.
