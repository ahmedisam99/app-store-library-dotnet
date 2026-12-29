# Docs

Decisions, traps and procedures for working on this repository. Using the packages is covered by [their](../src/Enjna.AppStoreServerLibrary/README.md) [READMEs](../src/Enjna.AppStoreConnectApi/README.md). Most changes need no page here: read [what belongs](../AGENTS.md#documentation) before you add one.

## Internals

- [Apple's documentation](internals/spec.md): the snapshot in `spec/`, refreshing it, what `check` proves, and what it cannot see
- [The server package](internals/server.md): verification, signatures, enums and errors
- [The Connect package](internals/connect.md): how an endpoint is written, response envelopes, partial updates, uploads and webhook notifications

## Operations

- [Releasing](operations/release.md): publish a package to NuGet, and the docs site
