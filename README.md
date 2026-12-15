![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# The Singularity Workshop — MicroBundle Repository


[![Build and Test](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/workflows/build.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/workflows/build.yml)
[![Package Verification](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/workflows/package.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/workflows/package.yml)
[![CiAi Observation](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/workflows/ciai-observe.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/workflows/ciai-observe.yml)
[![Pages Build](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/workflows/pages.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/workflows/pages.yml)
[![Publication branch gate](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/workflows/sith-policy.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/actions/workflows/sith-policy.yml)
> **The durable artifact-delivery boundary for versioned MicroBundles.**

The repository locates and delivers verified MicroBundle artifacts; it is not the composition engine, arbitration engine, Experience host, or GUI.

> **Pages experience candidate:** [Open the cinematic site source](site/index.html) · [Inspect the manually gated Pages workflow](.github/workflows/pages.yml). The site is not yet published; ordinary pushes and pull requests only build and validate.

```mermaid
flowchart TD
  H[Host / cache] --> R[MicroBundleRepository]
  R --> S[Durable storage]
  S --> V[Verified immutable artifact bytes]
  V --> C[FSM_COS: dependency closure + composition]
  C --> A[RuntimeAssembly]
  A --> E[FSM_Execution: execution boundaries]
```


**Branch-policy semantics:** Sith evaluates the permanent `development` + `master` inventory as a pre-publication constraint. A failing branch count is reported, but does not block development builds, tests, package verification, source integration, or Pages artifact assembly. Package publication and Pages deployment have separate explicit manual gates that require the exact branch pair. No publication or deployment is automatic.

## 🟦 01 What

It owns artifact retrieval and delivery, including the repository contract and storage adapter boundary. It does not arbitrate, compose, or execute the retrieved capability.

## 🟣 02 Why

Artifact storage and runtime composition solve different problems. A stable repository contract lets hosts retrieve versioned artifacts from local caches or durable storage without teaching FSM_COS how Azure is organized or making storage responsible for arbitration.

## 🔺 03 How

A host requests an artifact through the repository contract; storage supplies bytes; identity and content verification protect the artifact boundary before composition consumes it.

## 🟢 04 See it in a minute

Follow the documented local configuration and build steps below; test the Core contract first, then the Azure adapter with explicitly configured storage.

### Visual Studio-first source quick start

1. Clone the repository and open `TheSingularityWorkshop.MicroBundleRepository.slnx` in Visual Studio.
2. Open **View → Terminal** and confirm the terminal is at the repository root.
3. Restore, build, and test the current source:

```powershell
dotnet restore TheSingularityWorkshop.MicroBundleRepository.slnx
dotnet build TheSingularityWorkshop.MicroBundleRepository.slnx --configuration Release --no-restore
dotnet test TheSingularityWorkshop.MicroBundleRepository.slnx --configuration Release --no-build
```

These commands validate the source and test projects. They do not publish an artifact or require production storage credentials.

## 🟪 05 Documentation and theory

[CiAi-assisted deployment vision](docs/CIAI_DEPLOYMENT_VISION.md) · [Complete domain map and coverage gaps](docs/DOMAIN_MAP.md) · [Federation implementation status and explicit gaps](docs/FEDERATION_STATUS.md) · [StoryBuilder Pages experience brief](docs/coordination/StoryBuilderExperienceBrief.md) · [Portable artifact identity and mapping](docs/IDENTITY_RECONCILIATION.md) · [Local Experience artifact providers](docs/LOCAL_EXPERIENCE_PROVIDERS.md) · [REST package release checklist](docs/REST_RELEASE_READINESS.md) · [Living lifecycle diagram](docs/images/microbundle-lifecycle.svg) · [Artifact delivery at simulation scale](docs/SIMULATION_SCALE.md) · [Experience publication model](docs/images/experience-publication-model.svg) · [Artifact identity](docs/images/microbundle-artifact-identity.svg) · [Delivery boundary](docs/images/microbundle-delivery-boundary.svg) · [Repository boundary](docs/images/microbundle-repository-boundary.svg) · [Projects and boundaries](#projects) · [Azure configuration](#azure-configuration) · [Development](#development)

---

## Detailed guide

**The durable artifact boundary for MicroBundles.**

This repository stores and delivers versioned MicroBundle artifacts. It deliberately does not become a database, composition engine, arbitration engine, Experience host, or GUI.

## The boundary

~~~text
Experience / published manifest
          |
          v
   local bundle cache
          |
          | missing artifact
          v
IMicroBundleRepository
          |
          v
Azure Blob Storage
          |
          v
 verified artifact bytes
          |
          v
       FSM_COS
   dependency closure
   load once
   arbitration
   convergence
          |
          v
   RuntimeAssembly
          |
          v
    FSM_Execution
   execution boundaries
   nested execution
~~~

The architectural invariant is simple:

> **Blob Storage is the substrate. MicroBundleRepository is the delivery boundary. FSM_COS is the composition boundary. FSM_Execution owns execution of the resulting runtime.**

## Artifact identity

A MicroBundle revision has the portable identity:

```text
(ontology, exact version, SHA-256)
```

The repository preserves the existing `MicroBundleArtifactAddress` contract while adding a durable mapping between portable revisions and repository-local storage addresses:

- **Portable revision:** canonical ontology + exact version + SHA-256 of the immutable bytes.
- **Repository-local address:** `MicroBundleArtifactAddress(ulong bundleId, version, contentHash)`.
- **Local numeric ID:** a non-zero storage handle allocated by this repository. It is not globally portable and must not be authored into an Experience manifest.
- **Domain/runtime identity:** `MicroBundleDescriptor.Id` and numeric dependency references remain a separate MicroBundleDomain/FSM_COS contract.

The mapping is one-to-one and durable. Re-ingesting the same complete revision returns its existing binding; conflicting, corrupt, missing, or mismatched bindings fail closed. The repository computes the SHA-256 from the supplied bytes and verifies the immutable artifact before exposing a binding. The REST identity-binding response includes the repository-local `BundleId` for repository-scoped compatibility routes; that handle is not a secret or a portable identity and must never be substituted for the domain/runtime ID. Cross-repository consumers retain the portable tuple. See [Portable identity reconciliation](docs/IDENTITY_RECONCILIATION.md) for the remaining cross-repository proof.

The physical Azure location remains repository-local and deterministic:

~~~text
microbundles/
└── artifacts/
    └── {bundleId}/
        └── {version}/
            └── {sha256}.bundle
~~~

See [Durable MicroBundle revision identity bindings](docs/IDENTITY_BINDINGS.md) for the normative mapping, persistence guarantees, and filesystem/Azure concurrency boundaries.

## Projects

~~~text
src/
├── Core/
│   └── TheSingularityWorkshop.MicroBundleRepository.Core
│       └── platform-neutral contracts and artifact identity
├── Azure/
│   └── TheSingularityWorkshop.MicroBundleRepository.Azure
│       └── Azure Blob Storage implementation
├── Local/
│   └── TheSingularityWorkshop.MicroBundleRepository.Local
│       └── filesystem implementation
├── REST/
│   ├── TheSingularityWorkshop.MicroBundleRepository.Rest
│   │   └── transport-only REST delivery adapter
│   └── TheSingularityWorkshop.MicroBundleRepository.Rest.Host
│       └── REST API host
├── FSM_COS/
│   └── TheSingularityWorkshop.MicroBundleRepository.FSM_COS
│       └── separate runtime catalog and artifact materialization adapter
└── CLI/
    └── TheSingularityWorkshop.MicroBundleRepository.Cli
        └── platform-neutral human operational client

tests/
├── Core/
│   └── deterministic artifact identity tests
├── Azure/
│   └── deterministic Azure path/configuration tests
├── Local/
│   └── deterministic filesystem persistence tests
├── REST/
│   └── REST boundary tests
└── FSM_COS/
    └── runtime-ID to repository-address mapping and materialization tests
~~~

### Add it to an existing project

Choose the smallest dependency that matches the host's responsibility:

- **Artifact contract only:** reference `TheSingularityWorkshop.MicroBundleRepository.Core`.
- **Filesystem persistence:** add `TheSingularityWorkshop.MicroBundleRepository.Local` for local development and deterministic tests.
- **Azure Blob persistence:** add the Azure adapter and authenticate through `DefaultAzureCredential`; keep account keys out of source control.
- **HTTP delivery:** add the REST adapter/host only when the deployment needs that transport.
- **Runtime composition/materialization:** reference `TheSingularityWorkshop.MicroBundleRepository.FSM_COS`. This separate integration package bridges verified REST artifact bytes into FSM_COS. The REST delivery package itself has no MicroBundleDomain or FSM_COS dependency.

The project files declare source package versions, not proof of publication. Verify the exact package/version on NuGet before depending on it; until then, use a local project reference from the host solution.

For example, from the host project directory (adjust the relative path to your clone):

```powershell
dotnet add reference ..\\TheSingularityWorkshop.MicroBundleRepository\\src\\Core\\TheSingularityWorkshop.MicroBundleRepository.Core\\TheSingularityWorkshop.MicroBundleRepository.Core.csproj
```

### Core

`TheSingularityWorkshop.MicroBundleRepository.Core` has no Azure, GUI, or host dependency.

Its central contract is:

~~~csharp
public interface IMicroBundleRepository
{
    ValueTask<MicroBundleArtifact?> GetAsync(
        MicroBundleArtifactAddress address,
        CancellationToken cancellationToken = default);

    ValueTask PutAsync(
        MicroBundleArtifact artifact,
        CancellationToken cancellationToken = default);
}
~~~

### Identity-only artifact discovery

Discovery is a separate optional capability exposed by `IMicroBundleArtifactCatalog`; it does not widen the basic `IMicroBundleRepository` contract or make inventory a dependency resolver.

```csharp
public interface IMicroBundleArtifactCatalog
{
    ValueTask<MicroBundleArtifactListPage> ListPageAsync(
        MicroBundleArtifactListRequest request,
        CancellationToken cancellationToken = default);
}
```

A request is bounded to 1–500 identities (default 100), can optionally filter by bundle ID and exact version, and accepts an opaque continuation token from the same adapter. A non-null continuation token means more results may remain—even when a filtered page contains no items. Listing returns artifact addresses only; it never downloads payload bytes or chooses a dependency revision.

The REST host exposes this as:

```http
GET /api/microbundles/identities?pageSize=100
GET /api/microbundles/identities?bundleId=2110&version=1.0.0
GET /api/microbundles/identities?pageSize=100&continuationToken={opaque-token}
```

The Core contract, Local and Azure adapters, REST client/host, and focused tests own this behavior. It remains distinct from exact-address retrieval, Experience publication discovery, semantic dependency resolution, materialization, and FSM_COS composition. See [the domain map](docs/DOMAIN_MAP.md) for implementation evidence and remaining gaps.

### Local development

`TheSingularityWorkshop.MicroBundleRepository.Local` implements the same `IMicroBundleRepository` contract using a configurable filesystem root. It requires no Azure account, credentials, or network service.

Storage is deterministic:

~~~text
{root}/{bundleId}/{version}/{sha256}.bundle
~~~

The adapter verifies bytes against the supplied SHA-256 address when retrieving an artifact. The local adapter is for development and testing; it is not itself a network server. The REST host can select a local provider separately from Azure storage.

The Local tests are included in `TheSingularityWorkshop.MicroBundleRepository.slnx` and run with the same repository-wide `dotnet test` command.

### Azure

`TheSingularityWorkshop.MicroBundleRepository.Azure` uses the Microsoft Azure SDK and `DefaultAzureCredential`.

That means the storage account key does not belong in application configuration or source control. Local development can authenticate through Visual Studio or Azure CLI; Azure-hosted applications can later use managed identity without changing the repository contract.

## Human operation without GUI

The repository now has a deliberately small console client:

~~~text
CLI
 |
 | HTTP
 v
Repository REST API
 |
 v
IMicroBundleRepository
 |
 v
Azure Blob Storage
~~~

The CLI is not a second repository implementation. It is a thin operational surface over the REST boundary, and it has no dependency on WebForge, Blazor, WPF, Unity, FSM_COS, or GUI packages.

Set `MICRO_BUNDLE_REPOSITORY_URL` or pass `--url`:

~~~powershell
$env:MICRO_BUNDLE_REPOSITORY_URL = "http://localhost:5000/"
dotnet run --project src/CLI/TheSingularityWorkshop.MicroBundleRepository.Cli -- health
~~~

Inspect the repository:

~~~powershell
dotnet run --project src/CLI/TheSingularityWorkshop.MicroBundleRepository.Cli -- list
~~~

Publish a local artifact by its portable identity:

~~~powershell
$env:MICRO_BUNDLE_REPOSITORY_WORKSHOP_PUBLISHER_KEY = "<Workshop-issued credential>"
dotnet run --project src/CLI/TheSingularityWorkshop.MicroBundleRepository.Cli -- publish workshop/example 1.0.0 ./bundle.bin
~~~

The publisher credential is supplied by the Workshop host through the environment. It is never accepted as a command-line argument or printed. The CLI sends it only on the mutation request. The repository computes the content hash, allocates the repository-local numeric ID, returns the portable identity binding, and the REST client reads the artifact back and verifies the exact bytes. Remote publishing requires HTTPS; plain HTTP is accepted only for loopback development. The authenticated publisher does not follow redirects.

The old caller-selected numeric-ID `put` command is retired. Numeric IDs remain repository-local results and retrieval addresses, not publisher inputs.

Retrieve a known artifact using its repository-local numeric address:

~~~powershell
dotnet run --project src/CLI/TheSingularityWorkshop.MicroBundleRepository.Cli -- get 2110 1.0.0 <sha256> ./bundle.bin
~~~

The CLI remains a thin operational surface over the REST boundary. A Workshop editor, mailbox, or other trusted host can invoke the same identity-aware publishing contract without moving storage allocation or authorization policy into the CLI.

## Azure configuration

The first deployment target is intentionally minimal:

- StorageV2
- Standard performance
- LRS redundancy
- Hot access tier
- one private `microbundles` container
- public blob access disabled
- secure transfer enabled
- TLS 1.2 minimum
- no database
- no CDN
- no Front Door
- no geo-replication

See [Azure setup](docs/AZURE_SETUP.md) for the portal and CLI configuration.

See [architecture](docs/ARCHITECTURE.md) for the full repository boundary.

## Experience artifact publication

The REST host also exposes a separate Experience artifact store and mutable publication pointer. Every mutation—including MicroBundle artifact writes, portable identity ingestion, Experience artifact uploads, and publication-pointer changes—requires the Workshop editor credential configured as `Repository:WorkshopPublisherKey` and supplied in `X-Workshop-Publisher-Key`. The host fails closed with `503` when that credential is not configured and rejects missing or incorrect credentials with `401`. The former generic `Repository:WriteApiKey` / `X-Repository-Write-Key` contract no longer grants write authority.

Experience artifacts are stored as immutable serialized bytes at `experiences/artifacts/{experienceId}/{version}/{sha256}.experience`. The repository verifies the content hash and remains independent of WebPage or any specific Experience implementation; the host retrieves the verified artifact, interprets its definition, and passes its MicroBundle requirements to FSM_COS. Artifact storage and the mutable publication pointer remain separate concerns.

`RestExperienceClient` is the read-only consumer path. `RestExperiencePublisher` is the typed producer path: it sends the existing Workshop publisher credential, uploads opaque `ExperienceArtifact` bytes, and reads back the exact bytes and publication pointer to verify writes. It does not define or parse an Experience manifest; serialization remains owned by the producing host.

A producer can publish an already-serialized payload without teaching the repository its format:

```csharp
using System.Security.Cryptography;

var contentHash = Convert.ToHexString(SHA256.HashData(payloadBytes)).ToLowerInvariant();
var address = new ExperienceArtifactAddress(experienceId, version, contentHash);
var artifact = new ExperienceArtifact(address, payloadBytes);

var publisher = new RestExperiencePublisher(repositoryUri, transport, publisherKey);
await publisher.PutAsync(artifact, cancellationToken);
await publisher.PublishAsync(new ExperiencePublication(address), cancellationToken);
```

The producer owns `payloadBytes` and its serialization contract. Inject `publisherKey` from the host's secret/configuration provider; do not hard-code it. Publishing is a separate explicit step after immutable upload/readback.

| Method and route | Purpose |
|---|---|
| `PUT /api/microbundles/identity` | Ingest Base64 bytes under `{ ontology, version, contentBase64 }`; the repository computes SHA-256 and returns the portable identity plus its repository-local numeric binding. |
| `GET /api/microbundles/identity?ontology=...&version=...&contentHash=...` | Resolve a complete portable revision identity to its durable local binding. |
| `GET /api/microbundles/identity/{bundleId}` | Resolve a local numeric ID back to its exact portable identity. |
| `PUT /api/experiences/{experienceId}/{version}/{contentHash}` | Upload immutable bytes as JSON `{ experienceId, version, contentHash, contentBase64 }`. The host verifies SHA-256, stores the artifact, and reads it back before returning `204`. |
| `PUT /api/experiences/{experienceId}/publication` | Explicitly move the publication pointer using JSON `{ version, contentHash }`. The referenced immutable artifact must already exist and pass integrity verification. |
| `DELETE /api/experiences/{experienceId}/publication` | Remove the publication pointer. Immutable artifact bytes are retained. |
| `GET /api/experiences/{experienceId}/publication` | Read the current publication pointer. |
| `GET /api/experiences/{experienceId}/{version}/{contentHash}` | Retrieve an immutable Experience artifact by its complete address. |

The artifact limit is configured by `Repository:MaxExperienceArtifactBytes` (default 10 MiB). The JSON/Base64 request-body limit is separately configured by `Repository:MaxExperienceArtifactRequestBytes` (default 14 MiB); deployments that raise the artifact limit must also size the request limit for Base64 expansion and JSON overhead. Both values should be positive.

Publication is an explicit authorized pointer update. The current catalog contract is last-write-wins for concurrent authorized publishers; it does not provide compare-and-swap or conflict detection. A successful publication response is read back from the catalog, but that read-back is not a concurrency lock. Do not treat this endpoint as a transactional release coordinator.
## What this repository does not do

It does not:

- discover semantic dependencies
- resolve MicroBundle dependency graphs
- arbitrate installed bundles
- construct RuntimeAssembly
- own Experience composition
- host WebForge, Unity, MyVR, or another presentation surface
- provide general-purpose CRUD/query persistence

Those boundaries matter.

The repository answers:

> **Given this complete MicroBundle artifact address, where are its bytes and can I verify them?**

For operational observation, the existing `GET /api/microbundles` endpoint exposes artifact identity, size, and storage metadata. For bounded identity discovery, the host separately exposes `GET /api/microbundles/identities?pageSize=100`. The identity endpoint returns only `bundleId`, `version`, and `contentHash`, with an opaque `continuationToken` when another page may exist. Page sizes are limited to 1–500; optional `bundleId` and exact `version` filters are supported (a version filter requires a bundle ID).

Continuation tokens are adapter-specific and must be returned unchanged to the same repository adapter. Azure passes through the Blob Storage continuation token and reads blob names without downloading payloads; a filtered Azure page may be empty while still carrying a continuation token. The local adapter uses a deterministic identity cursor, but neither adapter promises snapshot isolation while artifacts are changing. This is deliberately narrower than semantic discovery: it does not resolve dependencies or assign meaning.

The Workshop can manifest repository delivery through explicit **mailboxes**. A mailbox is an intake/delivery surface over a declared destination; the underlying repository still performs deterministic, content-addressed storage.

FSM_COS answers:

> **Given the requested MicroBundles, how do I compose and arbitrate them into a RuntimeAssembly?**

## Development

Build and test the explicit solution rather than relying on folder inference:

~~~powershell
dotnet restore TheSingularityWorkshop.MicroBundleRepository.slnx
dotnet build TheSingularityWorkshop.MicroBundleRepository.slnx --configuration Release
dotnet test TheSingularityWorkshop.MicroBundleRepository.slnx --configuration Release
~~~

The Azure integration test path will be added once the real development storage account is provisioned; the current test suite intentionally has no hidden dependency on a live cloud resource.

## Why Blob Storage first?

MicroBundles are artifacts.

A repository should be able to move an artifact from durable storage to a resident/local cache without introducing a query engine between the request and the bytes.

That gives us the shape we want:

~~~text
artifact address
      ↓
deterministic blob location
      ↓
bytes
      ↓
SHA-256 verification
      ↓
local/resident cache
      ↓
FSM_COS
~~~

Storage can evolve later. The composition contract does not need to know that it was Azure today.

## Experience publication state

The Experience artifact repository is immutable. Publication is a separate pointer that identifies which immutable artifact is currently live.

~~~text
experiences/
├── artifacts/{experienceId}/{version}/{sha256}.experience
└── publications/{experienceId}.publication.json
~~~

The publication lifecycle is:

~~~text
publish v1
    ↓
publication → v1
    ↓ modify
publication → v2
    ↓ unpublish
no publication
~~~

`IExperienceCatalog` owns that pointer. Unpublishing removes the pointer; it does not delete the immutable artifact bytes. This keeps artifact identity, publication state, and FSM_COS composition as separate boundaries.

~~~csharp
public interface IExperienceCatalog
{
    ValueTask<ExperiencePublication?> GetPublishedAsync(...);
    ValueTask PublishAsync(ExperiencePublication publication, ...);
    ValueTask UnpublishAsync(ulong experienceId, ...);
}
~~~

That gives an Experience a durable path from definition to consumption:

~~~text
Experience definition
       ↓
serialize
       ↓
immutable artifact
       ↓
Azure Blob Storage
       ↓
publication pointer
       ↓
FSM_COS
       ↓
RuntimeAssembly
~~~

---

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" height="200" />
  </a>
</p>

<p align="center">
  <em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://www.patreon.com/TheSingularityWorkshop">Support the Workshop</a>
</p>


### Local Experience development

When `Repository:Mode` is `Local`, the REST host registers filesystem-backed `IExperienceRepository` and `IExperienceCatalog` implementations under `Repository:LocalRoot`. Immutable Experience bytes and mutable publication pointers share that root but use separate `artifacts/` and `publications/` areas. The Local adapter supports the same upload, publication lookup, immutable retrieval, and unpublish semantics as the Azure-backed contract; unpublishing removes only the pointer and retains artifact bytes. This enables local consumer integration without requiring an Azure account. It does not prove host composition or Experience activation.
