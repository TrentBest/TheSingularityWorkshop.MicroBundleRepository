# Repository federation: boundary and implementation status

## Purpose

Federation means that an artifact may remain under the custody of an independently operated repository while a consuming host retrieves the exact immutable revision it has selected. It does not mean that every remote repository is automatically discoverable, trusted, licensed, or executable.

This document separates the architectural capability of the repository contract from federation infrastructure that is not yet implemented here.

## Implemented foundation

The current repository provides the following building blocks:

- **Portable revision identity:** canonical ontology, exact version, and SHA-256 digest.
- **Repository-local binding:** each repository maps that portable tuple to its own numeric storage address. The local ID is not portable and must not be copied into a cross-repository manifest.
- **Exact artifact delivery:** repository reads address one immutable revision; returned bytes are verified against SHA-256 before delivery.
- **Storage adapters:** filesystem and Azure implementations persist repository-local identity bindings and immutable artifact bytes.
- **Transport boundary:** REST exposes repository operations without moving dependency closure or runtime composition into the repository.

The portable identity resolver is an exact-revision lookup. It is not a general-purpose semantic search engine or dependency catalog.

## Explicitly not implemented by this repository

The following are federation capabilities that require a separate layer or future work. They must not be inferred from the existence of the Core contract or storage adapters:

- a federated repository registry or directory;
- automatic discovery of arbitrary Internet repositories;
- repository admission, trust, publisher authentication, or license policy;
- cross-repository source routing or failover;
- signed repository metadata or publisher attestations;
- a global identity namespace or globally allocated numeric bundle IDs;
- dependency closure, version arbitration, or composition;
- Experience activation or executable-content safety policy.

A repository may be operated by a third party and still implement the Core contract, but this repository does not currently provide the directory, admission, routing, or governance plane that would make such sources federated participants.

## Required flow for a future federation layer

A future federation coordinator should preserve the existing boundaries:

```text
Experience / manifest
  portable identity: ontology + exact version + SHA-256
                  |
                  v
       federation / admission layer
       - select an explicitly admitted source
       - apply trust and licensing policy
       - route the exact identity
                  |
                  v
       repository adapter / Core contract
       - map to repository-local address
       - retrieve immutable bytes
       - verify SHA-256
                  |
                  v
       verified opaque artifact bytes
                  |
                  v
       FSM_COS
       - resolve dependency closure
       - project local slots
       - validate and compose
                  |
                  v
       FSM_Execution
```

The federation layer may choose an admitted source; it may not silently choose a different version or digest. If the exact identity is absent, unavailable, unauthorized, or fails verification, the request must fail closed. A source retry is permitted only when the requested portable identity remains unchanged.

## Authority boundaries

| Concern | Owner |
|---|---|
| Capability ontology and dependency meaning | MicroBundleDomain |
| Immutable artifact identity and verified delivery | MicroBundleRepository |
| Physical storage and repository-local binding | Repository provider |
| Source admission, trust, licensing, and routing | Future federation/governance layer |
| Dependency closure, local slot projection, arbitration, composition | FSM_COS |
| Runtime execution | FSM_Execution |
| Visitor narrative and continuity | StoryBuilder |

## Verification status

The repository's exact artifact integrity and provider-specific identity-binding behavior are covered by repository tests. The portable FSM_COS catalog has separate source-integrated regression coverage for exact identity resolution, staging, and publication of a complete catalog generation.

Those tests do not prove a live multi-repository federation. Live external-provider admission, credential exchange, remote routing, failover, publisher attestation, and end-to-end Experience activation remain unverified and are not claimed by the Pages experience.

## Design rule

> Keep the repository boring and exact: one requested immutable revision in, verified bytes out.

Federation can become sophisticated above that boundary without turning the repository into a global catalog, policy engine, dependency resolver, or runtime host.
