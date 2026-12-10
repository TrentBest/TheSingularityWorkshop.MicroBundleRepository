# Local Experience artifact providers

The Local adapter implements the existing Core contracts `IExperienceRepository` and `IExperienceCatalog`. It does not introduce another Experience schema, parse Experience payloads, or take ownership of manifest interpretation or activation.

## Filesystem layout

With `Repository:Mode=Local`, both providers use the configured `Repository:LocalRoot`:

```text
{LocalRoot}/
├── artifacts/
│   └── {experienceId}/
│       └── {exactVersion}/
│           └── {sha256}.experience
├── publications/
│   └── {experienceId}.publication.json
└── experience-publications.lock
```

MicroBundle artifact files remain in their separate numeric-address layout and use the `.bundle` extension. Experience payloads use the `.experience` extension and their own publication-pointer directory.

## Immutable artifact semantics

`FileSystemExperienceRepository` validates the complete address before constructing a path. Experience IDs must be non-zero; versions must be one canonical storage-safe segment; and the digest must be a lowercase 64-character SHA-256 value.

Writes stage a unique temporary file in the destination directory, flush the file, then move it into place with overwrite disabled. Concurrent writers for the same address converge on one created file. If the address already exists, the provider reads it back, validates its digest through `ExperienceArtifact`, and compares the exact bytes. A corrupt or conflicting existing object is not treated as a successful retry and is never overwritten.

Reads return null for a missing artifact and reconstruct an `ExperienceArtifact` from the stored bytes. The Core artifact constructor verifies the SHA-256 against the requested address. The Local provider itself does not impose an artifact-size limit; REST request limits are enforced separately by the host.

## Publication pointer semantics

`FileSystemExperienceCatalog` stores each mutable pointer as JSON beneath `publications/`, independently of immutable artifact bytes. Publishing writes a temporary document, flushes it, then replaces the pointer in the same directory. Unpublishing removes only the pointer; it does not delete the referenced artifact.

Catalog writers coordinate through an exclusive lock file, including across cooperating processes on a local filesystem. Lock acquisition is bounded (10 seconds by default, configurable by the Local provider constructor) and fails with an IOException rather than waiting forever on a persistent lock/I/O failure. Updates are serialized and the last successful replacement wins. The Core interface has no expected-current-value or compare-and-swap argument, so the provider does not claim optimistic concurrency control or conflict detection. Readers do not take the writer lock; they open the pointer directly (without a separate existence check), so a concurrent unpublish is observed as an absent pointer rather than a check/open race. On filesystems with atomic same-directory rename semantics they observe a complete old or new pointer, not a partially written JSON document. Malformed persisted JSON or an invalid pointer address fails as invalid data.

The lock and rename behavior is intended for local filesystems. Do not assume equivalent locking/atomicity on arbitrary network filesystems. File contents are flushed before rename, but the provider does not fsync the parent directory and does not claim immunity to every sudden-power-loss or filesystem-metadata failure. The configured root must be controlled by the hosting application; lexical path validation is not a defense against an attacker who can replace directories with symlinks.

## Verification

`FileSystemExperienceProviderTests` covers:

- artifact create/read/reopen and missing-address behavior;
- digest corruption detection and refusal to overwrite corrupt immutable content;
- cross-platform path-segment validation and traversal rejection;
- cancellation and concurrent create-only artifact writers;
- publication-pointer persistence and replacement across provider instances;
- unpublish preserving immutable artifact bytes;
- cancellation, concurrent publication writes producing a complete pointer document, and concurrent readers tolerating pointer removal.

The Local provider implements storage and publication contracts only. It does not prove portable Experience-manifest interpretation, MicroBundle dependency resolution, FSM_COS composition, or host activation. Those remain separate integration responsibilities.
