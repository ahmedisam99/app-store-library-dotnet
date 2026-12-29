# Apple's documentation

`spec/` is a snapshot of what Apple publishes: four documentation sets for the server package, and for App Store Connect both the documentation and the OpenAPI document. [`manifest.json`](../../spec/manifest.json) says which version of each we have. It is vendored so that `git diff spec/` shows what Apple changed, and `check` runs offline.

Apple's documentation covers the shape of its APIs. It says nothing about how to validate a certificate chain, ask OCSP about it, or parse a receipt. For those three, and only those, read Apple's [Swift library](https://github.com/apple/app-store-server-library-swift).

## Refreshing it

```bash
dotnet run --project tools/AppleSpec -- sync
```

It fetches every page, which takes about a minute.

- **It refuses what it does not know.** A key or section Apple has never used before stops the sync with exit code 2, since skipping it could drop something that matters. Read a page that has it. If it says something about the API, record it in [`Model.cs`](../../tools/AppleSpec/Model.cs) and [`Normalizer.cs`](../../tools/AppleSpec/Normalizer.cs), and have `check` use it. If it doesn't, allow it with a comment saying what it is.
- **A failed sync leaves `spec/` half updated.** Each source is written as it finishes and the manifest last. Fix the cause and sync again.
- **It deletes what Apple retired.** So a file of ours must never live inside a source's folder.
- **Page names are not stable.** Apple has moved a page's URL from one symbol to another, so files are named after Apple's own id for the symbol.

## What `check` proves

```bash
dotnet run --project tools/AppleSpec -- check
```

A **failure** means a package is wrong, or `check` can no longer read it. A **report** is something for you to judge. The first screen lists the counts, and a count that drops for no reason means it stopped seeing something.

A link into one of these documentation sets fails when its page isn't in `spec/`. Beyond that, the two packages are held to different standards, because Apple adds to App Store Connect in most releases, and a new area waits for the maintainer's yes:

- **Server:** anything Apple documents that is neither implemented nor excused fails, error codes included. Excuses are in [`coverage.server.json`](../../spec/coverage.server.json), each with its reason, and an excuse for something Apple removed fails too.
- **Connect:** an operation we lack is only reported, and marked "New in this release" when [`baseline.connect.json`](../../spec/baseline.connect.json) has not seen it. In what we do have, a missing field, a missing enum value, a wrong link or a missing `[Obsolete]` fails.

`check --update-baseline` records Apple's current operations as seen, which removes every "New in this release" mark. Run it last, once you have dealt with each one or listed it for me.

## What `check` cannot see

Look for these yourself in `git diff spec/`:

- **Types and limits.** A field that became nullable, required, longer, or a different type still has the same name.
- **Deprecations in the server package.** `check` reads Apple's flags only for Connect.
- **Query parameters.** Connect takes any through `AppStoreConnectQuery`, except those of the sales and finance reports, which are enums of our own. The server package names each one on its method or request type. In both, Apple can start requiring one that was optional.
- **What an endpoint takes and returns.** `check` matches the route, not the types on it.
- **A Connect class whose name matches none of Apple's types.** It is skipped without a word, so a field it lacks goes unseen. [`connect.md`](connect.md#envelopes) has the naming rule and what to do about an exception.
- **Some wrong links.** The documentation of StoreKit and Xcode isn't in `spec/`, so open those. Elsewhere, a link to a real page that is the wrong one fails only on a Connect method, or a Connect type that `check` knows by name.
- **Behavior described in prose.** Rate limits, required order, and rules on who may call are in Apple's changelogs and articles.
- **Rules on Apple's help pages.** For which states allow an edit, or how long a phased release can pause, Apple's articles link to App Store Connect Help. It isn't in `spec/`, so read it on Apple's site, and expect no sign when it changes.

## False alarms

These look like gaps and are the design:

- **No type for each error.** They are all `APIException`, and a code we don't know still reaches the caller as `RawApiError`.
- **No type for each Connect response.** Three generic envelopes model every JSON:API one ([why](connect.md#envelopes)).
- **A Connect type under another name.** `RenamedTypes` in [`ConnectCheck.cs`](../../tools/AppleSpec/ConnectCheck.cs) lists them.
- **Members Apple doesn't have.** The `…Utc` companions to its millisecond timestamps, `_Unmapped`, `LocalTesting`, and the paging and upload helpers are ours.

## Deprecations

Apple's OpenAPI document leaves `deprecated` off many operations that its documentation pages deprecate, and the pages leave it off some members that the OpenAPI document deprecates, so `check` reads both for Connect. Some members and enum values are deprecated only in their description, with no flag in either, and `check` reads the sentence Apple opens those with. Apple also flags a request type and not the types nested in it, and we mark those too. A request member that Apple deprecates, still requires and names no replacement for gets no `[Obsolete]`, since no caller could avoid the warning. `RequiredThoughDeprecated` in [`ConnectCheck.cs`](../../tools/AppleSpec/ConnectCheck.cs) names each one.
