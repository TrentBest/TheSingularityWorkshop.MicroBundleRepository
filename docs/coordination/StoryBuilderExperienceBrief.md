# MicroBundleRepository — StoryBuilder Pages Experience Brief

**Status:** candidate brief for StoryBuilder review; not an implemented Pages experience  
**Repository owner:** MicroBundleRepository  
**Narrative/design coordinator:** StoryBuilder  
**Technical truth and evidence owner:** MicroBundleRepository  
**Related shared contract:** [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md)  
**Coordination issue:** [StoryBuilder #26](https://github.com/TrentBest/StoryBuilder/issues/26)

## Identity

- **Purpose:** Store, resolve, verify, and deliver immutable, versioned MicroBundle artifacts while keeping repository storage identity separate from portable capability identity and runtime composition.
- **Visitor:** A Workshop creator, capability author, integrator, or technically curious visitor.
- **After the opening:** The visitor should understand that a MicroBundle is a versioned artifact; its portable identity is canonical ontology + exact version + SHA-256; Repository maps that identity to a private storage address and verifies the bytes; FSM_COS—not Repository—owns dependency closure and composition.
- **Primary destination:** Not yet implemented or published.
- **Return path:** A shared Workshop destination/atlas handoff, to be implemented with StoryBuilder's navigation contract.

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
- **Proposed controls:** Select an identity field, inspect a verification trace, expand the repository/composition boundary, and follow evidence links to source, tests, and workflow runs.
- **Data rule:** Any interactive artifact or verification trace must be backed by a real, read-only fixture or an actual repository endpoint. Static sample values must be labelled illustrative; the public site must never expose publisher credentials or imply anonymous write access.

## Technical truth and evidence

| Visitor-facing claim | Classification | Implementation / evidence |
|---|---|---|
| Portable artifact revision is canonical ontology + exact version + SHA-256 | Implemented | [Identity reconciliation](../IDENTITY_RECONCILIATION.md) |
| Repository-local numeric storage handles are private and are not portable identity | Implemented | [Identity reconciliation](../IDENTITY_RECONCILIATION.md) |
| REST mutation requires the Workshop publisher credential and fails closed when it is not configured | Implemented | REST host Program.cs; host authorization tests |
| Filesystem and Azure adapters implement the repository artifact contract | Implemented in source; live Azure proof remains separate | Core, Local, and Azure projects/tests |
| Additive FSM_COS source integration resolves digest-pinned portable closure and validates the materialized identity and dependency projection before publishing its in-memory catalog generation | Implemented in source; exact-head CI evidence must be linked per revision | [Portable catalog](../../src/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS/RestPortableMicroBundleCatalog.cs), [tests](../../tests/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests/RestPortableMicroBundleCatalogTests.cs) |
| A published Experience can be retrieved and activated end-to-end by a host | Planned / unproven | Tracked cross-repository work; do not portray as complete |

## Visual, audio, and ownership boundaries

- **StoryBuilder:** shared visitor narrative grammar, continuity, scene sequencing, and Workshop handoff.
- **MicroBundleRepository:** artifact identity, storage/delivery explanation, source-backed evidence, and repository-specific authored assets.
- **MicroBundleDomain:** capability contracts and portable identity semantics.
- **FSM_COS:** dependency closure, local slot mapping, composition, and arbitration.
- **FSM_Execution:** runtime execution boundaries.
- **CiAi:** build/test/policy evidence and the reusable Pages artifact/deployment contract.
- **Renderer / Visualize:** optional future visual backends; no integration should be implied until source and test evidence establish it.
- **Audio:** optional original or appropriately licensed material only. No autoplay; sound-off must preserve the full explanation. Audio authoring/playback integration is not claimed.

## Pages delivery boundary

There is currently no MicroBundleRepository Pages workflow or published Pages experience on development. This brief is a coordination artifact, not evidence of a site, artifact build, deployment, or public route.

The intended path is repository-owned static site content and build validation, with CiAi's approved reusable deployment workflow invoked only through an explicit human-authorized manual dispatch. Pull requests and ordinary pushes must never deploy. Do not add credentials, secrets, autonomous publication, or a deployment side effect as part of the Pages build.

## Acceptance before promotion

- [ ] StoryBuilder reviews and accepts the shared narrative/handoff shape.
- [ ] Repository owner reviews every technical claim and source reference.
- [ ] Opening has Skip, Replay, captions/transcript, reduced-motion behavior, and a sound-off equivalent.
- [ ] The visitor can inspect real source-backed evidence without exposing write credentials.
- [ ] Illustrative fixtures are visibly distinguished from live repository data.
- [ ] A responsive, keyboard-accessible instrument works at desktop and narrow widths.
- [ ] Pages build provenance identifies the exact source SHA and Actions run.
- [ ] Exact-revision build/test and Pages artifact validation pass.
- [ ] Deployment is separately authorized; public route and runtime behavior are independently observed.

**Promotion:** Candidate only. No Pages site, deployment, publication, or live browser-backed repository interaction is claimed.
