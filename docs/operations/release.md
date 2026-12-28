# Releasing

Release only when I ask. Publishing a GitHub release runs [`publish.yml`](../../.github/workflows/publish.yml), which tests both packages and pushes the one its tag names to NuGet. A version on NuGet can be unlisted, but never replaced or reused.

## Choosing the version

The version is `<Version>` in the package's project file, and it is bumped in the pull request that changes the package.

- **Major:** existing code stops compiling or behaves differently.
- **Minor:** anything new, including a new `[Obsolete]`, since that warning fails builds that treat warnings as errors.
- **Patch:** fixes only.

A version isn't released until it is on [NuGet](https://www.nuget.org/profiles/ahmedisam99). If the project file is already ahead of it, add your change to that version, and raise it only if your change calls for a bigger step.

## Publishing a package

1. Check that the latest commit on `main` passed CI, and that `<Version>` there is the one to release.
2. Write the notes. Read what changed with `git log <last tag>..origin/main -- src/<package>`, and follow the [last release](https://github.com/ahmedisam99/app-store-library-dotnet/releases): one bullet for each thing a caller gains or must do, then the Apple versions it was checked against, then the link to the full changelog.
3. Create the release. The tag must match `<Version>`, or the run stops before publishing.

   ```bash
   gh release create connect-vX.Y.Z --target main --title connect-vX.Y.Z --notes-file <file>
   ```

4. Watch the run with `gh run watch`, then check that NuGet lists the version. It takes a few minutes to appear.
5. Publish the docs site.

To release both packages, create two releases.

If a run fails before it pushes, fix the cause and rerun it. `publish.yml` can also be started by hand with a package's name, for a release whose tag is already out. That way skips the tag check, so a version that is already on NuGet finishes green and publishes nothing.

NuGet trusts this repository's `publish.yml` by its file name, with no stored key. Renaming the file breaks publishing until the policy on nuget.org is changed.

## The docs site

The [API reference](https://ahmedisam99.github.io/app-store-library-dotnet/) is built from `main` for both packages, and only by hand:

```bash
gh workflow run docfx.yml
```
