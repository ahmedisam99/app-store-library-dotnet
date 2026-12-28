# The server package

## Verification

`SignedDataVerifier` is what stands between a forged purchase and a customer getting it for free. Apple documents the format of its signed data and not how to verify it, so this does what Apple's own libraries do. Compare against the [Swift one](https://github.com/apple/app-store-server-library-swift) before changing a check.

- **`Xcode` and `LocalTesting` verify nothing.** They return the payload without looking at its signature or certificates, since Xcode signs with a local key. The environment therefore always comes from the caller. Choosing it from the payload would let anyone skip verification by writing `Xcode` in it.
- **Most tests use `LocalTesting`.** So a passing decode test says nothing about verification. The tests that do verify are in [`SignedDataVerifierTests.cs`](../../test/Enjna.AppStoreServerLibrary.Tests/SignedDataVerifierTests.cs), and use a generated root certificate.
- **The date depends on online checks.** With them, certificates are judged as of now. Without them, as of when the data was signed, so that an old transaction still verifies after its certificate expires.
- **Not being able to ask is not a refusal.** When Apple's OCSP server can't be reached the status is `RetryableVerificationFailure`, so callers can try again. Every other failure is final.
- **The app's identifiers are optional.** Leaving out `bundleId` or `appAppleId` skips that check, and `appAppleId` is only compared in Production.

## One key, many apps

An In-App Purchase key works for every app in the account, so the client is not tied to one. Each method takes the `bundleId` that goes into that request's token.

## Signatures

Everything the package signs for StoreKit is a JWS from a `JWSSignatureCreator`, except the original promotional offers. Those are a bare ECDSA signature over fields joined by an invisible separator, which is why `PromotionalOfferSignatureCreator` stands alone.

## Advanced Commerce versions

Most Advanced Commerce requests have two versions. When Apple added version 2, it gave it the plain names and renamed version 1, so its `SubscriptionCreateRequest` became `SubscriptionCreateRequestV1`. Callers already used our plain names, so here version 1 keeps them and version 2 ends in `V2`. [`coverage.server.json`](../../spec/coverage.server.json) maps the two.

Apple gives some fields a meaning when they are absent, so these types leave an unset optional field out of the request. The other requests write it as `null`, and so do the version 1 in-app requests. When you add an optional field to one of those, leave it out when it's null, or every existing caller starts sending it.

## Enums

String enums use `JsonEnumMemberConverter`. One that Apple can send us starts with `_Unmapped`, which is what a value it added later reads as. One we only send, such as `SortOrder`, has no need of it. Integer enums use neither, because an unknown number survives the cast on its own.

## Errors

A failed call throws `APIException`. `ApiError` is null for a code `APIError` doesn't have, and `RawApiError` always holds the number. So a new code is an addition, not a fix.
