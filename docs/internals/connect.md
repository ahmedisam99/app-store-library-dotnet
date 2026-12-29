# The Connect package

## How an endpoint is written

`check` reads the client's source to learn which operations it covers, so each endpoint keeps a shape it can follow. It fails on any call it can't read.

- One public method makes one request, and no two methods make the same one.
- `path:` and `method:` are passed by name. The path is a literal, or a string with only plain parameters in its holes, which `RequestPath` escapes. The method is `HttpMethod.X`.
- The `<seealso>` links to Apple's page for that exact route.
- A method takes the `V2` of its route only when the package has the version 1 method too. So `CreateGameCenterAchievementAsync` calls version 2, while its types keep Apple's name, `GameCenterAchievementV2`.

A public method that calls no endpoint, such as a paging helper, goes on the exemption list in [`ConnectCheck.cs`](../../tools/AppleSpec/ConnectCheck.cs).

When Apple requires a filter, make it a parameter and add it with `SetRequiredFilter`, which refuses a query that contradicts it. When Apple starts requiring one on an endpoint we have, add an overload that takes it and hands over to the existing method.

## Envelopes

Apple's OpenAPI document has a response type for each operation, and every JSON:API one is the same three shapes. `Resource<TAttributes>`, `ResourceResponse<T>` and `ResourceListResponse<T>` replace them, so a new resource needs its attributes, its requests and its enums, but no response type. An endpoint under `/relationships/` returns only types and IDs, so it uses the same envelopes with `ResourceIdentifier`.

The matchmaking metrics use `ResourceListResponse` too, though their items aren't resources. Each item is the type Apple calls `…MetricResponse.Data`. Apple's reference and its example responses disagree on two values in there: a granularity is `PT15M` in one and `900` in the other, and a Boolean result is a string in one and a Boolean in the other. Both forms have to be read, so their converters stay. The examples also give each item a `type` that the reference doesn't list, and we don't keep it.

The usage metrics of TestFlight have the same shape, and Apple contradicts itself on two other values: the `data` of a dimension is an ID in the reference and an object with a type and an ID in the examples, and `start` and `end` are a date and time in one and a date in the other. `ResourceIdOrStringConverter` and `DateOrDateTimeOffsetConverter` read both. The matchmaking metrics read both forms of the ID too.

Request types carry Apple's name with the dots removed: `ReviewSubmissionCreateRequest.Data.Attributes` is `ReviewSubmissionCreateRequestDataAttributes`. `check` matches types by that rule, and skips a class it can't match without a word. Where Apple's name would mislead, rename the class and add it to `RenamedTypes` in `ConnectCheck.cs`. Apple's `CustomerReviewResponse` is an envelope, for example, while ours is the developer's reply to a review.

Apple sometimes splits the attributes of one resource into a type for each state, as it does for the images and videos of the App Asset Library. We keep one class with the attributes of all of them, so a state Apple adds later still decodes. `check` compares each of Apple's types with that class, through `AttributesVariant` in `ConnectCheck.cs`.

A request can create other resources in its `included` array, under IDs that the caller makes up. Each needs `${...}` around it, and Apple answers 409 to one without. The reference doesn't say so, only [Apple's answer on its forum](https://developer.apple.com/forums/thread/810505), so say it in the comment of the `Id`.

The `version` of an advanced App Clip experience is a `long`. Apple describes a build version, but a [real response](https://github.com/rorkai/App-Store-Connect-CLI/issues/3218) has a 13-digit number, and an `int` would lose the whole response. `check` can't see this.

## Responses that aren't JSON:API

The performance metrics, the performance overview and the diagnostic logs are plain documents. Each is modelled under Apple's own names, which start with a capital here (`xcodeMetrics` is `XcodeMetrics`), and none can be paged. Pass their media type as `accept:`, since Apple answers 406 to one an endpoint doesn't support.

Apple's types for them are wrong in places. Where its own example or description shows a list and the type says a single value, `JsonSingleOrArrayConverter` reads both, because one mismatched type fails the whole response.

The live performance overview also has other names than Apple's reference, as a [real response](https://github.com/MortenGregersen/Bagbutik/issues/381) shows: `summary`, `error_margin` and `label` for `value`, `errorMargin` and `subSystemLabel`. A private setter reads each into the documented member. `check` can't see this, and without them the values are lost with no error.

## Partial updates

To Apple, a missing attribute means "leave it" and `null` asks to clear it, which some endpoints refuse or ignore. C# can't tell the two apart on a plain property, so the attributes of every **update** request derive from `AttributeChangeSet` and declare each property with `Get` and `Set`. Without them, callers could never clear a value.

Everywhere else a null property is left out of the request, unless null means something to Apple. Then the property is marked `JsonIgnoreCondition.Never`: a relationship's `data`, where null clears it, the `startDate` of a new price, where null means now, and the `endDate` of a new app price, which Apple's example sends as null.

`required` also applies when we read. So a type that Apple uses in requests and responses alike, such as `CapabilitySetting`, has no required members, or one that is missing would lose the whole response. Say in its comment what a request needs.

## Enums

Every enum starts with `_Unmapped`, for a value Apple added after this version. It has no wire value, so sending one throws rather than sending Apple something meaningless.

Apple also sends values that neither its reference nor its OpenAPI document has, such as `PROCESSING` for the status of a device. They stay `_Unmapped`, since a name we make up can't be taken back, and `check` fails once Apple documents one. Say in the comment of the property which ones have been seen.

## Paging

Apple's next-page link is an opaque cursor. Follow it as given and never rebuild it. Only its path and query are used, so a link can't send the token to another host.

## Uploads

Files go to URLs Apple hands back when an asset is reserved, on other hosts. They use an `HttpClient` of their own, so the App Store Connect token never leaves for them. After the bytes are sent, the caller marks the asset as uploaded with an update request. Apple's guide says that request carries `uploaded` and, where the resource takes one, the checksum, so make both `required`. The older resources leave them optional, and changing that would break callers. A build file requires only `uploaded`: the guide doesn't cover builds, and Apple's walkthrough in WWDC25 session 324 commits one without a checksum. A background asset file requires only `uploaded` too, since the 4.1 release notes say its checksum isn't required.

A build doesn't fit in a `byte[]`, and its upload operations are a type of their own with 64-bit offsets, so `UploadFileAsync` streams them. The shared `HttpClient` has no timeout, because its timeout covers a whole request and Apple decides how large a part is. `UploadAssetAsync` limits each request instead, and `UploadFileAsync` limits the time without progress.

## Alternative distribution

Apple's guides are older than its rules here. The API guide and MarketplaceKit, which isn't in `spec/`, still ask for an addendum for the EU that the program license agreement replaced on October 1, 2026, and still describe notifications that Apple deprecated. So take who may do what, and in which region, from Apple's support and help pages.

`GetAlternativeDistributionKeyForAppAsync` returns one key, as Apple's reference has it. The release notes of version 3.7 say that the endpoint shows several, which would make `data` a list and throw a `JsonException`. Nobody has shown such a response, so the comment only warns of it. The 409 in the comment of `CreateAlternativeDistributionKeyAsync` comes from [Apple's forum](https://developer.apple.com/forums/thread/852610).

The README checks a download against the manifest, and not against `fileChecksum`, which Apple barely describes. A [real manifest](https://github.com/Rhizomatica/mercury/blob/4ab44eefa3c43fd74d970845ebff96c514e89fd3/docs/altstore/adp/1.9.20/manifest.json) has a digest for every 10 MiB of a file, and an [older one](https://github.com/Michael-128/qBitControl-releases/blob/c3ac62b7455cfed2f0d742c5d29cfb9e85816c84/ADPS/1.3.3/manifest.json) has none for the encrypted file. So the README refuses a file that the digests don't cover, since its size alone proves nothing.

## Xcode Cloud

An update replaces the actions of a workflow as a whole, so [another client removes one by leaving it out](https://github.com/thatfactory/xcode-cloud-mcp#readme). Whether it replaces a start condition too, or merges it, nobody has shown. So callers read either, change it and send all of it back, and nothing may get lost on the way. That is why everything in them derives from `CiWorkflowPart`, which keeps the members that Apple added after this version. `check` can't see a new type that doesn't. For the same reason, `null` throws for the actions, although Apple's schema allows it: it is what a caller has who read the workflow without them.

The comments say where the live API differs from Apple's reference, or says more:

- `null` removes a start condition, [as someone did on a real workflow](https://github.com/alexander-bain/bainluck/issues/14278).
- A new description alone got [a 409 that asks for `startConditions`](https://developer.apple.com/forums/thread/738938). That was in October 2023, before version 3.2 added the manual start conditions, so it may be over.
- An app without Xcode Cloud [answers 404, as if the app didn't exist](https://github.com/rorkai/App-Store-Connect-CLI/pull/5704), and the list of products [can have old ones](https://github.com/LeiZiKang/BuildBeacon/pull/14).
- A build without a branch [builds the default branch of the repository](https://github.com/isopen-io/meeshy/issues/7589), and nothing says so. Apple's own example leaves the branch out. So `SourceBranchOrTag` is `required` and nullable: a caller has to write `null` to do without. Don't make it plain optional.
- Running an earlier build again needs its workflow too, [as another client found in a live test](https://github.com/rorkai/App-Store-Connect-CLI/pull/863). So `Workflow` is `required`, although Apple's schema leaves it optional. Nobody has shown whether the new build is of the same commit.
- A branch that the start conditions of the workflow don't cover [gets a 409](https://github.com/isopen-io/meeshy/pull/8778).
- A build that was just started has [empty strings in its commit](https://github.com/AvdLee/appstoreconnect-swift-sdk/issues/297), so every URL in there stays a `string`.
- Builds are listed [oldest first](https://github.com/rorkai/App-Store-Connect-CLI/issues/1052).

`LineNumber` is a `long`. Apple gives no limit, and one number that doesn't fit an `int` would lose the whole page of issues.

## Webhook notifications

An endpoint that Apple calls stays out, and the one of a webhook is the caller's too. `WebhookNotification` only reads what arrives there. It exists because callers would get two things wrong on their own: a safe comparison of the signature, and the events about background assets, which have their resource in another place than the rest.

It decides whether an event is real, so it follows the rules of `SignedDataVerifier` in the server package. Nothing reads an event without checking its signature, not even as an option, and every wrong signature ends in the same exception. After that check it never throws, since Apple adds events without notice and documents no body for a test. The states stay strings, because each kind of event takes them from another enum.
