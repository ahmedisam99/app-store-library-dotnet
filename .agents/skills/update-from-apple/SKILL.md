---
name: update-from-apple
description: Bring the packages up to the App Store APIs Apple publishes today, from syncing its documentation to an open pull request. Use when the user asks to update, sync or catch up with Apple, or names an Apple API version to support.
---

# Update from Apple

Take both packages to what Apple documents today, and stop at an open pull
request. Read "What we cover" in `AGENTS.md` and all of
`docs/internals/spec.md` first. They decide what to add and what to ask about.

## 1. Sync

Work on a branch from `origin/main`, or from the branch the user names.

```bash
dotnet run --project tools/AppleSpec -- sync
```

If it stops on something it does not know, teach it, as `spec.md` describes.
Commit the tool change by itself, then `spec/` by itself, so the rest of the
diff stays readable. If nothing but the manifest's dates changed, say so and
stop.

## 2. Find what changed

Compare against the base, and use all four, because each misses something:

- **Apple's own account:** the diffs of `spec/manifest.json` and
  `spec/*/CHANGELOG.md`, and for App Store Connect the pages named
  `doc-appstoreconnectapi-app-store-connect-api-*-release-notes.json`.
- **`check`:** its failures, and every report marked "New in this release".
- **What `check` cannot see:** walk that list in `spec.md`.
- **Changed schemas and operations:** in the old and new `openapi.json`, compare
  `components.schemas` for changed types and limits on what we already model,
  and `paths` for parameters that became required on what we already call.

## 3. Sort it

Put every change in one of these, and keep the list for the pull request:

- **Add now:** anything in an area we have.
- **Ask:** a new area. Give its purpose, its number of operations and your
  recommendation. Don't wait for the answer before doing the rest.
- **Breaks callers:** Apple renamed, removed or reshaped something we ship. Look
  for a way that keeps existing code compiling and working. If there is none,
  ask before breaking it.
- **Leave out:** what `AGENTS.md` says stays out. For the server package, record
  it in `spec/coverage.server.json` with a reason someone could disagree with.
  Connect needs no record, since `check` only reports an operation we lack and
  skips a deprecated field we lack. Never leave something out because it is a lot
  of work.

When a failure comes from Apple renaming a type we already model, map the new
name instead of adding a second type: in `coverage.server.json` for the server
package, and in `RenamedTypes` in `ConnectCheck.cs` for Connect. When Apple
gives the old name to a new shape, our type keeps its name and its shape, and
the new shape gets a suffix, as in "Advanced Commerce versions" in
`docs/internals/server.md`.

## 4. Implement

Work through one area at a time, and commit each. For each one, find the closest
endpoint or model we already have and copy its shape, its comments and its
tests. Then walk "Hit every surface" in `AGENTS.md`.

Write names, types and descriptions from the page in `spec/`, not from memory.

## 5. Finish

1. `check` has no failures, and every "New in this release" is added or on your
   list to ask about. Then run `check --update-baseline`, and not before.
2. In each package's README: the Apple version it was checked against, what it
   covers, and what it deprecates.
3. Bump `<Version>` in each package that changed, by the rules in
   `docs/operations/release.md`. A version that was never released is bumped
   already.
4. Run everything under "Verifying" in `AGENTS.md`.
5. If `AGENTS.md`, `docs/` or this skill was wrong, missing something or slowed
   you down, fix it in the same pull request.

## 6. Open the pull request

Follow "Pull requests" in `AGENTS.md`. Name Apple's old and new versions, what
callers can now do, anything they must change, and the new areas you are asking
about. Say that no call was made to Apple. Do not merge or release.
