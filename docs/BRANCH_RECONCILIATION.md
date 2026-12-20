# Branch reconciliation — live owner review

## Live refresh — 2026-12-20 UTC

**Audited development head:** `50b5a7ec4ff4514c6be64989cb595fb5703c3047`  
**Live remote branch count:** 8. Required canonical pair: `development` + `master`.  
**Result:** six noncanonical branches remain. This refresh records inventory and preservation status only; no branch is approved for automated deletion.

| Branch | Current evidence and disposition |
|---|---|
| `development` | Canonical active integration branch; retain |
| `master` | Canonical released baseline; retain unchanged |
| `docs/visual-readme` | Preserve pending owner review of visual/documentation content; no wholesale merge |
| `feature/ontology-address-mapping` | Open draft PR #31; durable portable identity bindings already exist in development. Preserve for selective review; no wholesale merge |
| `fix/repository-boundary` | Preserve pending owner review of historical boundary and REST material |
| `release-prep/core-1.0.0` | Preserve unique theory/federation documentation for selective review; no release authorization |
| `release-prep/rest-1.0.0` | Preserve unique REST release documentation for modernization; no release authorization |
| `work/microbundle-artifact-discovery` | Open draft PR #21; bounded pagination is already implemented through the separate `IMicroBundleArtifactCatalog`. Preserve candidate metadata/docs for selective review; no wholesale merge |

### Current validation and preview evidence

- Development Pages preview is live at https://trentbest.github.io/TheSingularityWorkshop.MicroBundleRepository/.
- Exact source: `50b5a7ec4ff4514c6be64989cb595fb5703c3047`.
- Pages run [#182](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/50596872516): build, pinned CiAi repository-contract validation, and deployment all succeeded.
- Build and Test [#883](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/50596872336): standard tests and source-integration tests succeeded.
- Package verification [#871](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/50596872344) succeeded; canonical branch-pair gate and publish job were skipped. No NuGet package was published.
- CiAi Repository Observation [#419](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/50596872342) succeeded.
- Sith Policy remains fail-closed because eight branches exist rather than exactly `development` + `master`. The Pages preview is deliberately independent of that publication policy.

### Owner disposition

All six extra branches remain preserved. The owner should review each branch's exact remote head and unique content before deciding whether to adopt, archive, or delete it. No branch was deleted, merged, force-pushed, or rewritten. No PR was closed. The two draft PRs remain open for selective review.

The Pages workflow now deploys validated pushes to `development`; pull requests build/validate without deploying. This is a review preview only, not a release or package publication.

---

# Branch reconciliation — live owner review

## Live refresh — 2026-12-15 UTC

**Audited development head:** `abd5b791e39149bfd2ed6062bf89c55eb26d9389`  
**Live remote branch count:** 8. Required canonical pair: `development` + `master`.  
**Result:** six noncanonical branches remain. Every one is divergent and has branch-only history. **No branch is marked READY FOR OWNER DELETION in this refresh.** The comparisons below are against the current development head; ahead commits are not automatically safe or useful to merge.

| Branch | Ahead / behind `development` | Open PR | Current evidence and disposition |
|---|---:|---|---|
| `development` | — | — | Canonical active integration branch; retain |
| `master` | — | — | Canonical released baseline; retain unchanged |
| `docs/visual-readme` | 36 / 653 | — | 27 changed paths include historical README/workflow/package edits, three visual assets whose paths now exist in development, and obsolete Core assembly-payload/FSM_COS materializer changes. Retain only pending final asset/content comparison; do not merge wholesale. |
| `feature/ontology-address-mapping` | 35 / 422 | [PR #31](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/31), open/draft | Its ontology + version + digest concept is already implemented in development through durable identity bindings. The branch's replacement numeric-address model conflicts with the compatibility-preserving contract. Keep draft for selective review; do not merge/rebase wholesale. |
| `fix/repository-boundary` | 36 / 652 | — | 15 changed paths include historical boundary diagrams/docs and obsolete REST materializer/catalog code. Current architecture and publication boundaries have since evolved. Retain pending final visual/document comparison; no wholesale merge. |
| `release-prep/core-1.0.0` | 59 / 653 | — | Unique theory candidates: `CORE_CONTRACT.md`, `FEDERATED_HOSTING.md`, `PACKAGE_BUILD_GRAPH.md`, `REPOSITORY_THEORY.md`, and federation diagram. Also contains stale package/workflow and Core assembly-envelope/materializer changes. Preserve docs for selective modernization; no release authorization. |
| `release-prep/rest-1.0.0` | 28 / 653 | — | Unique `REST_RELEASE_1_0.md` checklist and release-frontier diagram; accompanying package/workflow and assembly-materializer changes are stale. Preserve the documentation for modernization; no release authorization. |
| `work/microbundle-artifact-discovery` | 104 / 653 | [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/21), open/draft | Bounded pagination is already implemented in development via separate `IMicroBundleArtifactCatalog`, preserving `IMicroBundleRepositoryObserver` and exact Get/Put separation. Candidate also contains semantic metadata, assembly envelope/materializer, README and workflow deltas. Keep draft for selective review; do not merge/rebase wholesale. |

### Current branch-policy evidence

- Sith Policy remains fail-closed because the remote inventory is not exactly `master` + `development`. Latest confirmed exact-head failure at the preceding candidate: [run #49441981271](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/49441981271); the newer run for the documentation/site candidate is pending at the time of this audit.
- No branch was deleted, merged, force-pushed, or rewritten. No PR was closed.
- Package publication remains skipped/disabled. Pages deployment remains separately gated and has not been authorized.
- The two open draft PRs were given current development reconciliation comments: [PR #21 comment](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/21#issuecomment-7720543007) and [PR #31 comment](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/31#issuecomment-7720543485).
- Branch-only content is preserved as candidate documentation/assets; the release-prep branches do not authorize a 1.0.0 release, and old assembly loading/materialization work is not accepted into the repository boundary.

### Owner disposition

**READY FOR OWNER DELETION: none from this refresh.** The six branches above remain preserved because each is divergent and contains unique or not-yet-finally-dispositioned content. The owner can decide whether to retain or manually delete after reviewing the exact remote heads and the listed salvage candidates. No automated cleanup is authorized.

---

# Branch reconciliation — current audit

## Live refresh — 2026-12-07 (supersedes earlier deletion dispositions)

**Comparison baseline (development at audit time):** `1e35b3bdbd3ad9019d4a07f6c3c55eb3feb39d8d`  
**Live branch count:** 8. Required canonical pair: `development` + `master`.  
**Safety result:** no noncanonical branch is approved for deletion by this refresh. All six noncanonical branches are divergent from current development and contain branch-only commits. Earlier dated “candidate for owner deletion” labels below are historical review hypotheses, not current deletion authorization; each branch needs a fresh file/blob-level audit and PR-reference check.

| Noncanonical branch | Ahead / behind development | Current disposition |
|---|---:|---|
| `docs/visual-readme` | 36 / 590 | Preserve pending selective visual/docs audit; no wholesale merge |
| `feature/ontology-address-mapping` | 35 / 359 | Preserve pending selective salvage; do not replace the accepted portable-identity + repository-local-address compatibility model |
| `fix/repository-boundary` | 36 / 590 | Preserve pending publication/Experience boundary and documentation audit |
| `release-prep/core-1.0.0` | 59 / 590 | Preserve unique theory/federation material for review; no release authorization |
| `release-prep/rest-1.0.0` | 28 / 590 | Preserve unique REST release documentation for review; no release authorization |
| `work/microbundle-artifact-discovery` | 104 / 590 | PR #21 remains open/draft and highly divergent; pagination is already implemented on development through the separate `IMicroBundleArtifactCatalog` contract, so do not merge wholesale |

Current development has the bounded identity-only artifact catalog, Local/Azure pagination, the REST client route, and tests. The original PR #21 branch changes the older `IMicroBundleRepository` surface and carries additional semantic metadata, assembly-payload/materializer, README, and workflow deltas. Those remaining changes require independent review; they are not a reason to merge the branch.

All six branch heads remain preserved. No deletion, merge, force-push, release, publication, deployment, or `master` modification was performed. The live Sith policy failure is expected while eight branches exist. Keep the permanent policy intact and let the owner decide branch cleanup after reviewing each branch's unique content.

---

## Current owner checkpoint — 2026-12-06

**Audited development head:** `9f84890311717634fb21b784c755e68e222b0c26`  
**Live remote inventory:** 8 branches. The permanent publication policy remains exactly `development` + `master`.  
**Operational interpretation:** Sith is a pre-publication constraint, not a development constraint. Do not block active development, integration, package verification, Pages artifact assembly, or CI on extra historical branches.

### Current inventory

| Branch | Ahead / behind development | Current disposition | Reason |
|---|---:|---|---|
| `development` | — | Retain | Active integration branch |
| `master` | — | Retain unchanged | Prior published/released baseline |
| `docs/visual-readme` | 36 / 570 | **Candidate for owner deletion** | Visual/docs implementation is superseded by current development; no unique asset/content remains authoritative |
| `feature/ontology-address-mapping` | 35 / 339 | **Candidate for owner deletion** | Open draft PR #31's ontology-string replacement conflicts with the accepted portable identity + repository-local binding model; no whole-branch merge |
| `work/microbundle-artifact-discovery` | 104 / 570 | **Candidate for owner deletion** | Open draft PR #21's pagination concepts are already represented by the current bounded artifact catalog; old interface/REST/runtime changes are superseded |
| `release-prep/rest-1.0.0` | 28 / 570 | **Candidate for owner deletion** | Closed PR #13; .NET 8 workflow and release assertions are obsolete for the current alpha package line |
| `release-prep/core-1.0.0` | 59 / 570 | Retain pending decision | Contains federation/hosting design material not yet distilled into an accepted proposal or explicitly deferred |
| `fix/repository-boundary` | 36 / 570 | Retain pending decision | Contains the unique published-Experience enumeration idea (`ListPublishedAsync` / `GET /api/experiences`); needs a paginated/provider-parity design decision before discard |

**Owner action:** four branches are candidates for manual deletion after the owner rechecks the exact remote heads. No branch was deleted, no PR was closed, and no branch was merged. The two retained branches are not deletion-approved.

### Publication-gate behavior

- The live `sith-policy.yml` workflow continues to report whether the exact branch pair exists. Its red result does not block development.
- The `development` copy of `sith-policy.yml` is read-only. The pre-existing `master` copy still has `contents: write` and a scheduled/default-branch badge commit path; it has not been modified. Reconcile that legacy behavior only with explicit owner authorization before updating `master`.
- `package.yml` runs verification independently. A separate `sith-publication-gate` job runs only for an explicit manual publish request; the publish job remains hard-disabled pending owner authorization and requires that gate if later enabled.
- `pages.yml` builds and validates the Pages artifact independently. Its deployment job requires the separate branch gate as well as the build and CiAi contract checks, and only runs for an explicit manual dispatch with `deploy: true`.
- No package publication, release, Pages deployment, `master` update, branch deletion, or PR closure is authorized by this checkpoint.

The older dated audits below are retained as historical evidence and are superseded by this current inventory/disposition.


**Audit date:** 2026-11-20 / refreshed after integration  
**Audited development head:** `14c1d6beafffaecaf98f1f76778500477d324623`  
**Live remote inventory:** 15 branches. Canonical policy remains exactly `master` + `development`. The #39/#40/#41 implementation stack was merged into `development`; no branch was deleted or force-pushed by this audit.

## Current inventory

The table records the remote heads checked for this audit. The #39/#40/#41 implementation stack is integrated into development; historical PR branches may contain stale documentation-only commits, which are individually dispositioned below.

| Branch | Audited code head | Relationship / PR | Disposition |
|---|---|---|---|
| `master` | `28b2908e` | Canonical released baseline | Retain unchanged |
| `development` | `14c1d6be` | Canonical active integration branch; portable identity and separate FSM_COS adapter integrated | Retain |
| `adp/revision-identity-reconcile` | `fdbe30f5` | PR #39 merged to development at `85a6be63`; 0 ahead of current development | **READY FOR OWNER DELETION** |
| `adp/rest-identity-workshop-auth` | `b81de079` | PR #40 merged to development at `cb211d35`; 0 ahead of current development | **READY FOR OWNER DELETION** |
| `feat/workshop-rest-publisher` | `518b2a26` | PR #41 merged at `a25c2721`; one extra branch-audit-doc commit is superseded by current development `docs/BRANCH_RECONCILIATION.md` | **READY FOR OWNER DELETION** |
| `feature/revision-identity-bindings` | `64829170` | PR #33 closed as superseded by merged PR #39; identity implementation and tests are replaced by the integrated stricter contract | **READY FOR OWNER DELETION** |
| `feature/ontology-address-mapping` | `4f6d2551` | PR #31 open; 35 ahead, 77 behind | Retain pending selective salvage; its public numeric-address replacement conflicts with the compatibility-preserving identity model |
| `work/microbundle-artifact-discovery` | `7ad6cd14` | PR #21 open; 104 ahead, 308 behind | Retain pending selective reconciliation; do not merge wholesale |
| `feature/microbundle-publisher` | `28480422` | PR #17 closed as superseded by merged PR #40/#41 and the separate FSM_COS integration package | **READY FOR OWNER DELETION** |
| `docs/visual-readme` | `f781ddb8` | No current PR; 36 ahead, 308 behind | Preserve until its unique visual/docs changes are audited |
| `feature/aspnetcore-10-dependencies` | `7ee60d47` | PR #37 closed unmerged; its only changed test-project file is byte-identical to development | **READY FOR OWNER DELETION** |
| `work/portable-artifact-identity-contract` | `18987e8d` | PR #38 closed unmerged; its three unique paths are superseded by the stronger implementation/docs/tests in PR #39 | **READY FOR OWNER DELETION** |
| `fix/repository-boundary` | `44dc8e34` | PR #11 closed unmerged to master; 36 ahead, 308 behind | Preserve pending selective content/reachability audit |
| `release-prep/core-1.0.0` | `7bc9067c` | PR #12 closed unmerged to master; 59 ahead, 308 behind | Preserve pending release-artifact/docs audit |
| `release-prep/rest-1.0.0` | `537f4e2b` | PR #13 closed unmerged to master; 28 ahead, 308 behind | Preserve pending release-artifact/docs audit |

The identity/publisher implementation is integrated into `development` in dependency order: PR #39 (durable identity) → PR #40 (REST/auth) → PR #41 (publisher CLI). The separate FSM_COS adapter now keeps composition out of the REST delivery package. The integrated implementation passes 154/154 standard and 156/156 source-integrated tests; Core/Azure/REST/FSM_COS packages pack successfully with publication skipped. The three stack branches and two superseded historical branches below are ready for owner deletion.

## Deletion readiness

**READY FOR OWNER DELETION: seven branches.**

- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:adp/revision-identity-reconcile` — PR #39 merged; all branch commits are reachable from `development`.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:adp/rest-identity-workshop-auth` — PR #40 merged; all branch commits are reachable from `development`.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:feat/workshop-rest-publisher` — PR #41 merged; its only extra commit is an outdated `docs/BRANCH_RECONCILIATION.md` snapshot, superseded by the current development audit.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:feature/revision-identity-bindings` — PR #33 closed as superseded by PR #39; the portable identity contract, filesystem/Azure bindings, failure handling, and tests are integrated in their later implementation.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:feature/microbundle-publisher` — PR #17 closed as superseded by PR #40/#41 and the separate FSM_COS integration package. The old Core `MicroBundleAssemblyPayload` envelope was intentionally not adopted; assembly materialization now belongs to the integration package, and the identity-aware CLI is integrated.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:feature/aspnetcore-10-dependencies` — PR #37 is closed unmerged; its only changed test-project file has the exact same blob SHA on current `development`.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:work/portable-artifact-identity-contract` — PR #38 is closed unmerged; its three changed paths (`MicroBundleArtifactIdentity.cs`, its tests, and `docs/ARCHITECTURE.md`) are superseded by PR #39's stricter hierarchical identity validation, expanded tests, and current identity documentation. The branch's alternative `{repository-local-key}` storage-path proposal is intentionally rejected; the accepted compatibility contract retains `MicroBundleArtifactAddress(ulong bundleId, version, contentHash)` as the repository-local address.

These seven candidates have been checked for commit reachability or replacement content. No deletion was performed; the owner should remove them in one audited batch after rechecking the exact remote heads. Deleting all seven would reduce the live inventory from 15 to 8, leaving six additional surplus refs to reconcile.

The following refs remain **not deletion-approved**:

- `feature/ontology-address-mapping` — PR #31 remains open; its numeric-address replacement conflicts with the accepted compatibility contract. Review compatible changes selectively.
- `work/microbundle-artifact-discovery` — PR #21 remains open; paginated discovery, semantic metadata, and docs/tests require selective reconciliation.
- `docs/visual-readme` — inspect the 36 unique commits for visuals/docs not present on development.
- `fix/repository-boundary` — 15 changed paths remain to be reconciled.
- `release-prep/core-1.0.0` and `release-prep/rest-1.0.0` — preserve their unique release documentation and implementation until reviewed.

The live Sith policy check fails until the owner reduces the branch inventory to exactly `master` and `development`. Do not weaken or bypass the policy to make the current candidate appear release-ready.

---

# Branch reconciliation — current audit

**Audit date:** 2026-12-02  
**Audited development head:** `0bd4a15e7bd0073ec2d677bd652994e1843b68c0`  
**Audited master head:** `75fa0d1c134901ba171a030bdcc138830e0eef7f`  
**Live remote inventory:** 15 branches. Canonical policy remains exactly `master` + `development`. Every noncanonical branch was compared against the current `development` head. No branch was deleted, force-pushed, merged, or modified by this audit.

## Current inventory

Ahead/behind counts below compare each branch as the head against current `development`. “Ahead” is branch-only history; it is not automatically useful or safe to merge.

| Branch | Ahead / behind | Current relationship / PR | Disposition |
|---|---:|---|---|
| `master` | — | Canonical released baseline; head `75fa0d1c` | Retain unchanged |
| `development` | — | Canonical active integration; head `0bd4a15e` | Retain |
| `adp/rest-identity-workshop-auth` | 0 / 81 | PR #40 merged; branch head is already reachable from development | **READY FOR OWNER DELETION** |
| `adp/revision-identity-reconcile` | 0 / 87 | PR #39 merged; branch head is already reachable from development | **READY FOR OWNER DELETION** |
| `feat/workshop-rest-publisher` | 1 / 56 | PR #41 merged; its only branch-only file is an older branch-audit document, superseded by this current audit | **READY FOR OWNER DELETION** |
| `feature/aspnetcore-10-dependencies` | 1 / 129 | PR #37 closed unmerged; its only changed test-project file has the same blob SHA as current development (`83009ff8a62e33e768363fd8c60c3a23f03bd80c`) | **READY FOR OWNER DELETION** |
| `feature/microbundle-publisher` | 47 / 431 | PR #17 superseded by merged REST/auth + publisher work (#40/#41) and the separate FSM_COS integration package; old assembly-payload approach was not adopted | **READY FOR OWNER DELETION** |
| `feature/revision-identity-bindings` | 68 / 200 | PR #33 superseded by merged PR #39; its older identity implementation is replaced by the current repository-owned durable binding contract and tests | **READY FOR OWNER DELETION** |
| `work/portable-artifact-identity-contract` | 8 / 123 | PR #38 closed unmerged; its identity class/tests/architecture proposal are superseded by the stricter integrated PR #39 contract | **READY FOR OWNER DELETION** |
| `docs/visual-readme` | 36 / 431 | No current PR; contains historical visuals plus superseded assembly-payload/materializer work | Retain pending final unique-content disposition |
| `feature/ontology-address-mapping` | 35 / 200 | PR #31 remains open; public numeric-address replacement conflicts with the compatibility-preserving identity model | Retain for selective salvage; do not merge wholesale |
| `work/microbundle-artifact-discovery` | 104 / 431 | PR #21 remains open; pagination/metadata/docs/tests need selective reconciliation | Retain for selective salvage; do not merge wholesale |
| `fix/repository-boundary` | 36 / 431 | PR #11 closed unmerged; unique boundary diagrams/docs and historical host changes remain to be dispositioned | Retain pending selective content review |
| `release-prep/core-1.0.0` | 59 / 431 | PR #12 closed unmerged; contains unique theory/federation/build-graph documents and historical payload implementation | Retain pending document salvage |
| `release-prep/rest-1.0.0` | 28 / 431 | PR #13 closed unmerged; contains a unique REST release checklist/visual and historical host/workflow changes | Retain pending checklist salvage |

## Deletion readiness

**READY FOR OWNER DELETION: seven branches.** These exact refs are candidates only; the owner must recheck their remote heads and remove them manually in one audited batch.

- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:adp/rest-identity-workshop-auth` — PR #40 is merged and the branch has zero commits ahead of development.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:adp/revision-identity-reconcile` — PR #39 is merged and the branch has zero commits ahead of development.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:feat/workshop-rest-publisher` — PR #41 is merged; the single ahead commit is only an outdated branch-reconciliation snapshot, superseded by current development.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:feature/aspnetcore-10-dependencies` — PR #37 is closed; its only changed file is byte-identical to current development.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:feature/microbundle-publisher` — PR #17 is superseded by the merged authenticated publisher CLI and the separate FSM_COS integration package; its old assembly-payload proposal was deliberately not carried forward.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:feature/revision-identity-bindings` — PR #33 is superseded by PR #39's integrated identity implementation, persistence adapters, concurrency protocol, and expanded tests.
- `TrentBest/TheSingularityWorkshop.MicroBundleRepository:work/portable-artifact-identity-contract` — PR #38's identity model/class/tests are superseded by the stricter implementation and documentation in PR #39.

Removing these seven would reduce the inventory from 15 to 8. **Six surplus refs would still require reconciliation.** No deletion was performed.

## Retain — not deletion-approved

- `docs/visual-readme` — the architecture/publication SVGs are already represented in current development, but retain until the branch's historical integration/materializer and any remaining visual/documentation delta have a final explicit disposition.
- `feature/ontology-address-mapping` — review compatible CLI/REST/resolver work selectively; its public numeric-address replacement conflicts with the accepted compatibility contract.
- `work/microbundle-artifact-discovery` — preserve the bounded pagination, Azure cursor, REST query-encoding, and documentation/test ideas; do not merge the 104-ahead / 431-behind branch wholesale.
- `fix/repository-boundary` — retain its unique boundary visuals/docs until selectively reconciled; its old host/REST code is not safe to transplant.
- `release-prep/core-1.0.0` — retain `CORE_CONTRACT.md`, `FEDERATED_HOSTING.md`, `PACKAGE_BUILD_GRAPH.md`, `REPOSITORY_THEORY.md`, and the federation visual for selective modernization.
- `release-prep/rest-1.0.0` — retain `REST_RELEASE_1_0.md` and its release-frontier visual for selective modernization; do not revive its historical dependency closure or workflow.

## Validation and policy

- The current documentation-only changes do not alter package code or publication configuration.
- The latest prior run on the same source tree passed the regular Build and Test job and package verification/packing. Its source-integration build failed in the checked-out FSM_REST development source at `RestFsmExecutor.cs` with CS0234 references to the removed `TheSingularityWorkshop.FSM_API.FSM_API` namespace; the source-integrated test step was skipped. This is an upstream FSM_REST/FSM_API compatibility failure, not a repository-source compile failure.
- The Sith Policy workflow correctly fails while the live inventory contains 15 branches instead of exactly `master` and `development`. Do not weaken or bypass this gate.
- The publish condition remains disabled. No NuGet publication, release, deployment, `master` change, merge, force-push, or branch deletion is authorized by this audit.

---

## Previous audit history

**Purpose:** preserve every unique implementation, test, document, visual, and release artifact; then reduce this repository to exactly `master` and `development`.

**Audit date:** 2026-11-12  
**Inventory:** 10 branches returned by the live remote branch search on 2026-11-12: `master`, `development`, four active PR branches, and four retained reconciliation branches. The seven previously identified cleanup candidates were each queried by name and none is currently returned by GitHub's branch search. Their absence was observed, not caused by this audit; no branch deletion was performed here. The former `feat/local-microbundle-roundtrip` ref is also absent, with its commits previously verified reachable from the active publisher branch. This is a content/PR audit, not authorization to delete branches.

## Active work and dependency boundaries

| Branch | PR | Disposition |
|---|---:|---|
| `feature/revision-identity-bindings` | [#33](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/33) | Active; retain. Revision-keyed durable identity bindings. Draft, unmerged. |
| `feature/ontology-address-mapping` | [#31](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/31) | Active; retain. Its public ontology-string address replacement conflicts with the numeric-address compatibility requirement. Salvage compatible CLI/REST/resolver work separately; do not merge wholesale. |
| `feature/microbundle-publisher` | [#17](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/17) | Active; retain. Publisher and local round-trip/materializer work. |
| `work/microbundle-artifact-discovery` | [#21](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/21) | Active; retain. Paginated discovery, semantic metadata, tests, and materializer integration require selective reconciliation. |

PR #33 currently preserves the existing numeric `MicroBundleArtifactAddress(ulong, version, SHA-256)` contract and adds a separate repository-owned mapping from portable `(ontology, version, SHA-256)` revisions to nonzero repository-local numeric IDs. Its current head is `64829170c946b5862458920ab38cb4e4c3370be4`. Build/Test run #479 passed (103 regular tests and 105 source-integration tests); package verification run #467 passed with publication skipped. The PR remains draft and unmerged. The filesystem parent-directory durability limitation and Azure mixed-version writer limitation remain documented; see [PR #33](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/33).

The repository identity work is consumed downstream by Experiences, but the repository remains the persistence/allocation owner. FSM_COS retains its existing numeric pinned-reference contract.

## Branch inventory

### Permanent branches — 2

- `master` — release-aligned baseline; retain.
- `development` — active integration source; retain.

### Active PR branches — 4

- `feature/revision-identity-bindings` — PR #33; retain.
- `feature/ontology-address-mapping` — PR #31; retain pending selective salvage/review.
- `feature/microbundle-publisher` — PR #17; retain.
- `work/microbundle-artifact-discovery` — PR #21; retain.

### Previously flagged cleanup candidates — 7 refs absent from current search

Each name below was queried against the live branch search on 2026-11-12 and returned no matching branch. Their PR/history dispositions remain useful audit evidence, but they are **not current deletion candidates** because the refs are already absent from the returned remote inventory. This audit did not delete them, and their disappearance must not be attributed to this work.

1. `architecture/decouple-rest-from-cos` — PR #14 merged.
2. `fix/repository-build-errors` — PR #19 merged.
3. `forge/experience-publication-catalog` — PR #5 merged.
4. `forge/experience-repository-azure` — PR #4 merged.
5. `implementation-azure-solidification` — PR #2 merged.
6. `implementation-core-azure-blob` — PR #1 merged.
7. `docs/readme-standard` — PR #18 closed as superseded.
The former `feat/local-microbundle-roundtrip` branch is also absent. Its complete history had been contained in `feature/microbundle-publisher` (PR #17), so its commits remain reachable there.

### Retain pending reconciliation — 4

- `docs/visual-readme` — retain only pending reconciliation of its older FSM_COS materializer/catalog integration and assembly-payload/test history against active draft PR #21. Its valid README concepts (warehouse-door mental model, artifact lifecycle, what/where/how boundaries, and explicit non-goals) are already represented in the current README, so no README transplant is needed. Do not copy its unsupported claims about an FSM_Serialization assembly envelope, optional semantic metadata stored by this repository, or `GET /api/experiences`; these are not current `development` capabilities. Its four architecture SVGs are already present. PR #21 has newer overlapping integration/materializer/test work, but its exact-head CI was not confirmed; recheck compatibility and fresh CI before retiring this branch.
- `fix/repository-boundary` — its README and architecture document sharpen the opaque-artifact/composition-host boundary. Its diff removes payload/materializer/catalog code from the REST package and differs from the integration-package direction in PR #14 and PR #21. Preserve until the intended boundary is resolved; do not merge it wholesale.
- `release-prep/core-1.0.0` — contains four substantial documents absent from `development`: `CORE_CONTRACT.md`, `REPOSITORY_THEORY.md`, `FEDERATED_HOSTING.md`, and `PACKAGE_BUILD_GRAPH.md`. Preserve and reconcile their useful contract, federation, and release-governance theory. Update old payload/identity assumptions against PR #33 before publishing these as current guidance.
- `release-prep/rest-1.0.0` — contains `REST_RELEASE_1_0.md` and release work absent from `development`. Its stated dependency closure includes FSM_COS, which conflicts with the later REST/composition transport-boundary separation. Preserve the useful transport/release checklist, but rewrite the dependency closure and recheck implementation/tests before retiring the branch.

## Reconciliation rules

1. The final branch set is exactly `master` and `development`.
2. Preserve unique source, tests, docs, SVGs, workflow safeguards, release notes, and cross-repository dependencies before retiring a branch.
3. Do not merge highly diverged branches wholesale when selective file/commit reconciliation is safer.
4. A PR passing tests or package verification is not permission to merge, publish, release, or deploy.
5. Keep package publication disabled unless explicitly authorized.
6. Branch deletion is a separate user-authorized operation. Present the confirmed candidates together for one batch; do not delete branches as part of this audit.


### `fix/repository-boundary` — selective salvage only

The branch is highly divergent from current integration: at the 2026-11-12 audit it is 36 commits ahead and 251 behind `development` (merge base `a7b3632b33215fbdceeca1b7e056142793e9a7cb`). Its remaining distinct contributions are primarily boundary documentation and a proposed published-Experience listing surface.

- **Documentation worth preserving:** the branch states explicitly that the repository returns verified opaque bytes and does not define or interpret the executable representation. The current README already expresses this boundary, but the branch's architecture explanation can inform future refinements.
- **Potential API contribution, not accepted:** the branch adds `IExperienceCatalog.ListPublishedAsync`, an Azure Blob enumeration implementation, and `GET /api/experiences`. This is a catalog/discovery capability, not part of immutable artifact retrieval. Before adopting it, define pagination, ordering guarantees, listing cost, and whether a mutable publication catalog is the right source for discovery.
- **Do not transplant its REST host or Azure catalog wholesale:** the branch's host uses permissive `AllowAnyOrigin` CORS and exposes write routes without the current development branch's fail-closed write-key middleware and request-body limits. Current development has since added local MicroBundle storage, explicit CORS allowlisting, write authorization, bounded request bodies, and stronger Experience artifact verification.
- **Do not revive removed REST materializer/catalog adapter types from this branch:** the current architecture keeps representation/materialization outside repository Core and keeps repository responsibilities narrow.

Disposition: retain pending a deliberate decision on whether published-Experience listing belongs in this repository and, if so, a paginated, secured design with tests against current development. No branch-wide merge or cherry-pick is recommended.

## Current result — 2026-11-12 live search

- **10 branches returned**
- **0 of the seven former cleanup candidates returned** (each queried by name)
- **4 retained for reconciliation**
- **4 active PR branches**
- **2 permanent branches**
- **0 branches deleted by this audit**

The current returned inventory is exactly the four active PR branches, four retained reconciliation branches, and `master` plus `development`. GitHub's branch search did not return the seven former cleanup refs; verify with a fresh branch listing before any future cleanup operation. No deletion is requested or performed by this audit.


### `release-prep/core-1.0.0` — preserve theory, do not revive the release snapshot

The branch is 59 commits ahead and 252 behind `development` (merge base `a7b3632b33215fbdceeca1b7e056142793e9a7cb`). It contains substantial unique documentation, but its implementation and release assumptions predate current integration and PR #33.

- **Documentation worth reconciling:** `docs/CORE_CONTRACT.md` and `docs/REPOSITORY_THEORY.md` explain the immutable artifact/delivery boundary, separation of artifact bytes from publication pointers, and the boundary between MicroBundleDomain, repository storage, and FSM_COS composition. These are useful source material, not ready-to-publish current contracts: their identity examples still use numeric BundleId as the portable semantic identity and need updating to the current dual-identity model (portable `(ontology, version, SHA-256)`; repository-local numeric address/binding retained for existing runtime-facing APIs).
- **Federation theory:** `docs/FEDERATED_HOSTING.md` adds useful third-party repository custody/admission concepts. Reconcile against current security/admission ownership before presenting it as implemented behavior; keep the distinction between documented architecture and shipped capability explicit.
- **Release graph:** `docs/PACKAGE_BUILD_GRAPH.md` contains a useful rule that stable release eligibility depends on the complete first-party dependency closure and that publication remains a separate human-authorized action. Its listed 1.0.0 package frontier and cross-repository versions are historical and do not describe current development, where repository Core and REST project files declare alpha versions and current upstream dependencies. Rewrite the graph from live project/package metadata before using it as a release gate.
- **Implementation not adopted:** the branch adds `MicroBundleAssemblyPayload` and serialization tests, but the payload implements `IBinarySerializable` from `FSM_Serialization`; current Core has no such project/package dependency. Its envelope also embeds the numeric BundleId, which needs an explicit compatibility decision against the portable revision identity and repository-owned mapping in PR #33. Do not copy this implementation into Core without deciding representation ownership, dependency direction, and identity semantics.
- **Identity/API changes:** the branch's altered artifact addresses and identity tests are older than the current revision-binding design in PR #33. Use PR #33 as the current implementation candidate; preserve the older branch as historical design evidence only.
- **REST materializer:** the branch adds an assembly materializer in the REST package. Current architecture keeps representation/materialization outside repository Core and avoids making repository storage responsible for composition. Verify the active PR #21 integration boundary before considering any adapter; do not transplant the old type simply because it exists in the release branch.

Disposition: retain until the unique theory/federation/release-governance material is selectively reconciled into current documentation and the payload question is resolved. The branch is not a valid 1.0.0 release snapshot and should not be merged or cherry-picked wholesale.

### `release-prep/rest-1.0.0` — salvage checklist, refresh dependency frontier

The branch is 28 commits ahead and 252 behind `development` (same merge base `a7b3632b33215fbdceeca1b7e056142793e9a7cb`). It contains a unique `docs/REST_RELEASE_1_0.md`, a release-frontier SVG, package/workflow changes, and an older REST host revision.

- **Documentation worth preserving:** the release contract correctly distinguishes REST transport, repository delivery, and FSM_COS composition, and it explicitly keeps package publication manual. The checklist is useful as a starting point for a future release-readiness document.
- **Refresh dependency claims:** the document names MicroBundleRepository.Core 1.0.0, FSM_REST 1.0.0, and FSM_COS 1.0.0 as the stable dependency closure. That is a historical release plan, not the current state: development's REST project references FSM_REST 0.1.0-alpha.4, FSM_COS 0.1.0-alpha.6, MicroBundleDomain 1.0.1, and the repository Core project. Recalculate the complete graph from current project metadata and the actual intended package boundaries before any release work.
- **Current host is materially safer:** the old branch's `Program.cs` predates current development's opt-in CORS allowlist, fail-closed write-key authorization, constant-time key comparison, and bounded request-body handling. Do not transplant the old host.
- **Identity and REST contract are stale:** the branch predates current revision identity work and the active PR #31/#33 design discussion. Any route or DTO release checklist must be reconciled with the selected public portable identity and the preserved numeric runtime/storage compatibility contract.
- **Workflow changes are not release authority:** the branch's package workflow changes do not authorize publication. Current policy remains that package verification and packaging may run, but NuGet publication requires explicit user authorization.

Disposition: retain until its checklist and visual are either updated into current docs/assets or deliberately rejected. No release snapshot, package version, dependency closure, or workflow from this branch is accepted as current.


## Release-prep audit result

- `release-prep/core-1.0.0`: 59 ahead / 252 behind; retain for selective documentation reconciliation and the unresolved assembly-payload boundary.
- `release-prep/rest-1.0.0`: 28 ahead / 252 behind; retain for selective release-checklist/visual reconciliation only.
- Neither branch is a current release candidate. Both contain historical package versions and host/identity assumptions; neither was merged or cherry-picked.

### `docs/visual-readme` — README concepts reconciled; implementation remains historical

The branch is 36 commits ahead and 254 behind `development` at the 2026-11-12 comparison (merge base `a7b3632b33215fbdceeca1b7e056142793e9a7cb`). Its large README rewrite contains useful reader-oriented explanations, but the valid architectural content is already represented in the current development README.

- **No wholesale README replacement is needed:** the current README already explains the repository as the durable artifact-delivery boundary, distinguishes MicroBundleDomain (what), repository (where), and FSM_COS (how), gives the five-part reader journey, shows the artifact lifecycle and deterministic address, and explicitly excludes dependency resolution, arbitration, composition, Experience hosting, and general-purpose database behavior.
- **Useful phrasing, already represented:** the branch's “warehouse door” mental model and the rule that verified bytes are handed to composition are consistent with the current README. The current guide also already distinguishes the operational artifact inventory from semantic discovery.
- **Do not copy stale implementation claims from this README:** it describes an assembly envelope supplied through FSM_Serialization, optional semantic-address metadata stored by this repository, and REST `GET /api/experiences` discovery. Those claims are not established by current `development`: Core's current `MicroBundleArtifact` contains its address and verified bytes without that metadata/envelope, and the REST host currently exposes an unpaged MicroBundle artifact inventory plus Experience publication-pointer routes—not the described published-Experience catalog endpoint. Treat these as historical proposals, not current capabilities.
- **Visual assets are already present:** the four architecture/publication SVGs introduced by this branch are already in current development; no asset copy is needed.
- **Implementation/test delta remains separate:** the branch includes an older FSM_COS materializer/catalog integration and assembly-payload work. The same general integration/materializer/test area is represented in active draft PR #21 with newer revisions. PR #21's refreshed 2026-11-12 comparison is 104 commits ahead / 256 behind, and its exact-head CI remains unconfirmed; do not assume that its code or tests are validated or accepted. Recheck the PR head, interface compatibility, and fresh CI before retiring either historical branch.

Disposition: the README's valid concepts require no further transplant; its unsupported implementation statements are explicitly excluded. Retain `docs/visual-readme` only until the overlapping integration/materializer/test history has been reconciled against PR #21 and current development. No branch-wide merge or cherry-pick is recommended.

### PR #21 refresh — pagination salvage assessment (2026-11-12)

The live PR remains open/draft at head `7ad6cd14ff726ffe2a0433ee3719702b2493f87d`. Its current comparison against `development` is **104 commits ahead / 256 behind**, merge base `a7b3632b33215fbdceeca1b7e056142793e9a7cb`. The head SHA is unchanged from the prior review; no PR-triggered workflow runs were returned for that exact SHA. This is not current-head CI evidence.

- **The listing requirement remains valid, but the candidate API needs adaptation.** Current development has an Azure concrete `ListAsync(CancellationToken)` that returns `MicroBundleArtifactObservation` values for repository observation. PR #21 introduces a separate Core `IMicroBundleRepository.ListAsync(MicroBundleArtifactListRequest)` returning identity-only pages. These are distinct overloads and concepts; preserve the observation API and make inventory a clearly separate, bounded contract.
- **Azure pagination logic is a useful salvage candidate.** The PR validates page size (1–500), requires a bundle ID when filtering by exact version, treats continuation tokens as opaque, uses Blob SDK `AsPages`, and performs an exact version comparison after prefix filtering (avoiding the `1.0` / `1.0.1` prefix collision). It lists names without downloading payloads. Before adoption, test continuation behavior when malformed/unrecognized blobs are skipped, cancellation, empty pages with a continuation token, and stable ordering assumptions; Azure service ordering is not the same as an explicit application sort.
- **Do not transplant the PR's artifact DTO/model wholesale.** Its `MicroBundleArtifact` and REST DTO carry optional Ontology `SemanticAddress`, while current development's artifact and DTO do not. The current branch's architecture must decide whether this metadata belongs in repository artifact persistence before it becomes part of the REST contract. The pagination response itself should remain identity-only and should not accidentally expand into semantic discovery.
- **REST client query encoding is a useful isolated test target.** The candidate escapes version and opaque continuation-token values and has a focused reserved-character test. Rebuild this test against current DTOs and the current REST transport conventions rather than importing the candidate client wholesale.
- **The candidate REST host is not safe to transplant.** Its `AllowAnyOrigin` CORS policy and missing current fail-closed write-key authorization and bounded request-body middleware regress current development. Current development has opt-in CORS allowlisting and explicit write request size controls; keep those protections intact while adding only a read-only listing route.
- **Workflow and package changes remain separate.** The candidate's workflow changes and source-integration job have not been validated on its current head. Its publish guard remains disabled; no publication is authorized. Do not copy workflow/package-version changes as part of pagination salvage.
- **No code transplant was made in this pass.** The candidate is too far behind for a safe cherry-pick, and its coupled model/DTO/host changes require a current-development implementation and tests. Preserve the bounded listing contract and focused Azure/REST test ideas as the implementation specification.

Disposition: retain PR #21 as a historical implementation candidate, not a merge candidate. Implement pagination directly against current development in a separate focused change after confirming the intended semantic-metadata boundary; preserve observer APIs, REST host security, and current artifact identity. No merge, publication, deployment, branch deletion, or `master` change was performed.


### Pagination implementation boundary — current development source inspection (2026-11-13)

A direct source inspection of current `development` confirms the following implementation facts and tightens the PR #21 salvage plan:

- **Existing observer contract:** `IMicroBundleRepositoryObserver.ListAsync(CancellationToken)` returns the complete `IReadOnlyList<MicroBundleArtifactObservation>`. Each observation includes the immutable address, content length, and last-modified timestamp. Both Azure and filesystem adapters implement it; the REST host exposes that unpaged result at `GET /api/microbundles`, and `RestMicroBundleRepositoryObserver` consumes it. Do not change this contract or silently cap its result.
- **Separate catalog contract required:** add a distinct Core request/page contract and capability interface for bounded artifact-identity listing. Keep the page DTO limited to address identity; do not include content length, timestamps, semantic addresses, or artifact bytes. This is a storage inventory surface, not a semantic resolver or Experience publication catalog.
- **Azure cursor semantics:** use Blob SDK continuation tokens as opaque values. Apply exact BundleId/version filters without assuming prefix matching is exact. A service page can yield fewer matching records than its requested size, including zero records with a non-empty continuation token; clients must continue until the token is absent. Skip malformed storage names without terminating the page walk. Cancellation must flow through the SDK enumeration.
- **Ordering:** Azure Blob enumeration order is a storage-service property, not a repository-wide sorted-order guarantee. Do not claim global ordering unless the implementation explicitly provides it. The local adapter currently sorts observations by BundleId, Version, and ContentHash; any local identity-page implementation should document its ordering and continuation behavior separately rather than pretending an offset cursor has Azure's snapshot semantics.
- **Host compatibility:** current `GET /api/microbundles` is operational observation and can remain unchanged for existing callers. Add a separately named/versioned read-only route for identity pages, with bounded page size and query validation. Existing opt-in CORS and write-key/body-size middleware must remain byte-for-byte behaviorally intact; GET pagination must not be treated as a write.
- **Verification still required:** Core request validation (page-size bounds, version requires BundleId, invalid version rejection), Azure multi-page traversal (including skipped malformed names and empty filtered pages), cancellation, exact filtering, local behavior, REST URI escaping of reserved continuation-token characters, and host endpoint response/query validation. No tests have been run or claimed by this source review.

Disposition: implement the new capability in Core and both storage adapters without changing `IMicroBundleRepositoryObserver`; then add the separate REST client/route and tests. Keep the old unpaged observer endpoint for compatibility until callers can be deliberately migrated. This inspection changes no runtime code and does not authorize a merge, publication, deployment, branch deletion, or `master` modification.


### PR #21 selective pagination reconciliation — 2026-12-02 follow-up

**Current development head:** `5d4abb31c903c86c66bb45a94186c97fbc309e55`  
**Current PR #21 comparison:** 104 commits ahead / 437 behind; merge base remains `a7b3632b33215fbdceeca1b7e056142793e9a7cb`.  
**Disposition:** retain the historical draft branch; do not merge or rebase it wholesale.

A fresh source inspection found that most of PR #21's bounded discovery work had already been integrated into development after the earlier 2026-11-13 source review:

- Core request/page records and the separate `IMicroBundleArtifactCatalog` capability are present.
- Local filesystem and Azure adapters implement bounded identity-only pages.
- Azure uses provider continuation tokens, skips malformed blob identities, applies exact version filtering, and preserves continuation when a filtered provider page is empty.
- The host exposes `GET /api/microbundles/identities`; the existing `GET /api/microbundles` remains the operational-observation endpoint and was not repurposed.

The missing REST-client capability was implemented directly on development:

- `RestMicroBundleRepository` now implements `IMicroBundleArtifactCatalog`.
- `ListPageAsync` calls the existing `/api/microbundles/identities` endpoint and converts identity DTOs into `MicroBundleArtifactAddress` values.
- Page size, optional BundleId/version filters, and opaque continuation tokens are forwarded. Query values are escaped.
- Tests cover filtered identity results, reserved continuation-token characters, and an empty result page that still carries a continuation token.

Implementation commits:
- `4a2d3982258a30734aa32d2886cd4513a6dac2bd` — REST client catalog pagination.
- `24b61936a0823f804cd4ce62b94596bacb563831` — REST pagination tests.
- `5d4abb31c903c86c66bb45a94186c97fbc309e55` — URI assertion correction after CI showed that `Uri.ToString()` renders an escaped space as a literal space; the test now inspects `AbsoluteUri`.

The first verification run exposed one test assertion failure (the URI display representation), not a production compile error. The assertion was corrected to inspect `Uri.AbsoluteUri`. The corrected implementation passed Build and Test (including source integration) on `5d4abb31c903c86c66bb45a94186c97fbc309e55` in [run #47012571919](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47012571919), and package verification/packing passed with publication skipped in [run #47012571941](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47012571941). The subsequent documentation commit `e10f6be33c28f7cc4f95ca4feb49a2cf4b2a401d` also passed Build and Test, including source integration, in [run #47012794430](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47012794430), and package verification/packing in [run #47012794552](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47012794552); publication was skipped. Sith Policy correctly remains non-compliant because the live inventory is not exactly `master` + `development`. The earlier FSM_REST/FSM_API namespace error did not recur in these source-integration runs; retain the historical failure as prior evidence, not as the current observed blocker.

The remaining PR #21 delta is not accepted wholesale: semantic-address metadata, assembly-payload/materializer work, README rewrites, package/project changes, and workflow changes remain separate review items. In particular, optional semantic metadata must not silently become part of artifact identity, and the candidate host/workflow changes must not replace current fail-closed write authorization, body-size limits, or CORS allowlisting.

No PR merge/close, release, NuGet publication, deployment, `master` change, force-push, or branch deletion was performed.


### Live branch inventory refresh — 2026-12-03

**Audited development head:** `18fd2b16676fcc1cf5126893eec02e42834bc4ee`  
**Live inventory:** 8 branches, independently confirmed from the complete GitHub branch listing. Canonical policy remains exactly `master` + `development`. No branch was deleted, merged, force-pushed, or modified by this audit.

| Live branch | Head | Ahead / behind current development | Disposition |
|---|---|---:|---|
| `master` | `d3e55cb1` | — | Canonical released baseline; retain unchanged |
| `development` | `18fd2b16` | — | Canonical active integration; retain |
| `docs/visual-readme` | `f781ddb8` | 36 / 439 | Retain pending unique visual/docs disposition |
| `feature/ontology-address-mapping` | `4f6d2551` | 35 / 209 | Retain; inspect compatible identity/catalog changes selectively |
| `fix/repository-boundary` | `44dc8e34` | 36 / 440 | Retain pending unique boundary-document disposition |
| `release-prep/core-1.0.0` | `7bc9067c` | 59 / 440 | Retain pending theory/federation documentation review; no release approval |
| `release-prep/rest-1.0.0` | `537f4e2b` | 28 / 440 | Retain pending REST release checklist/document review; no release approval |
| `work/microbundle-artifact-discovery` | `7ad6cd14` | 104 / 440 | PR #21 remains open/draft and substantially diverged; retain for selective disposition, not wholesale merge |

Ahead commits are branch-only history, not approval to merge. The prior seven deletion candidates remain absent from the live listing; this audit did not delete them and does not attribute their disappearance to any actor.

#### PR #21 remaining unique implementation review

The bounded artifact-identity listing capability is now integrated on `development`, including the REST client pagination gap. The remaining candidate changes were reviewed against the current ownership boundary:

- **Assembly envelope in Core — do not transplant.** The candidate `MicroBundleAssemblyPayload` makes Core depend on `FSM_Serialization`, although current Core is intentionally dependency-light and stores opaque bytes. The envelope is a representation-specific concern, not part of repository artifact identity or generic storage.
- **Assembly materializer — do not transplant into Repository.** The candidate adapter uses `Assembly.Load`, reflection, and `Activator.CreateInstance` to load and instantiate artifact-provided code. That crosses from verified byte delivery into code loading/activation. Repository must stop at verified bytes; composition/materialization and execution policy require their own explicitly governed boundary. A namespace move alone does not establish a safe execution boundary.
- **Semantic-address blob metadata — defer pending contract.** The candidate's optional OntologyAddress metadata is separate from the content hash/path, which is directionally correct, but the current development artifact model does not carry that property and the portable identity contract is canonical ontology string + exact version + digest. Do not introduce an Azure-only semantic-address round trip until Domain/FSM_COS consumers agree on its canonical shape, validation, and ownership. It must never become an alternative artifact identity or a resolution shortcut.
- **README, package/project, and workflow changes — review independently.** Do not copy wholesale from the 104-ahead branch. Current security middleware, source-integration checks, package verification, and disabled publish gate remain authoritative.

#### Current verification

At `18fd2b16676fcc1cf5126893eec02e42834bc4ee`:

- Build and Test: passed.
- Source integration: passed.
- Package verification/packing: passed.
- Package publish: skipped.
- Sith permanent branch policy: failed because six surplus refs remain.
- CiAi Repository Observation for the superseded run was cancelled; this is not a repository-code failure.

Evidence: Build/Test run [#47013102116](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47013102116), Package run [#47013102000](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47013102000), Sith run [#47013102054](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47013102054).

The six surplus refs remain owner-controlled cleanup/reconciliation work. Do not weaken Sith policy, merge a divergent branch, publish packages, deploy, change `master`, or delete branches as part of this audit.


---

## Branch reconciliation refresh — 2026-12-03

**Audited development head:** `f20e32569662cea1a3d8b7c5b44a8d6c45ef46c8`  
**Live remote inventory:** 8 branches. The permanent policy remains exactly `master` + `development`. No branch was deleted, force-pushed, merged, or modified by this refresh.

### Live inventory and current comparison

| Branch | Ahead / behind development | Current relationship | Disposition |
|---|---:|---|---|
| `master` | — | Permanent released baseline | Retain unchanged |
| `development` | — | Current integration head `f20e3256` | Retain |
| `docs/visual-readme` | 36 / 441 | Historical visual/docs branch; also carries superseded assembly-envelope/materializer changes | Retain pending selective visual/docs audit; do not merge wholesale |
| `feature/ontology-address-mapping` | 35 / 210 | PR #31 open, draft; head `4f6d2551` | Retain pending selective review; current replacement address model is incompatible |
| `fix/repository-boundary` | 36 / 441 | Historical boundary/docs branch | Retain pending selective docs/visual audit; do not merge wholesale |
| `release-prep/core-1.0.0` | 59 / 441 | Historical release-prep branch | Retain unique theory/federation/build-graph docs for modernization; reject old Core assembly envelope/materializer and stale workflow |
| `release-prep/rest-1.0.0` | 28 / 441 | Historical REST release-prep branch | Retain unique REST release checklist/visual for modernization; reject stale workflow and removed catalog/materializer changes |
| `work/microbundle-artifact-discovery` | 104 / 441 | PR #21 open, draft; head `7ad6cd14` | Retain pending selective pagination/docs/test reconciliation; do not merge wholesale |

The inventory is now 8 branches, not the previously recorded 15. The six surplus refs above remain; no deletion was performed or authorized by this audit. The Sith branch-policy workflow must continue to fail closed until the owner reduces the inventory to exactly `master` and `development`.

### PR #31 — ontology-address mapping compatibility review

Reviewed PR #31 head `4f6d25513196aac463fd73ae833b82795df111f6` against current `development` and the integrated PR #39 identity implementation.

The portable identity concept `(ontology, exact version, SHA-256)` is already represented by `MicroBundleArtifactIdentity`, with `MicroBundleIdentityBinding` mapping it to the existing numeric `MicroBundleArtifactAddress`. PR #39 deliberately retained the numeric repository-local address for compatibility and kept the portable identity as a separate contract.

PR #31 currently replaces `MicroBundleArtifactAddress(ulong, version, hash)` with an ontology-string address, bypasses `IMicroBundleIdentityRepository`, and rejects hierarchical ontology identifiers containing `/` even though the current canonical identity model supports identifiers such as `workshop/example`. It also changes REST/CLI surfaces and storage mapping semantics. The local index gate is only a process-local `SemaphoreSlim`, unlike the integrated cross-process identity writer coordination. These are substantive compatibility issues, not cosmetic differences.

A COMMENT review was posted to PR #31 (review ID `6162735865`) recommending that it remain draft and that only isolated changes be considered after reconciliation with the existing identity binding contract, authenticated publisher contract, and separate FSM_COS integration package. Do not merge or rebase this branch wholesale.

### Current work and open follow-ups

- PR #21 remains open/draft. Its artifact pagination and selected REST discovery work remain candidates for selective salvage. Its old Core assembly payload and in-process assembly materializer are not accepted repository responsibilities.
- PR #39 is merged. Durable revision identity and repository-local bindings are integrated; issue #32's repository implementation objective is present, while downstream consumer proof remains a separate concern.
- Issue #34 remains open for the filesystem parent-directory durability boundary. Current docs must continue to distinguish flushed file contents/process-crash behavior from full sudden-power-loss directory-entry durability.
- Issue #43 requests filesystem implementations of the existing Experience artifact repository and publication catalog contracts. This is a bounded provider task and should reuse the existing contracts; it must not introduce parallel schemas or imply cross-process compare-and-swap semantics absent from `IExperienceCatalog`.
- The release-prep branches contain potentially valuable theory/checklist material, but no source workflow or historical assembly materializer is approved for transplant.

### Policy and release safety

- Keep package publication disabled.
- No merge, release, deployment, force-push, branch deletion, or `master` change was performed or authorized.
- Recheck exact remote heads immediately before any owner-performed branch cleanup.
