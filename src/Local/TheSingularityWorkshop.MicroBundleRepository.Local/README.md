# Local MicroBundle Repository

A filesystem-backed development adapter for the same repository contracts used by durable storage.

It lets a developer exercise artifact storage and retrieval immediately, without Azure credentials or cloud provisioning. The artifact is still addressed by bundle ID, explicit version, and SHA-256; the local adapter does not invent a second MicroBundle format or perform dependency resolution/composition.

## Storage layout

```text
{root}/
└── {bundleId}/
    └── {version}/
        └── {sha256}.bundle
```

Choose the root directory explicitly. For example, this uses the current user's local application-data directory rather than a machine-specific absolute path:

```csharp
using System.Security.Cryptography;
using System.Security.Cryptography;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.Local;

var root = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "TheSingularityWorkshop",
    "MicroBundles");

var bundleBytes = await File.ReadAllBytesAsync("my-bundle.bin");
var hash = Convert.ToHexString(SHA256.HashData(bundleBytes)).ToLowerInvariant();

var address = new MicroBundleArtifactAddress(
    bundleId: 42,
    version: "1.0.0",
    contentHash: hash);

var artifact = new MicroBundleArtifact(address, bundleBytes);
IMicroBundleRepository repository = new FileSystemMicroBundleRepository(root);

await repository.PutAsync(artifact);

var retrieved = await repository.GetAsync(address)
    ?? throw new InvalidOperationException("The artifact was not found.");

Console.WriteLine($"Verified artifact: {retrieved.Address}");
```

The bytes are opaque to the repository. `MicroBundleArtifact` verifies that the bytes match the supplied SHA-256 address when the artifact is constructed and again when stored bytes are read back.

## Persistent read-through cache

When a remote repository is available, `CachingMicroBundleRepository` can put a local filesystem cache in front of it:

```csharp
IMicroBundleRepository repository =
    new CachingMicroBundleRepository(cacheRoot, remoteRepository);
```

Reads use a verified local cache hit when available and otherwise fetch from the origin, then persist the verified result. Writes go to the origin first and warm the cache only after the origin write succeeds. Both adapters use the same complete immutable artifact address.

## Boundaries

- No Azure account, credentials, or network connection is needed for filesystem-only development.
- The root directory is supplied by the host; this library does not choose a user's storage location.
- The local adapter implements storage and observation, not semantic dependency resolution, Experience publication, REST hosting, or FSM_COS composition.
- Azure remains an optional provider. The same `IMicroBundleRepository` contract can be used by code that selects the Azure adapter in a configured deployment.

For the repository contract and related adapters, see the [Core README](../../Core/TheSingularityWorkshop.MicroBundleRepository.Core/README.md) and the [repository architecture](../../../docs/ARCHITECTURE.md).


## Filesystem Experience artifact and publication providers

The Local assembly also implements the existing Core Experience delivery contracts:

- `FileSystemExperienceRepository` implements `IExperienceRepository`. Immutable artifact bytes are stored separately under `artifacts/{experienceId}/{version}/{sha256}.experience`.
- `FileSystemExperienceCatalog` implements `IExperienceCatalog`. The mutable current-publication pointer is stored under `publications/{experienceId}.publication.json`.
- Both providers use the existing `ExperienceArtifactAddress`, `ExperienceArtifact`, and `ExperiencePublication` types. No second Experience schema is introduced.

Example:

```csharp
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.Local;

var root = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "TheSingularityWorkshop",
    "Experiences");

var bytes = await File.ReadAllBytesAsync("experience.json");
var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
var artifact = new ExperienceArtifact(
    new ExperienceArtifactAddress(3010, "1.2.0", hash),
    bytes);

IExperienceRepository artifacts = new FileSystemExperienceRepository(root);
IExperienceCatalog publications = new FileSystemExperienceCatalog(root);

await artifacts.PutAsync(artifact);
await publications.PublishAsync(new ExperiencePublication(artifact.Address));

var current = await publications.GetPublishedAsync(artifact.Address.ExperienceId);
```

Artifact writes use a same-directory temporary file, flush file contents, and move into the immutable content-addressed path without overwrite. Concurrent writers for one address converge on the first complete file; existing bytes are read back and verified rather than replaced. Reads verify the SHA-256 through the Core `ExperienceArtifact` constructor.

Publication updates are serialized between cooperating local processes by an exclusive lock file and committed by same-directory replacement. The catalog therefore provides durable last-writer-wins publication state and complete-document replacement on filesystems with atomic same-volume rename semantics. It does **not** provide compare-and-swap or conflict detection: `IExperienceCatalog` has no expected-current-value parameter. Unpublishing removes only the publication pointer and never deletes immutable artifact bytes.

Path fragments are validated as single safe segments and normalized paths are checked to remain beneath the configured root. The configured root and its parent directories must be trusted against hostile concurrent filesystem mutation; these providers are local filesystem adapters, not a hardened sandbox against an actor able to replace directories with symlinks.
