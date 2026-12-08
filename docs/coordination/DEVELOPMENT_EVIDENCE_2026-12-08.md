# MicroBundle Domain + Repository — Development Evidence (2026-12-08)

This checkpoint records the live Actions evidence inspected for the current `development` heads. It is an evidence register, not a release or deployment authorization.

## Responsibility boundary

| Layer | Owns | Must not own |
|---|---|---|
| MicroBundleDomain | Capability contract, portable ontology identity, exact-version dependency declarations, configuration contract, lifecycle participation | Repository storage, artifact retrieval, platform slot allocation, composition orchestration |
| MicroBundleRepository | Immutable artifact bytes, portable artifact revision lookup, repository-private storage mapping, integrity verification, transport and discovery | Capability semantics, dependency closure, arbitration, runtime execution |
| Platform cache / FSM_COS | Portable-to-local resolution, transitive dependency closure, local runtime slots, projection/parity validation, atomic composition | Reinterpreting repository handles as runtime IDs |
| FSM_Execution | Runtime execution boundary | Artifact catalog or authoring identity |

Portable revision identity is `(canonical ontology, exact version, SHA-256)`. Repository storage handles and platform/runtime numeric identities are separate namespaces. Legacy numeric Domain APIs remain compatibility surfaces; the portable path must map explicitly and validate the numeric projections before activation.

## Exact-head workflow evidence

### MicroBundleRepository

Development head inspected: `b757edc76d29a4a22eec7876bd84bdaeb47aacc0`.

| Workflow | Run | Result | What it proves |
|---|---:|---|---|
| Build and Test | [#793](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47755587875) | Passed | Standard tests and source-integrated build/test jobs passed |
| Package | [#781](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47755587617) | Passed | Package verification completed; this is not publication |
| CiAi Repository Observation | [#329](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47755587707) | Passed | Repository observation completed |
| MicroBundleRepository Pages | [#92](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47755588124) | Artifact + CiAi contract validation passed; deploy skipped | Static experience candidate validated; no deployment is claimed |
| Sith Policy | [#535](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47755587562) | Failed closed | Current branch inventory does not satisfy the canonical two-branch policy |

The Build/Test source-integration job checked out the development sources of FSM_REST, FSM_COS, FSM_API, FSM_UserIO, and MicroBundleDomain, then completed restore, build, and test successfully. The Pages workflow explicitly skipped both its branch-policy gate and deploy job for this run.

### MicroBundleDomain

Development head inspected: `15c86ce6956af52f9f6070a2096fb19cf46f020f`.

| Workflow | Run | Result | What it proves |
|---|---:|---|---|
| Pack and publish | [#175](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/47461063326) | Test/coverage/pack passed; NuGet publish skipped | Package artifact validation, not publication |
| CiAi Pages | [#2](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/47461063534) | Experience validation/package and CiAi deploy job passed | Deployment job reported success; independently verify the public route before calling the site live |
| CiAi Development Evidence | [#55](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/47461063301) | Passed | Development evidence observer completed |
| Sith Policy | [#100](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/47461063297) | Failed closed | Current branch inventory does not satisfy the canonical two-branch policy |

NuGet publication was skipped. No package release is claimed.

## Open reconciliation risks

- Domain portable dependency PR [#30](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/pull/30) remains draft. Its contract is documented on development, but its branch compares as 11 commits ahead and 27 behind development; reconcile selectively and validate the exact resulting head before promotion.
- Repository portable artifact identity PR [#31](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/31) remains draft. Its associated ontology-address branch compares as 35 ahead and 353 behind development; do not merge or rebase wholesale. Preserve unique code/tests through a fresh, selective reconciliation against current development.
- Repository artifact discovery PR [#21](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/pull/21) is also substantially divergent (104 ahead / 584 behind in the inspected comparison); treat as an inventory of candidate changes, not a merge candidate.
- End-to-end portable manifest → Repository exact artifact resolution → platform cache → FSM_COS materialization/composition → FSM_Execution remains a cross-repository acceptance path. Passing Repository source-integration tests are not equivalent to proving the complete published Experience lifecycle or live Azure behavior.
- The Repository Pages candidate must not be described as deployed. Its current run validates and uploads the static artifact, while deployment is skipped.

## Experience direction for StoryBuilder

Retain the Repository's domain-specific **Artifact Intake** instrument: arrival → portable identity → immutable-byte verification → explicit handoff to FSM_COS. It should feel like an instrumented artifact exchange, not a generic website or forced FPS level. Make the artifact dossier inspectable, and visibly distinguish live workflow evidence, implemented contracts, architecture, and illustrative samples.

Narrative anchor: **Identity is the promise. Bytes are the evidence. Composition is another system's responsibility.**

## Guardrails

- Work against `development`; do not modify `master`.
- Do not merge PRs, publish packages, create releases, deploy Pages, delete branches, or change credentials without the required explicit authorization.
- Owner-directed branch reconciliation/deletion remains a separate step. The observed extra branches are recorded as policy blockers, not deletion instructions.


## Domain validation follow-up

After the workflow snapshot above, MicroBundleDomain development received two focused commits:

- `f964a644536dc83cdecb0909519b192736a14d96` — portable exact-version validation now rejects `.`, `..`, and the path/URI-reserved characters rejected by the Repository artifact-address contract.
- `cda83fab4afbbdddad95193aebb79fe996f6d1c8` — regression cases added for those invalid versions.

The changed source and test files were read back from GitHub after the commits. A workflow-run lookup for the new test commit returned no runs, so **the new validation change is not yet CI-verified**. The prior Domain Pack/Test run #175 validates the earlier head only. Do not infer the new tests passed from that older run.


### Domain validator CI correction

The first exact-head run for the version-validation change, [Pack/Test #177](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/47981533769), failed: **67 passed, 1 failed**. The remaining failure was the pre-existing `1#fragment` test case, because the validator still allowed the fragment delimiter.

That gap was corrected in [commit 131b40f](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/commit/131b40f8a38a322015b12b1da21dc81dcd5a8d8d), which now rejects `#` as well. The exact-head workflow lookup for this corrective commit had not returned a run at the time of this update. The fix is therefore **not yet CI-verified**; do not mark the Domain validation slice green until a run for `131b40f` passes.


## Follow-on evidence after the initial Repository snapshot

Repository's evidence-register commit was followed by a documentation-only commit at `d160882f41fcea959fff117dde7dad9b0698f288`. Its checks completed as follows:

- Build/Test [#794](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47981471205): standard and source-integration jobs passed.
- Package [#782](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47981471217): package verification and clean-consumer validation passed; publication skipped.
- Pages [#93](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47981471728): static artifact and CiAi contract validation passed; deploy skipped.
- CiAi observation [#330](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47981471204): cancelled while waiting for Build/Package evidence; not a pass.
- Sith [#537](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/runs/47981471359): failed closed on the branch policy.

Subsequent Repository commits only extend this coordination/evidence document. The successful #794/#782/#93 results apply to the stated `d160882` candidate, not automatically to later documentation commits.


### Corrective Domain head verified

The corrective Domain commit `131b40f8a38a322015b12b1da21dc81dcd5a8d8d` now has a successful exact-head Pack/Test result:

- Pack and publish [#178](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/47981626914): restore, test with coverage, pack, and package-artifact upload all passed; NuGet publication was skipped.
- The earlier failing #177 remains a historical failed run for commit `cda83fa`; #178 validates the corrected `131b40f` head.
- CiAi Development Evidence [#58](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/47981628305) was still in progress at this snapshot.
- Sith Policy [#106](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/actions/runs/47981626965) failed closed on branch policy.

The portable-version validator/test slice is now green on the corrected Domain head. This does not imply NuGet publication, Pages deployment, or end-to-end Repository/FSM_COS composition.
