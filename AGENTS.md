# App Store Library for .NET

Two NuGet packages for Apple's App Store APIs, community maintained and not affiliated with Apple.

| Package | Lives in | Covers | Release tag |
| --- | --- | --- | --- |
| `Enjna.AppStoreServerLibrary` | `src/Enjna.AppStoreServerLibrary` | App Store Server API, App Store Server Notifications, Retention Messaging and Advanced Commerce | `server-vX.Y.Z` |
| `Enjna.AppStoreConnectApi` | `src/Enjna.AppStoreConnectApi` | App Store Connect API | `connect-vX.Y.Z` |

The one decision everything else follows from: Apple's published documentation is the contract. A snapshot of it is in `spec/`, and `tools/AppleSpec` refreshes it and compares both packages against it. So read a name, field or value in `spec/` before you write it. Never write one from memory, or copy it from another library.

The packages are versioned and released separately, and neither depends on the other. The little code they share is copied on purpose.

## A note from the maintainer

I like ambitious ideas, simple systems, and software that feels obvious. Do not preserve complexity just because it already exists. Do not introduce machinery because it looks architecturally impressive. Understand the real constraint, then fight for the smallest model that makes the correct behavior unsurprising.

Channel both "measure twice, cut once" and "yagni". Fight scope creep. Try to honor the dev's intent in both a minimal and realistic fashion.

The rest of this document helps you navigate the repo and make changes effectively. Think of it as good defaults rather than hard rules, with one exception: the hazards below are not negotiable. The developer's preferences override everything else here.

**You** means the agent reading this file. **I** and **me** mean the maintainer.

## What we cover

The goal is Apple's full API, in both packages. Something missing is work not done yet, never "out of scope". Only two things stay out: what Apple had already deprecated before we added it, and what a server can't use, such as an endpoint Apple calls on yours.

- **Areas we have: add everything new, without asking.** That is every endpoint, field, enum value, error code and deprecation. All four documentation sets behind the server package count as areas we have. In App Store Connect, an area is a resource we model plus whatever only exists to describe or manage it, the way versions and images belong to a subscription.
- **New areas: ask me first.** I want them too, but I choose when. Say what the area is for and how many operations it has, and carry on with the rest.

## Updating to Apple's latest version

When I ask for an update, follow the [`update-from-apple`](.agents/skills/update-from-apple/SKILL.md) skill. It ends at an open pull request with the versions bumped. I merge it, and I say when to release.

## The ways to do real harm

1. **Publishing.** Publishing a GitHub release pushes the package to NuGet, where a version can never be replaced. Never create a release, push a tag or run `publish.yml` unless I ask. See [release.md](docs/operations/release.md).
2. **Breaking callers.** Every public type, member, parameter and enum value is in use by someone. Removing, renaming or retyping one needs a new major version and my yes. Adding a parameter to an existing public method breaks compiled callers even when it is optional, so add an overload. What Apple deprecates stays, marked `[Obsolete]` with its replacement named.
3. **Loosening verification.** `SignedDataVerifier` decides whether a purchase is real, and `WebhookNotification` whether a webhook call comes from Apple. Never relax a check to make something pass, and never let the payload choose the environment (why: [server](docs/internals/server.md#verification), [Connect](docs/internals/connect.md#webhook-notifications)).
4. **Leaking real data.** The repository is public. Never commit or paste a real key, receipt, signed transaction, customer or app identifier. The keys and certificates in `test/` were generated for the tests.

## Hit every surface

The most common defect is a change that works in one place and is missing everywhere else. Before calling work done, walk this list and note which entries applied:

- **Siblings.** In-app purchases, subscriptions and subscription groups have parallel versions, localizations and images. A new field on one is usually on the others.
- **Both directions.** A resource's attributes, its create request and its update request are separate types. So are a request, its response, and the notification that carries the same data.
- **Both packages.** A bug in code they share, such as `JsonEnumMemberConverter`, is in both.
- **Deprecations.** `[Obsolete]` on the method, the types behind it and the property, each naming what to use instead.
- **READMEs.** Each package's own `README.md` is its page on NuGet: the Apple version it was checked against, what it covers, what it deprecates and what to use instead, and an example when callers couldn't guess the flow. The root README and `docfx/index.md` only point there.
- **Versions.** `<Version>` in the project file of each package that changed.
- **Docs.** Check whether your change makes a page in `docs/` wrong.

## Verifying

Build first. The other three don't depend on each other, so run them at the same time:

```bash
dotnet build -warnaserror
dotnet test --no-build
dotnet run --no-build --project tools/AppleSpec -- check
dotnet format --no-restore --verify-no-changes
```

- `dotnet test` runs both suites on .NET 8 and .NET 10, the two versions the packages target. For part of one, use `dotnet test --project test/<suite> --filter-method "*Name*"`.
- `check` passing means the shapes match, not that a call works. It has [blind spots](docs/internals/spec.md#what-check-cannot-see), and nothing here ever calls Apple, so say what you could not check.
- A bug fix starts with a failing test.
- Test what a caller relies on: the request's method, path, query and body, and every field of the response. Use Apple's own example payloads as fixtures where its docs have them.

## Pull requests

- Work on a branch. Open a pull request when I ask for one, or when a skill I asked for ends in one. Never merge unless I ask.
- Write the description from [the template](.github/pull_request_template.md), within its word budget. Lead with the problem, and leave out what the diff and CI already show.
- `main` takes only squash merges, and the title with its number becomes the commit. So the title is a plain imperative sentence, like `Add app category and app tag endpoints`.
- Nothing stops a merge on red. Merge only when every check has passed on the latest commit.
- In a stack, base each pull request on the branch below it. After a squash merge, rebase the next one onto `main` with `git rebase --onto origin/main <old base>`.

## Documentation

Most code changes do not need a documentation change. You can read the code.

- `docs/internals/` holds decisions and their reasons, constraints that cross files, and traps the source can't show. Before adding a paragraph, ask what a maintainer would get wrong without it. If reading the code answers that, leave it out.
- `docs/operations/` holds procedures.
- Do not list endpoints, fields, files or counts, narrate control flow, or summarize finished work. Anything that can drift will drift.
- When a decision changes, rewrite or delete the text where it stands. Never add a second account beside it.
- XML doc comments ship in the packages, so every new public member gets one. Write it from Apple's description, in plain words, with a `<seealso>` to Apple's page. The address is the page's `slug` in `spec/`, and can't be guessed from the name.

## Where code lives

- `src/` - the two packages. Models are in `Models/`, enums in `Models/Enums/`, one type per file.
- `test/` - a suite per package, with fixtures under `Resources/`, embedded and read by dotted path.
- `spec/` - Apple's documentation, written by `sync`. Never edit it by hand, except the two files that are ours: `coverage.server.json`, and `baseline.connect.json` through its command.
- `tools/AppleSpec/` - `sync` and `check`.
- `docs/` - for people working on this repo. `docfx/` is the published API reference, generated from the XML comments.

Read the page before you change its subject:

| Subject | Page |
| --- | --- |
| `spec/`, `sync`, `check` and its false alarms | [spec.md](docs/internals/spec.md) |
| The server package: verification, signatures, enums, errors | [server.md](docs/internals/server.md) |
| The Connect package: endpoints, models, updates, uploads, webhook notifications | [connect.md](docs/internals/connect.md) |
| Releasing a package and the docs site | [release.md](docs/operations/release.md) |

## Taste

- **Consistency over novelty.** Find the closest thing that exists and mirror its layout, naming and comments. Say where you diverged and why. Never build a second way beside the first.
- **C# names, Apple's wire names.** `Sku`, `Url` and `Id` in C#, and Apple's exact spelling in `[JsonPropertyName]` and `[EnumMember]`.
- **An unknown value never throws.** Apple adds enum values without notice, so every string enum it can send us starts with `_Unmapped`.
- **Library code.** File-scoped namespaces, explicit usings, and `ConfigureAwait(false)` on every await in `src/`. A new dependency needs my yes, since every caller inherits it.
- **Carry refactors all the way.** Once the change works, delete everything that only the old way needed, stale docs included.
- **Default to no comment.** Prefer a better name. Outside XML docs, a comment is one or two lines on something the code can't show, such as a quirk of Apple's.
- **Weigh tradeoffs out loud.** Do not agree by default. If a rule here fights the task, say so loudly and get my sign-off before breaking it.
