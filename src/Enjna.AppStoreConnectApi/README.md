# App Store Connect API for .NET

A .NET library for the [App Store Connect API](https://developer.apple.com/documentation/appstoreconnectapi) — the API that manages apps, App Store versions, in-app purchases, subscriptions, App Review submissions, Game Center, TestFlight, Xcode Cloud, code signing, alternative distribution, users, customer reviews, and analytics reports.

> This is a community-maintained library and is not affiliated with Apple.

## Table of Contents

1. [Installation](#installation)
2. [Documentation](#documentation)
3. [Obtaining an App Store Connect API key](#obtaining-an-app-store-connect-api-key)
4. [Usage](#usage)
   1. [API Client](#api-client)
   2. [Querying](#querying)
   3. [Paging](#paging)
   4. [Updating resources](#updating-resources)
   5. [Submitting in-app purchases for review](#submitting-in-app-purchases-for-review)
   6. [Retention messages](#retention-messages)
   7. [App Store versions](#app-store-versions)
   8. [App information](#app-information)
   9. [Accessibility declarations](#accessibility-declarations)
   10. [App pricing and availability](#app-pricing-and-availability)
   11. [Signing an app](#signing-an-app)
   12. [Uploading a build](#uploading-a-build)
   13. [Export compliance](#export-compliance)
   14. [Inviting external testers](#inviting-external-testers)
   15. [TestFlight feedback and metrics](#testflight-feedback-and-metrics)
   16. [Sandbox testers](#sandbox-testers)
   17. [Background assets](#background-assets)
   18. [App Asset Library](#app-asset-library)
   19. [Custom product pages](#custom-product-pages)
   20. [Product page experiments](#product-page-experiments)
   21. [In-app events](#in-app-events)
   22. [App Clips](#app-clips)
   23. [Alternative distribution](#alternative-distribution)
   24. [Performance metrics and diagnostics](#performance-metrics-and-diagnostics)
   25. [Webhooks](#webhooks)
   26. [Xcode Cloud](#xcode-cloud)
   27. [Users and access](#users-and-access)
   28. [Game Center](#game-center)
   29. [Deprecated endpoints](#deprecated-endpoints)
   30. [Error Handling](#error-handling)
5. [Using with Dependency Injection](#using-with-dependency-injection)
6. [Coverage](#coverage)

## Installation

### Requirements

- .NET 8.0+

### NuGet

```bash
dotnet add package Enjna.AppStoreConnectApi
```

## Documentation

[Documentation](https://ahmedisam99.github.io/app-store-library-dotnet/index.html)

## Obtaining an App Store Connect API key

Go to Users and Access > Integrations > App Store Connect API to create a key and find your issuer ID. When using a key, you'll need the key ID and issuer ID as well.

This is **not** the same key as the In-App Purchase key the App Store Server API uses. An In-App Purchase key doesn't authenticate against the App Store Connect API, and an App Store Connect API key doesn't authenticate against the App Store Server API. If you use both APIs, create both keys.

Individual keys, created from a user's own profile rather than by an Admin, have no issuer ID and only reach the endpoints that user's role allows. Construct a client for one with `AppStoreConnectAPIClient.ForIndividualKey`.

## Usage

### API Client

`AppStoreConnectAPIClient` implements `IDisposable`. It signs a fresh bearer token for each request and owns the `HttpClient` it creates, so a single long-lived instance is the intended usage.

```csharp
var issuerId = "99b16628-15e4-4668-972b-eeff55eeff55";
var keyId = "ABCDEFGHIJ";
var privateKey = File.ReadAllText("/path/to/AuthKey_ABCDEFGHIJ.p8");

using var client = new AppStoreConnectAPIClient(privateKey, keyId, issuerId);

// Or, with an individual key, which has no issuer ID:
using var individualClient = AppStoreConnectAPIClient.ForIndividualKey(privateKey, keyId);

var query = new AppStoreConnectQuery().Filter("bundleId", "com.example");
var response = await client.ListAppsAsync(query);

foreach (var app in response.Data)
{
    Console.WriteLine($"{app.Id}: {app.Attributes?.Name} ({app.Attributes?.Sku})");
}
```

### Querying

`AppStoreConnectQuery` builds the query parameters the API accepts. Every call returns the same query, so they chain, and every read endpoint that accepts query parameters takes one as an optional argument.

```csharp
var query = new AppStoreConnectQuery()
    .Filter("bundleId", "com.example", "com.example.other") // Several values match as an OR
    .Fields("apps", "name", "bundleId", "sku")
    .Include("appStoreVersions")
    .Sort("-bundleId")
    .Limit(200);

var response = await client.ListAppsAsync(query);
```

Use `Exists`, `Limit(relationship, limit)`, and `Parameter` for relationship existence filters, per-relationship limits, and anything else the API accepts.

### Paging

List responses are paged with an opaque cursor, so follow the next-page link rather than rebuilding the URL. `EnumerateResourcesAsync` walks a first page and everything after it, one page at a time.

```csharp
var firstPage = await client.ListAppsAsync(new AppStoreConnectQuery().Limit(200));

await foreach (var app in client.EnumerateResourcesAsync(firstPage))
{
    Console.WriteLine(app.Attributes?.BundleId);
}
```

`EnumeratePagesAsync` yields whole pages instead, and `GetNextPageAsync` reads exactly one more page, returning `null` at the end.

### Updating resources

An update carries only the attributes you assign. A property you never assign stays out of the JSON, so Apple keeps the value it already has, and the rest of the resource is untouched. That is what makes a partial update partial.

Assigning `null` is a different thing from not assigning at all. It writes an explicit `null`, which asks Apple to clear the stored value:

```csharp
// Clears the end date, leaving the offer open-ended.
await client.UpdateSubscriptionIntroductoryOfferAsync(
    offerId,
    new SubscriptionIntroductoryOfferUpdateRequest
    {
        Data = new SubscriptionIntroductoryOfferUpdateRequestData
        {
            Id = offerId,
            Attributes = new SubscriptionIntroductoryOfferUpdateRequestDataAttributes
            {
                EndDate = null
            }
        }
    });
```

C# can't tell an unassigned property from one assigned `null`, so the attributes of an update request record which properties were assigned and only those reach the wire. `IsAssigned` and `AssignedAttributes` report what the request will carry.

So assignment is what matters, not the value. Copying fields off another object assigns every one of them, and a source field that happens to be `null` then clears the stored value instead of leaving it alone:

```csharp
// Wipes the review note whenever the source happens to have none.
Attributes = new InAppPurchaseV2UpdateRequestDataAttributes
{
    Name = source.Name,
    ReviewNote = source.ReviewNote
}
```

Assign only the properties you mean to change.

Apple documents no behaviour for an explicit `null` on any attribute, and not every attribute has an empty state to return to — a name or a bundle ID doesn't. An endpoint that refuses a null answers with an error you can catch. One that ignores it answers 200 and keeps the stored value, so read the attributes on the response when you expect a value to disappear.

Relationships reach the same result through a different mechanism. `RelationshipDeclaration` and `RelationshipDeclarationList` always write their `data` member, so a declaration with `Data = null` clears the relationship, and leaving the whole declaration off the request leaves it alone.

### Submitting in-app purchases for review

Since App Store Connect API 4.4.1, an in-app purchase's display names, descriptions and images live on a *version*: a draft that goes through App Review as one unit. The in-app purchase itself keeps what stays stable across reviews, such as the product ID, the type and the price. Subscriptions and subscription groups work the same way, through `CreateSubscriptionVersionAsync` and `CreateSubscriptionGroupVersionAsync`.

```csharp
// A draft version for the metadata that goes through App Review together.
var version = await client.CreateInAppPurchaseVersionAsync(new InAppPurchaseVersionCreateRequest
{
    Data = new InAppPurchaseVersionCreateRequestData
    {
        Relationships = new InAppPurchaseVersionCreateRequestDataRelationships
        {
            InAppPurchase = RelationshipDeclaration.To("inAppPurchases", inAppPurchaseId)
        }
    }
});

// Localizations attach to the version, not to the in-app purchase.
await client.CreateInAppPurchaseLocalizationV2Async(new InAppPurchaseLocalizationV2CreateRequest
{
    Data = new InAppPurchaseLocalizationV2CreateRequestData
    {
        Attributes = new InAppPurchaseLocalizationV2CreateRequestDataAttributes
        {
            Locale = "en-US",
            Name = "Coin Pack",
            Description = "500 coins to spend in the shop."
        },
        Relationships = new InAppPurchaseLocalizationV2CreateRequestDataRelationships
        {
            Version = RelationshipDeclaration.To("inAppPurchaseVersions", version.Data.Id)
        }
    }
});
```

An in-app purchase can already have a draft version. Apple says each in-app purchase has one, and products whose metadata predates 4.4.1 have been seen carrying a version 1. So list the versions with `ListVersionsForInAppPurchaseAsync`, filtered on `state`, and reuse a `PREPARE_FOR_SUBMISSION` draft rather than creating another.

Submitting takes three calls: create a review submission for the app, add each version to it as an item, then mark the submission as submitted.

```csharp
var submission = await client.CreateReviewSubmissionAsync(new ReviewSubmissionCreateRequest
{
    Data = new ReviewSubmissionCreateRequestData
    {
        Attributes = new ReviewSubmissionCreateRequestDataAttributes { Platform = Platform.Ios },
        Relationships = new ReviewSubmissionCreateRequestDataRelationships
        {
            App = RelationshipDeclaration.To("apps", appId)
        }
    }
});

await client.CreateReviewSubmissionItemAsync(new ReviewSubmissionItemCreateRequest
{
    Data = new ReviewSubmissionItemCreateRequestData
    {
        Relationships = new ReviewSubmissionItemCreateRequestDataRelationships
        {
            ReviewSubmission = RelationshipDeclaration.To("reviewSubmissions", submission.Data.Id),
            InAppPurchaseVersion = RelationshipDeclaration.To("inAppPurchaseVersions", version.Data.Id)
        }
    }
});

await client.UpdateReviewSubmissionAsync(submission.Data.Id, new ReviewSubmissionUpdateRequest
{
    Data = new ReviewSubmissionUpdateRequestData
    {
        Id = submission.Data.Id,
        Attributes = new ReviewSubmissionUpdateRequestDataAttributes { Submitted = true }
    }
});
```

Poll `GetInAppPurchaseVersionAsync` to follow the version from `WAITING_FOR_REVIEW` through `IN_REVIEW` to `APPROVED` or `REJECTED`. The first in-app purchase of an app has to go to App Review with a new app version, through the App Store Connect website; the review submission flow above is for the ones after it. The App Review screenshot still belongs to the in-app purchase rather than the version, so upload it with `CreateInAppPurchaseAppStoreReviewScreenshotAsync`.

### Retention messages

A retention message is what people see when they start to cancel a subscription. The message belongs to the app, its content goes through App Review as a version, and it appears once you assign it to a subscription.

```csharp
var message = await client.CreateRetentionMessageAsync(new RetentionMessageCreateRequest
{
    Data = new RetentionMessageCreateRequestData
    {
        Attributes = new RetentionMessageCreateRequestDataAttributes { ReferenceName = "Stay with us" },
        Relationships = new RetentionMessageCreateRequestDataRelationships
        {
            App = RelationshipDeclaration.To("apps", appId)
        }
    }
});

var version = await client.CreateRetentionMessageVersionAsync(new RetentionMessageVersionCreateRequest
{
    Data = new RetentionMessageVersionCreateRequestData
    {
        Relationships = new RetentionMessageVersionCreateRequestDataRelationships
        {
            RetentionMessage = RelationshipDeclaration.To("retentionMessages", message.Data.Id)
        }
    }
});

await client.CreateRetentionMessageLocalizationAsync(new RetentionMessageLocalizationCreateRequest
{
    Data = new RetentionMessageLocalizationCreateRequestData
    {
        Attributes = new RetentionMessageLocalizationCreateRequestDataAttributes
        {
            Locale = "en-US",
            Header = "Your coffee is waiting",
            Body = "Stay subscribed and keep it coming."
        },
        Relationships = new RetentionMessageLocalizationCreateRequestDataRelationships
        {
            RetentionMessageVersion = RelationshipDeclaration.To("retentionMessageVersions", version.Data.Id)
        }
    }
});

await client.ReplaceRetentionMessageForSubscriptionAsync(subscriptionId, message.Data.Id);
```

Submit the version for review as above, through the item's `RetentionMessageVersion`. To show a discount with the message, create it with `CreateRetentionOfferAsync`, then add it with `AddRetentionMessageOffersToSubscriptionAsync`. To show an image with it, read about the [App Asset Library](#app-asset-library) before you create the version, which can't change afterwards.

### App Store versions

A version is one release of an app on one platform. The text people read about it is in its localizations, one for each language. This is an update to an app that is on the App Store:

```csharp
// 1. Create the version. It starts with a copy of the metadata of the one on the App Store.
var version = await client.CreateAppStoreVersionAsync(new AppStoreVersionCreateRequest
{
    Data = new AppStoreVersionCreateRequestData
    {
        Attributes = new AppStoreVersionCreateRequestDataAttributes
        {
            Platform = Platform.Ios,
            VersionString = "1.1",
            ReleaseType = AppStoreVersionReleaseType.Manual
        },
        Relationships = new AppStoreVersionCreateRequestDataRelationships
        {
            App = RelationshipDeclaration.To("apps", appId)
        }
    }
});

// 2. So its localizations are already there. Say what's new in each language the app has.
var localizations = await client.ListLocalizationsForAppStoreVersionAsync(
    version.Data.Id,
    new AppStoreConnectQuery().Limit(200));

foreach (var localization in localizations.Data)
{
    await client.UpdateAppStoreVersionLocalizationAsync(localization.Id, new AppStoreVersionLocalizationUpdateRequest
    {
        Data = new AppStoreVersionLocalizationUpdateRequestData
        {
            Id = localization.Id,
            Attributes = new AppStoreVersionLocalizationUpdateRequestDataAttributes
            {
                WhatsNew = whatsNew[localization.Attributes!.Locale!] // Your own text, by locale.
            }
        }
    });
}

// 3. Attach the build that people will install.
await client.ReplaceBuildForAppStoreVersionAsync(version.Data.Id, buildId);
```

Submit the version for review [as above](#submitting-in-app-purchases-for-review), through the item's `AppStoreVersion`. Once App Review approves it, release it:

```csharp
version = await client.GetAppStoreVersionAsync(version.Data.Id);

// A scheduled version waits in this state too, so check the release type, or you could release it early.
if (version.Data.Attributes is
    {
        AppVersionState: AppVersionState.PendingDeveloperRelease,
        ReleaseType: AppStoreVersionReleaseType.Manual
    })
{
    // The API can't cancel this.
    await client.CreateAppStoreVersionReleaseRequestAsync(new AppStoreVersionReleaseRequestCreateRequest
    {
        Data = new AppStoreVersionReleaseRequestCreateRequestData
        {
            Relationships = new AppStoreVersionReleaseRequestCreateRequestDataRelationships
            {
                AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", version.Data.Id)
            }
        }
    });
}
```

- **If a version is already under way,** carry on with that one. Apple creates another only when the platform's current version is `READY_FOR_DISTRIBUTION`. Find it with `ListAppStoreVersionsForAppAsync`.
- **If App Review rejected the version,** it is still in the submission, which is now `UNRESOLVED_ISSUES`. Find that with `ListReviewSubmissionsForAppAsync`. Fix the version, set `Resolved` on its item with `UpdateReviewSubmissionItemAsync`, then submit that same submission again.
- **To take a version out of review,** set `Canceled` on its submission with `UpdateReviewSubmissionAsync`. The version is then `DEVELOPER_REJECTED`, and needs a new submission.
- **The first version of an app** is there as soon as you add the app, so find it instead of creating it. It can't have `WhatsNew`. It has nothing to copy, so it needs a description, keywords, a support URL, a copyright and screenshots before you submit it. The app itself has to be complete too, with its [category, age rating and privacy policy](#app-information), its content rights through `UpdateAppAsync`, and its [price and availability](#app-pricing-and-availability). Its privacy details have no endpoint, so give those on the App Store Connect website.
- **What you can edit** depends on the state of the version, and `AppVersionState` says what each one allows. The promotional text can change at any time.
- **App Review needs a contact,** and an account if it has to sign in. A version has one set of these details, and an update starts with a copy of the last one. So read them with `GetAppStoreReviewDetailForAppStoreVersionAsync`, then change them with `UpdateAppStoreReviewDetailAsync`. Only a version that has none needs `CreateAppStoreReviewDetailAsync`.
- **To give App Review a file,** such as a demo video, reserve it with `CreateAppStoreReviewAttachmentAsync`, send it with `UploadAssetAsync`, then commit it with `UpdateAppStoreReviewAttachmentAsync` and the checksum from `ComputeSourceFileChecksum`. An app that gives directions uploads its coverage file the same way, through `CreateRoutingAppCoverageAsync`. If a part fails or the reservation expires, do what the [App Asset Library](#app-asset-library) section says.
- **The build needs an answer on export compliance** before you submit it. Give it with `UsesNonExemptEncryption` through `UpdateBuildAsync`, or in the app's `Info.plist` file. Some apps also need documents, which [Export compliance](#export-compliance) explains.
- **To release an update in phases,** call `CreateAppStoreVersionPhasedReleaseAsync` before it goes live. It then reaches people with automatic updates over 7 days. Once it is live, `UpdateAppStoreVersionPhasedReleaseAsync` pauses it with `Paused`, for up to 30 days in total, resumes it with `Active`, and releases it to everyone with `Complete`.
- **To add a language,** call `CreateAppStoreVersionLocalizationAsync`, and add the same language to the [app information](#app-information), or submitting the version fails.

### App information

The name, subtitle, privacy policy, categories and age rating belong to the app, and all its platforms share them. They still go live with a version, so an app on the App Store has two sets while you prepare an update: the live one, and the one for that update. You can edit only the second. This works for a new app and for an update:

```csharp
// 1. Find the app information you can edit.
var appInfos = await client.ListAppInfosForAppAsync(appId);

var appInfo = appInfos.Data.FirstOrDefault(info => info.Attributes?.State
        is AppInfoState.PrepareForSubmission
        or AppInfoState.ReadyForReview
        or AppInfoState.Accepted
        or AppInfoState.DeveloperRejected
        or AppInfoState.Rejected)
    ?? throw new InvalidOperationException("There is none to edit. See below for what to do.");

// 2. Add a language, or change the one that is there. A new app already has its primary language,
//    without a privacy policy. The version needs the same languages.
var localizations = await client.ListLocalizationsForAppInfoAsync(
    appInfo.Id,
    new AppStoreConnectQuery().Filter("locale", "fr-FR"));

if (localizations.Data.Length == 0)
{
    await client.CreateAppInfoLocalizationAsync(new AppInfoLocalizationCreateRequest
    {
        Data = new AppInfoLocalizationCreateRequestData
        {
            Attributes = new AppInfoLocalizationCreateRequestDataAttributes
            {
                Locale = "fr-FR",
                Name = "Forest Explorer",
                Subtitle = "Randonnées et cartes",
                PrivacyPolicyUrl = "https://example.com/fr/privacy"
            },
            Relationships = new AppInfoLocalizationCreateRequestDataRelationships
            {
                AppInfo = RelationshipDeclaration.To("appInfos", appInfo.Id)
            }
        }
    });
}
else
{
    var localizationId = localizations.Data[0].Id;

    await client.UpdateAppInfoLocalizationAsync(localizationId, new AppInfoLocalizationUpdateRequest
    {
        Data = new AppInfoLocalizationUpdateRequestData
        {
            Id = localizationId,
            Attributes = new AppInfoLocalizationUpdateRequestDataAttributes
            {
                Subtitle = "Randonnées et cartes",
                PrivacyPolicyUrl = "https://example.com/fr/privacy"
            }
        }
    });
}

// 3. Choose the categories. ListAppCategoriesAsync has their IDs.
await client.UpdateAppInfoAsync(appInfo.Id, new AppInfoUpdateRequest
{
    Data = new AppInfoUpdateRequestData
    {
        Id = appInfo.Id,
        Relationships = new AppInfoUpdateRequestDataRelationships
        {
            PrimaryCategory = RelationshipDeclaration.To("appCategories", "GAMES"),
            PrimarySubcategoryOne = RelationshipDeclaration.To("appCategories", "GAMES_ROLE_PLAYING")
        }
    }
});

// 4. Change two answers about the age rating, and keep the rest. That is enough once every question has
//    an answer. A new app has none yet, and Apple adds questions over time, so answer the ones that are
//    null in the declaration too, before you submit.
var declaration = await client.GetAgeRatingDeclarationForAppInfoAsync(appInfo.Id);

await client.UpdateAgeRatingDeclarationAsync(declaration.Data.Id, new AgeRatingDeclarationUpdateRequest
{
    Data = new AgeRatingDeclarationUpdateRequestData
    {
        Id = declaration.Data.Id,
        Attributes = new AgeRatingDeclarationUpdateRequestDataAttributes
        {
            UserGeneratedContent = true,
            ViolenceCartoonOrFantasy = AgeRatingDeclarationFrequency.Infrequent
        }
    }
});
```

- **If there is none to edit,** and only one that is `ReadyForDistribution`, [create the next version](#app-store-versions) and edit the app information that comes with it. Otherwise, look at the other one:
  - `InReview`: take the version out of review.
  - `WaitingForReview`: Apple accepts some changes, but doesn't say which. For the rest, take the version out of review.
  - `PendingRelease`: to correct it before people see it, take the approved version out of review on the App Store Connect website, then edit it and submit again. Or release it as it is, and make the change in the next version.
- **The questions about the age rating** are all the attributes of the declaration except the overrides, the Kids age band, the GRAC number and the web page, which are optional.
- **App Store Connect works out the age rating** from your answers, and it can differ by territory. Read it with `ListTerritoryAgeRatingsForAppInfoAsync`, `Include("territory")` and `Limit(200)`. `AgeRatingOverrideV2` raises it.
- **Your own license agreement** applies only in the territories you name, and Apple's standard one in the rest. Create it with `CreateEndUserLicenseAgreementAsync`. You can change it at any time, without a new version, and new territories replace the old ones.
- **To nominate an app for featuring,** tell the App Store editors what is coming with `CreateNominationAsync`, at least three weeks ahead. Set `Submitted` to `false` to keep it as a draft. You can't undo archiving or deleting a nomination.
- **If the app is on Android too,** map the two with `CreateAndroidToIosAppMappingDetailAsync`, so people who move to an iPhone get the iOS app and their data. The app has to use AppMigrationKit, and you have to [set it up with Google](https://developer.apple.com/help/app-store-connect/manage-your-team/set-up-os-data-transfer) too.

### Accessibility declarations

An accessibility declaration says which accessibility features an app supports on one kind of device. The App Store shows it on the app's page, as an Accessibility Nutrition Label. Check the app against [Apple's criteria](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/overview-of-accessibility-nutrition-labels) for each feature first. This writes a declaration for iPhone and publishes it:

```csharp
// 1. Delete a draft that an earlier run or a teammate left, since this writes a new one.
var drafts = await client.ListAccessibilityDeclarationsForAppAsync(appId, new AppStoreConnectQuery()
    .Filter("deviceFamily", "IPHONE")
    .Filter("state", "DRAFT")
    .Limit(200));

await foreach (var draft in client.EnumerateResourcesAsync(drafts))
{
    await client.DeleteAccessibilityDeclarationAsync(draft.Id);
}

// 2. Write the draft. A feature you leave out counts as one the app doesn't support.
var declaration = await client.CreateAccessibilityDeclarationAsync(new AccessibilityDeclarationCreateRequest
{
    Data = new AccessibilityDeclarationCreateRequestData
    {
        Attributes = new AccessibilityDeclarationCreateRequestDataAttributes
        {
            DeviceFamily = DeviceFamily.Iphone,
            SupportsVoiceover = true,
            SupportsLargerText = true,
            SupportsDarkInterface = true
        },
        Relationships = new AccessibilityDeclarationCreateRequestDataRelationships
        {
            App = RelationshipDeclaration.To("apps", appId)
        }
    }
});

// 3. Publish it to everyone on the App Store. You can't take it back, only publish another one.
await client.UpdateAccessibilityDeclarationAsync(declaration.Data.Id, new AccessibilityDeclarationUpdateRequest
{
    Data = new AccessibilityDeclarationUpdateRequestData
    {
        Id = declaration.Data.Id,
        Attributes = new AccessibilityDeclarationUpdateRequestDataAttributes { Publish = true }
    }
});
```

- **People see it** within 24 hours.
- **To correct a published declaration,** run this again with the right features. The new one takes its place. Apple doesn't let you change or delete one that is published.
- **Repeat this for each kind of device.** You can only publish for one that has a version of the app on the App Store. Until then, the draft stays a draft.
- **To change a draft,** send all its features with `UpdateAccessibilityDeclarationAsync`. Apple says that those you leave out go back to `false`.
- **Some features aren't on every device:** Voice Control isn't on Apple TV and Apple Watch, and Larger Text isn't on the Mac.
- **To link to a page with more,** set `AccessibilityUrl` with `UpdateAppAsync`.

### App pricing and availability

A new app needs a price, even when it is free, and a list of the territories it is for. You can't submit its first version without them. After that, you can change both at any time, without a new version.

Any price above zero needs the Paid Apps Agreement, which the Account Holder accepts on the App Store Connect website. This gives a new app one price:

```csharp
// 1. Find the price in the territory that decides the price of the others.
string? pricePointId = null;
var pricePoints = await client.ListPricePointsForAppAsync(
    appId,
    new AppStoreConnectQuery().Filter("territory", "USA").Limit(200));

await foreach (var pricePoint in client.EnumerateResourcesAsync(pricePoints))
{
    if (decimal.Parse(pricePoint.Attributes!.CustomerPrice!, CultureInfo.InvariantCulture) == 4.99m)
    {
        pricePointId = pricePoint.Id;
        break;
    }
}

// 2. Set it. You make up the ID of the price, but it needs the ${...} around it.
await client.CreateAppPriceScheduleAsync(new AppPriceScheduleCreateRequest
{
    Data = new AppPriceScheduleCreateRequestData
    {
        Relationships = new AppPriceScheduleCreateRequestDataRelationships
        {
            App = RelationshipDeclaration.To("apps", appId),
            BaseTerritory = RelationshipDeclaration.To("territories", "USA"),
            ManualPrices = RelationshipDeclarationList.To("appPrices", "${price}")
        }
    },
    Included =
    [
        new AppPriceV2InlineCreate
        {
            Id = "${price}",
            Attributes = new AppPriceV2InlineCreateAttributes(), // Without dates, it applies from now on.
            Relationships = new AppPriceV2InlineCreateRelationships
            {
                AppPricePoint = RelationshipDeclaration.To(
                    "appPricePoints",
                    pricePointId ?? throw new InvalidOperationException("The App Store has no such price."))
            }
        }
    ]
});
```

In every territory you leave out, the App Store works out the price from the base territory, and adjusts it when exchange rates or taxes change. A price you set there yourself is never adjusted. `ListEqualizationsForAppPricePointAsync` shows what the App Store would charge.

**An app that has a price takes more care.** The new schedule replaces the old one, so whatever you leave out is gone, planned changes included. This plans a new price in the base territory, and sends the rest again. Apple allows planned changes once you have accepted the Paid Apps Agreement and submitted the app for review:

```csharp
var today = DateOnly.FromDateTime(DateTime.UtcNow);
var change = today.AddMonths(1); // Any day from tomorrow up to the end of next year.

// 1. Keep the base territory. Another one changes the automatic prices at once, and the prices of
//    in-app purchases that follow the app.
var baseTerritory = await client.GetBaseTerritoryForAppPriceScheduleAsync(appId);

// 2. Read the prices you set yourself, on every page.
var manualPrices = await client.ListManualPricesForAppPriceScheduleAsync(
    appId,
    new AppStoreConnectQuery().Include("appPricePoint", "territory").Limit(200));

var prices = new List<AppPriceV2InlineCreate>();

await foreach (var price in client.EnumerateResourcesAsync(manualPrices))
{
    var start = price.Attributes!.StartDate;
    var end = price.Attributes.EndDate;

    if (end <= today)
    {
        continue; // It no longer applies.
    }

    // 3. In the base territory, the new price takes over on the day of the change.
    if (price.Relationships!["territory"].ToOne()!.Id == baseTerritory.Data.Id)
    {
        if (start >= change)
        {
            continue; // This drops a later change that was planned there.
        }

        end = end < change ? end : change;
    }

    // Apple doesn't document what to send for a price that started in the past. Without a start date,
    // it takes effect immediately, which keeps the price people already pay.
    AddPrice(price.Relationships["appPricePoint"].ToOne()!.Id, start <= today ? null : start, end);
}

// 4. Add the new price. Find its price point as above, in the base territory of the app.
AddPrice(newPricePointId, change, null);

await client.CreateAppPriceScheduleAsync(new AppPriceScheduleCreateRequest
{
    Data = new AppPriceScheduleCreateRequestData
    {
        Relationships = new AppPriceScheduleCreateRequestDataRelationships
        {
            App = RelationshipDeclaration.To("apps", appId),
            BaseTerritory = RelationshipDeclaration.To("territories", baseTerritory.Data.Id),
            ManualPrices = RelationshipDeclarationList.To("appPrices", prices.Select(price => price.Id).ToArray())
        }
    },
    Included = prices.ToArray()
});

void AddPrice(string pricePointId, DateOnly? start, DateOnly? end)
{
    prices.Add(new AppPriceV2InlineCreate
    {
        Id = "${price" + prices.Count + "}",
        Attributes = new AppPriceV2InlineCreateAttributes { StartDate = start, EndDate = end },
        Relationships = new AppPriceV2InlineCreateRelationships
        {
            AppPricePoint = RelationshipDeclaration.To("appPricePoints", pricePointId)
        }
    });
}
```

- **To change the price now** instead, skip every price of the base territory in step 3, and add the new one without dates. That also drops the changes planned there.
- **Don't run this on a day when a price starts or ends.** A new day [starts at a different hour in each territory](https://developer.apple.com/help/app-store-connect/reference/pricing-and-availability/app-store-pricing-and-availability-start-times-by-country-or-region), so a price could change some hours early.

A new app also needs to know where it is available. You do this once for an app, and name every territory, also the ones it isn't for:

```csharp
var territoryIds = new List<string>();
var territories = await client.ListTerritoriesAsync(new AppStoreConnectQuery().Limit(200));

await foreach (var territory in client.EnumerateResourcesAsync(territories))
{
    territoryIds.Add(territory.Id);
}

await client.CreateAppAvailabilityAsync(new AppAvailabilityV2CreateRequest
{
    Data = new AppAvailabilityV2CreateRequestData
    {
        Attributes = new AppAvailabilityV2CreateRequestDataAttributes { AvailableInNewTerritories = true },
        Relationships = new AppAvailabilityV2CreateRequestDataRelationships
        {
            App = RelationshipDeclaration.To("apps", appId),
            TerritoryAvailabilities = RelationshipDeclarationList.To(
                "territoryAvailabilities",
                territoryIds.Select(id => "${" + id + "}").ToArray())
        }
    },
    Included = territoryIds.Select(id => new TerritoryAvailabilityInlineCreate
    {
        Id = "${" + id + "}",
        Attributes = new TerritoryAvailabilityInlineCreateAttributes { Available = id != "CHN" },
        Relationships = new TerritoryAvailabilityInlineCreateRelationships
        {
            Territory = RelationshipDeclaration.To("territories", id)
        }
    }).ToArray()
});
```

- **Apple doesn't document what happens to a territory you leave out,** but has been seen refusing the request. It has also been seen refusing a second availability for the same app.
- **To change an app that has an availability,** find it with `GetAvailabilityForAppAsync`, and its territories with `ListTerritoryAvailabilitiesForAppAvailabilityAsync`, `Include("territory")` and `Limit(200)`, since one page doesn't hold them all by default. Then call `UpdateTerritoryAvailabilityAsync` for each one that changes. Only the App Store Connect website can change `AvailableInNewTerritories`.
- **To offer a pre-order,** set `Available` and `PreOrderEnabled` to `true`, with a `ReleaseDate`, in the territories where the app has never been out. The date can be 2 to 180 days ahead, or up to 365 when the app is already out somewhere else. The pre-order of a new app starts when you release its approved version, which only the website can do. In an app that is already out, it starts immediately.
- **A pre-order ends** by itself on its release date, or as soon as you call `CreateEndAppAvailabilityPreOrderAsync`. Both release the app, and charge everyone who ordered it if it isn't free. If its price changed in the meantime, they pay the lower of the price they ordered at and the price on the release date.
- **Withdrawing a pre-order** means the people who ordered don't get the app, and aren't charged, unless you offer it again before the release date. Apple describes this for its website, and doesn't say which attribute does it in the API. So expect it both when you set `Available` to `false` and when you set `PreOrderEnabled` to `false`. After the release date, you can't offer a pre-order there again.
- **If people can't get the app somewhere,** the `ContentStatuses` of that territory say why.

### Signing an app

To sign an app, a build machine needs a certificate with its private key, and a provisioning profile that ties the app to the certificate. This makes both for the App Store, on any operating system, and starts from nothing. When you run it again, it keeps everything that still works:

```csharp
var identifier = "com.example.trails";
var password = Environment.GetEnvironmentVariable("SIGNING_PASSWORD"); // For the files with the private key.

if (string.IsNullOrWhiteSpace(password)) // A build system can turn a missing secret into an empty string.
{
    throw new InvalidOperationException("Set SIGNING_PASSWORD to a long random password.");
}

// 1. Find the bundle ID. The filter also finds longer ones, such as com.example.trails.widget, and the same
//    identifier can be there a second time for the Mac.
string? bundleIdId = null;
var bundleIds = await client.ListBundleIdsAsync(
    new AppStoreConnectQuery().Filter("identifier", identifier).Limit(200));

await foreach (var bundleId in client.EnumerateResourcesAsync(bundleIds))
{
    if (string.Equals(bundleId.Attributes?.Identifier, identifier, StringComparison.OrdinalIgnoreCase)
        && bundleId.Attributes?.Platform != BundleIdPlatform.MacOs)
    {
        bundleIdId = bundleId.Id;
        break;
    }
}

// 2. If there is none, register it.
if (bundleIdId is null)
{
    var created = await client.CreateBundleIdAsync(new BundleIdCreateRequest
    {
        Data = new BundleIdCreateRequestData
        {
            Attributes = new BundleIdCreateRequestDataAttributes
            {
                Name = "Trails",
                Platform = BundleIdPlatform.Ios,
                Identifier = identifier
            }
        }
    });

    bundleIdId = created.Data.Id;
}

// 3. Turn on what the app uses, here Sign in with Apple. Do it before you make a profile, since it makes
//    every profile of the bundle ID invalid. Don't set a limit here. Apple has been seen refusing it.
var isOn = false;
var capabilities = await client.ListCapabilitiesForBundleIdAsync(bundleIdId);

await foreach (var capability in client.EnumerateResourcesAsync(capabilities))
{
    isOn |= capability.Attributes?.CapabilityType == CapabilityType.AppleIdAuth;
}

if (!isOn)
{
    await client.CreateBundleIdCapabilityAsync(new BundleIdCapabilityCreateRequest
    {
        Data = new BundleIdCapabilityCreateRequestData
        {
            Attributes = new BundleIdCapabilityCreateRequestDataAttributes
            {
                CapabilityType = CapabilityType.AppleIdAuth,
                Settings =
                [
                    new CapabilitySetting
                    {
                        Key = CapabilitySettingKey.AppleIdAuthAppConsent,
                        Options = [new CapabilityOption { Key = CapabilityOptionKey.PrimaryAppConsent, Enabled = true }]
                    }
                ]
            },
            Relationships = new BundleIdCapabilityCreateRequestDataRelationships
            {
                BundleId = RelationshipDeclaration.To("bundleIds", bundleIdId)
            }
        }
    });
}

// 4. Make the private key once, and save it before you ask for the certificate, which is useless without it.
using var key = RSA.Create(2048);

if (File.Exists("distribution.pem"))
{
    key.ImportFromEncryptedPem(await File.ReadAllTextAsync("distribution.pem"), password);
}
else if (File.Exists("distribution.p12"))
{
    // It may be the last copy of the old key, and step 7 would replace it.
    throw new InvalidOperationException("distribution.pem is missing. Restore it, then run this again.");
}
else
{
    await File.WriteAllTextAsync("distribution.pem", key.ExportEncryptedPkcs8PrivateKeyPem(
        password,
        new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, 100_000)));
}

// 5. Look for a certificate of this key. A team can have only a few, so don't make one on every run.
Certificate? certificate = null;
var certificates = await client.ListCertificatesAsync(
    new AppStoreConnectQuery().Filter("certificateType", "DISTRIBUTION").Limit(200));

await foreach (var candidate in client.EnumerateResourcesAsync(certificates))
{
    using var content = ReadCertificate(candidate);

    if (content.NotAfter > DateTime.Now
        && content.PublicKey.ExportSubjectPublicKeyInfo().SequenceEqual(key.ExportSubjectPublicKeyInfo()))
    {
        certificate = candidate;
        break;
    }
}

// 6. If there is none, ask for it. Only the signing request goes to Apple, and the private key stays here.
if (certificate is null)
{
    var signingRequest = new CertificateRequest(
        "CN=Trails build machine", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

    var created = await client.CreateCertificateAsync(new CertificateCreateRequest
    {
        Data = new CertificateCreateRequestData
        {
            Attributes = new CertificateCreateRequestDataAttributes
            {
                CertificateType = CertificateType.Distribution,
                CsrContent = signingRequest.CreateSigningRequestPem()
            }
        }
    });

    certificate = created.Data;
}

// 7. Save the certificate with its private key. Keep the default format, since a Mac may refuse a newer one.
using var publicCertificate = ReadCertificate(certificate);
using var signingCertificate = publicCertificate.CopyWithPrivateKey(key);
await File.WriteAllBytesAsync("distribution.p12", signingCertificate.Export(X509ContentType.Pkcs12, password));

// 8. Look for the profile. One that no longer works has to go first, since its name is taken. The name has
//    the certificate in it, so someone with another certificate doesn't replace your profile.
var profileName = $"{identifier} App Store {certificate.Id}";
Profile? profile = null;
var profiles = await client.ListProfilesAsync(
    new AppStoreConnectQuery().Filter("name", profileName).Limit(200));

await foreach (var candidate in client.EnumerateResourcesAsync(profiles))
{
    if (candidate.Attributes?.Name != profileName)
    {
        continue; // The filter also matches a part of a name.
    }

    if (candidate.Attributes.ProfileState != ProfileState.Active
        || candidate.Attributes.ExpirationDate <= DateTimeOffset.UtcNow)
    {
        await client.DeleteProfileAsync(candidate.Id);
    }
    else
    {
        profile = candidate;
    }
}

// 9. If there is none, create it. Then save it.
if (profile is null)
{
    var created = await client.CreateProfileAsync(new ProfileCreateRequest
    {
        Data = new ProfileCreateRequestData
        {
            Attributes = new ProfileCreateRequestDataAttributes
            {
                Name = profileName,
                ProfileType = ProfileType.IosAppStore
            },
            Relationships = new ProfileCreateRequestDataRelationships
            {
                BundleId = RelationshipDeclaration.To("bundleIds", bundleIdId),
                Certificates = RelationshipDeclarationList.To("certificates", certificate.Id)
            }
        }
    });

    profile = created.Data;
}

await File.WriteAllBytesAsync(
    "Trails.mobileprovision",
    Convert.FromBase64String(profile.Attributes!.ProfileContent!));

// Apple sends the bytes of a .cer file, as Base64.
static X509Certificate2 ReadCertificate(Certificate certificate)
{
    return X509Certificate2.CreateFromPem(
        $"-----BEGIN CERTIFICATE-----\n{certificate.Attributes!.CertificateContent}\n-----END CERTIFICATE-----");
}
```

- **Run this in one place, and keep `distribution.pem` there.** Give the build machine `distribution.p12`, its password and the profile. A machine that starts empty would make another key and certificate on every run, until Apple refuses.
- **Whoever has one of these two files and the password can sign as your team.** Use a long random password and a folder that only you can read, and keep both files out of git.
- **If you lose `distribution.pem`,** the `.p12` file has the same key. `openssl pkcs12 -in distribution.p12 -nocerts -out distribution.pem` gets it out. Add `-legacy` only if OpenSSL 3 says `unsupported`. Use the same password for the new file.
- **If Apple refuses the certificate,** the team may have as many of this kind as it can. Ask whoever made one for its `.p12` file, and get the key out of it as above. Don't revoke one before you know who signs with it.
- **`DeleteCertificateAsync` revokes a certificate for everyone, and you can't undo that.** Apps on the App Store keep working, but nobody can upload a build that is signed with it. For other kinds it is worse: people can't install apps with a revoked Developer ID, Apple Pay payments fail, and Wallet passes stop working properly.
- **Use a team key.** Apple doesn't let an individual key use the endpoints in this section.
- **Most capabilities have no settings.** Only iCloud, Data Protection and Sign in with Apple do, and `CapabilitySettingKey` says which options each one has. The API can't choose app groups, iCloud containers or merchant IDs, so do that on Apple's website.
- **To run the app on a device before it is on the App Store,** register the device with `CreateDeviceAsync`, and create an ad hoc or development profile with it in `Devices`. A team can register 100 of each kind in a membership year. One that you disable still counts, and the API can't remove any. A device's name and UDID can lead to a person, so treat them as personal data.
- **Some changes make provisioning profiles invalid:** a capability you turn on, change or turn off, a device you disable, and a certificate you revoke. Run this again to make new ones.
- **Apple Pay and Wallet have certificates of their own.** They belong to a merchant ID or a pass type ID, which you create first with `CreateMerchantIdAsync` or `CreatePassTypeIdAsync`, and then set in the `Relationships` of the certificate. A Payment Processing certificate needs an elliptic curve key on P-256. A merchant ID can have several and uses one, which `UpdateCertificateAsync` chooses.

### Uploading a build

This uploads an `.ipa` file, on any operating system, and waits for App Store Connect to process it. When you run it again, it doesn't upload a build twice:

```csharp
var path = "Trails.ipa";
var version = "1.4.0"; // The CFBundleShortVersionString of the build.
var buildNumber = "57"; // Its CFBundleVersion.

// 1. Look for an earlier upload of this build. One that failed doesn't count, since the next can have the same number.
string? uploadId = null;
var uploads = await client.ListBuildUploadsForAppAsync(appId, new AppStoreConnectQuery()
    .Filter("cfBundleShortVersionString", version)
    .Filter("cfBundleVersion", buildNumber)
    .Filter("platform", "IOS")
    .Limit(200));

await foreach (var upload in client.EnumerateResourcesAsync(uploads))
{
    switch (upload.Attributes?.State?.State)
    {
        case BuildUploadState.Processing or BuildUploadState.Complete:
            uploadId = upload.Id;
            break;

        case BuildUploadState.AwaitingUpload:
            // An earlier run stopped halfway, so start over.
            await client.DeleteBuildUploadAsync(upload.Id);
            break;
    }
}

// 2. If there is none, reserve the file, send it and commit it.
if (uploadId is null)
{
    var created = await client.CreateBuildUploadAsync(new BuildUploadCreateRequest
    {
        Data = new BuildUploadCreateRequestData
        {
            Attributes = new BuildUploadCreateRequestDataAttributes
            {
                CfBundleShortVersionString = version,
                CfBundleVersion = buildNumber,
                Platform = Platform.Ios
            },
            Relationships = new BuildUploadCreateRequestDataRelationships
            {
                App = RelationshipDeclaration.To("apps", appId)
            }
        }
    });

    uploadId = created.Data.Id;

    await using var file = File.OpenRead(path);

    var reserved = await client.CreateBuildUploadFileAsync(new BuildUploadFileCreateRequest
    {
        Data = new BuildUploadFileCreateRequestData
        {
            Attributes = new BuildUploadFileCreateRequestDataAttributes
            {
                AssetType = BuildUploadFileAssetType.Asset,
                FileName = Path.GetFileName(path),
                FileSize = file.Length,
                Uti = BuildUploadFileUti.Ipa
            },
            Relationships = new BuildUploadFileCreateRequestDataRelationships
            {
                BuildUpload = RelationshipDeclaration.To("buildUploads", uploadId)
            }
        }
    });

    await client.UploadFileAsync(reserved.Data.Attributes!.UploadOperations!, file);

    await client.UpdateBuildUploadFileAsync(reserved.Data.Id, new BuildUploadFileUpdateRequest
    {
        Data = new BuildUploadFileUpdateRequestData
        {
            Id = reserved.Data.Id,
            Attributes = new BuildUploadFileUpdateRequestDataAttributes { Uploaded = true }
        }
    });
}

// 3. Wait for App Store Connect to process the build.
var includeBuild = new AppStoreConnectQuery().Include("build");
var result = await client.GetBuildUploadAsync(uploadId, includeBuild);

while (result.Data.Attributes?.State?.State is BuildUploadState.AwaitingUpload or BuildUploadState.Processing)
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    result = await client.GetBuildUploadAsync(uploadId, includeBuild);
}

var state = result.Data.Attributes?.State;

if (state?.State is not BuildUploadState.Complete)
{
    var errors = state?.Errors?.Select(error => $"{error.Code}: {error.Description}") ?? [];
    throw new InvalidOperationException($"The upload is {state?.State}. {string.Join(" ", errors)}");
}

var buildId = result.Data.Relationships!["build"].ToOne()!.Id;
```

Next, answer the build's [export compliance](#export-compliance), and hand it to [testers](#inviting-external-testers) or attach it to an [App Store version](#app-store-versions).

- **Run it once at a time for a build,** because it deletes an upload of that build that isn't finished. If a run stops right after it commits the file, the next one might upload the build again.
- **If the build fails,** solve all the errors, and run this again. The number can stay the same.
- **If sending the file fails,** running this again starts over. To carry on instead, call `UploadFileAsync` with the operations that didn't go through, before you commit the file. Pass them one at a time to know which those are.
- **For a Mac app,** upload a `.pkg` file, with `Platform.MacOs`, `BuildUploadFileUti.Pkg` and `MAC_OS` in the filter.
- **An app can be** up to 4 GB for iOS, tvOS and visionOS, and 200 GB for macOS, [uncompressed](https://developer.apple.com/help/app-store-connect/reference/app-uploads/maximum-build-file-sizes). `UploadFileAsync` doesn't hold the file in memory.
- **If a build is `Processing` for more than 24 hours,** contact Apple.

### Export compliance

Every build needs an answer about encryption before you submit it to App Review or for external testing. What Apple asks for depends on the encryption the app uses:

| The app uses | Apple needs |
|---|---|
| None, or only the encryption in Apple's operating systems, such as HTTPS through `URLSession` | No documents. Set `UsesNonExemptEncryption` to `false` with `UpdateBuildAsync`, or `ITSAppUsesNonExemptEncryption` to `NO` in `Info.plist` to answer for every build. |
| A standard algorithm that isn't part of the operating system, and the app isn't on the App Store in France | No documents, so the same answer: `false`, or `NO` |
| A standard algorithm that isn't part of the operating system, and the app is on the App Store in France | A French encryption declaration, and `true` with an approved declaration |
| A proprietary algorithm | A US CCATS, also the French declaration if the app is on the App Store in France, and `true` with an approved declaration |

Encryption that needs no documents counts as [exempt](https://developer.apple.com/help/app-store-connect/manage-app-information/determine-and-upload-app-encryption-documentation), which is why the answer is `NO`. Apple adds that an app with exempt encryption might have to send the US government a self-classification report at the end of the year.

If an app needs a document, declare its encryption once and upload the file. Write the app's description and set its [availability](#app-pricing-and-availability) first, since Apple needs both to judge it:

```csharp
var declaration = await client.CreateAppEncryptionDeclarationAsync(new AppEncryptionDeclarationCreateRequest
{
    Data = new AppEncryptionDeclarationCreateRequestData
    {
        Attributes = new AppEncryptionDeclarationCreateRequestDataAttributes
        {
            AppDescription = "Maps for hikers, with encrypted messages between friends.",
            ContainsProprietaryCryptography = true,
            ContainsThirdPartyCryptography = false,
            AvailableOnFrenchStore = false // Has to match the app's availability in France.
        },
        Relationships = new AppEncryptionDeclarationCreateRequestDataRelationships
        {
            App = RelationshipDeclaration.To("apps", appId)
        }
    }
});

var file = await File.ReadAllBytesAsync("ccats.pdf");

var document = await client.CreateAppEncryptionDeclarationDocumentAsync(new AppEncryptionDeclarationDocumentCreateRequest
{
    Data = new AppEncryptionDeclarationDocumentCreateRequestData
    {
        Attributes = new AppEncryptionDeclarationDocumentCreateRequestDataAttributes
        {
            FileName = "ccats.pdf",
            FileSize = file.Length
        },
        Relationships = new AppEncryptionDeclarationDocumentCreateRequestDataRelationships
        {
            AppEncryptionDeclaration = RelationshipDeclaration.To("appEncryptionDeclarations", declaration.Data.Id)
        }
    }
});

await client.UploadAssetAsync(document.Data.Attributes!.UploadOperations!, file);

document = await client.UpdateAppEncryptionDeclarationDocumentAsync(document.Data.Id, new AppEncryptionDeclarationDocumentUpdateRequest
{
    Data = new AppEncryptionDeclarationDocumentUpdateRequestData
    {
        Id = document.Data.Id,
        Attributes = new AppEncryptionDeclarationDocumentUpdateRequestDataAttributes
        {
            SourceFileChecksum = AppStoreConnectAPIClient.ComputeSourceFileChecksum(file),
            Uploaded = true
        }
    }
});

// Wait for App Store Connect to process the file, which can take a few minutes.
while (document.Data.Attributes!.AssetDeliveryState?.State is AppMediaAssetStateState.UploadComplete)
{
    await Task.Delay(TimeSpan.FromSeconds(5));
    document = await client.GetAppEncryptionDeclarationDocumentAsync(document.Data.Id);
}

if (document.Data.Attributes.AssetDeliveryState?.State is not AppMediaAssetStateState.Complete)
{
    // The API can't delete the document. Fix the file, and start again with a new declaration.
    var state = document.Data.Attributes.AssetDeliveryState;
    var reasons = state?.Errors?.Select(error => $"{error.Code}: {error.Description}") ?? [];
    throw new InvalidOperationException($"The document is {state?.State}. {string.Join(" ", reasons)}");
}
```

Apple expects to review it in about two business days. Keep the ID of the declaration until then. An app can have older ones that are approved too, so read the one you created, and attach it to the build before you submit that build:

```csharp
var declaration = await client.GetAppEncryptionDeclarationAsync(declarationId);

if (declaration.Data.Attributes?.AppEncryptionDeclarationState is not AppEncryptionDeclarationState.Approved)
{
    throw new InvalidOperationException(
        $"The declaration is {declaration.Data.Attributes?.AppEncryptionDeclarationState}.");
}

// Apple doesn't document it, but has been seen refusing an answer for a build that already has one,
// even the same one. So send it only if it is missing.
var build = await client.GetBuildAsync(buildId);
var answer = build.Data.Attributes?.UsesNonExemptEncryption;

if (answer is false)
{
    throw new InvalidOperationException("The build says that it needs no documents. Upload it again with the right answer.");
}

await client.UpdateBuildAsync(buildId, new BuildUpdateRequest
{
    Data = new BuildUpdateRequestData
    {
        Id = buildId,
        Attributes = answer is null ? new BuildUpdateRequestDataAttributes { UsesNonExemptEncryption = true } : null,
        Relationships = new BuildUpdateRequestDataRelationships
        {
            AppEncryptionDeclaration = RelationshipDeclaration.To("appEncryptionDeclarations", declarationId)
        }
    }
});
```

- **For an update,** attach the same declaration to the new build, as long as the app's encryption hasn't changed. Or put its `CodeValue` in `Info.plist` as `ITSEncryptionExportComplianceCode`, with `ITSAppUsesNonExemptEncryption` set to `YES`, and later builds are answered for.
- **If a build has the wrong answer,** you probably have to upload it again, because of the same refusal.
- **If a version is `WaitingForExportCompliance`,** Apple is still reviewing the document of its build.
- **The API can't change or delete a declaration,** so if Apple rejects one, or it expires, create another.
- **A declaration has one document.** Apple doesn't say how to send both when an app needs the CCATS and the French declaration.

### Inviting external testers

People outside your team can test a build in TestFlight once App Review has approved it. This goes from the test information to the review, and carries on where it stopped when you run it again. The build has to be processed, with its [export compliance](#export-compliance) answered.

```csharp
// 1. Write what testers read about the app. Every language needs a description before the review.
string? localizationId = null;
var localizations = await client.ListBetaAppLocalizationsForAppAsync(appId, new AppStoreConnectQuery().Limit(200));

await foreach (var localization in client.EnumerateResourcesAsync(localizations))
{
    if (localization.Attributes?.Locale == "en-US")
    {
        localizationId = localization.Id;
    }
    else if (string.IsNullOrEmpty(localization.Attributes?.Description))
    {
        throw new InvalidOperationException($"{localization.Attributes?.Locale} has no description.");
    }
}

if (localizationId is null)
{
    await client.CreateBetaAppLocalizationAsync(new BetaAppLocalizationCreateRequest
    {
        Data = new BetaAppLocalizationCreateRequestData
        {
            Attributes = new BetaAppLocalizationCreateRequestDataAttributes
            {
                Locale = "en-US",
                Description = "Plan a hike with friends. Try the new maps in this beta.",
                FeedbackEmail = "beta@example.com"
            },
            Relationships = new BetaAppLocalizationCreateRequestDataRelationships
            {
                App = RelationshipDeclaration.To("apps", appId)
            }
        }
    });
}
else
{
    await client.UpdateBetaAppLocalizationAsync(localizationId, new BetaAppLocalizationUpdateRequest
    {
        Data = new BetaAppLocalizationUpdateRequestData
        {
            Id = localizationId,
            Attributes = new BetaAppLocalizationUpdateRequestDataAttributes
            {
                Description = "Plan a hike with friends. Try the new maps in this beta.",
                FeedbackEmail = "beta@example.com"
            }
        }
    });
}

// 2. Tell App Review who to contact, and how to sign in if the app needs an account.
var reviewDetail = await client.GetBetaAppReviewDetailForAppAsync(appId);

await client.UpdateBetaAppReviewDetailAsync(reviewDetail.Data.Id, new BetaAppReviewDetailUpdateRequest
{
    Data = new BetaAppReviewDetailUpdateRequestData
    {
        Id = reviewDetail.Data.Id,
        Attributes = new BetaAppReviewDetailUpdateRequestDataAttributes
        {
            ContactFirstName = "Anne",
            ContactLastName = "Johnson",
            ContactPhone = "+1 555 0100",
            ContactEmail = "anne@example.com",
            DemoAccountRequired = false
        }
    }
});

// 3. Find the external group by its name, or create it.
string? groupId = null;
var groups = await client.ListBetaGroupsForAppAsync(appId, new AppStoreConnectQuery().Limit(200));

await foreach (var group in client.EnumerateResourcesAsync(groups))
{
    if (group.Attributes is not { Name: "Hikers", IsInternalGroup: not true })
    {
        continue;
    }

    if (groupId is not null)
    {
        throw new InvalidOperationException("Two groups are called Hikers. Use the ID of the one you mean.");
    }

    groupId = group.Id;
}

if (groupId is null)
{
    var created = await client.CreateBetaGroupAsync(new BetaGroupCreateRequest
    {
        Data = new BetaGroupCreateRequestData
        {
            Attributes = new BetaGroupCreateRequestDataAttributes { Name = "Hikers", FeedbackEnabled = true },
            Relationships = new BetaGroupCreateRequestDataRelationships
            {
                App = RelationshipDeclaration.To("apps", appId)
            }
        }
    });

    groupId = created.Data.Id;
}

// 4. Submit the build for review, unless that happened before.
var detail = await client.GetBetaDetailForBuildAsync(buildId);
var state = detail.Data.Attributes?.ExternalBuildState;

switch (state)
{
    case ExternalBetaState.ReadyForBetaSubmission:
        // Notify the testers by itself once the build is approved.
        await client.UpdateBuildBetaDetailAsync(detail.Data.Id, new BuildBetaDetailUpdateRequest
        {
            Data = new BuildBetaDetailUpdateRequestData
            {
                Id = detail.Data.Id,
                Attributes = new BuildBetaDetailUpdateRequestDataAttributes { AutoNotifyEnabled = true }
            }
        });

        await client.CreateBetaAppReviewSubmissionAsync(new BetaAppReviewSubmissionCreateRequest
        {
            Data = new BetaAppReviewSubmissionCreateRequestData
            {
                Relationships = new BetaAppReviewSubmissionCreateRequestDataRelationships
                {
                    Build = RelationshipDeclaration.To("builds", buildId)
                }
            }
        });
        break;

    case ExternalBetaState.WaitingForBetaReview or ExternalBetaState.InBetaReview
        or ExternalBetaState.BetaApproved or ExternalBetaState.ReadyForBetaTesting or ExternalBetaState.InBetaTesting:
        break;

    case ExternalBetaState.BetaRejected:
        throw new InvalidOperationException("App Review rejected this build. Upload another one.");

    default:
        throw new InvalidOperationException($"The build can't be submitted while it is {state}.");
}

// 5. Give the group the build.
var hasBuild = false;
var groupBuilds = await client.ListBuildIdsForBetaGroupAsync(groupId, new AppStoreConnectQuery().Limit(200));

await foreach (var build in client.EnumerateResourcesAsync(groupBuilds))
{
    hasBuild |= build.Id == buildId;
}

if (!hasBuild)
{
    await client.AddBuildsToBetaGroupAsync(groupId, [buildId]);
}

// 6. Invite a tester. Someone who tests the app already has an ID in it, so look that up first.
var email = "hiker@example.com";
var inGroup = await client.ListBetaTestersAsync(
    new AppStoreConnectQuery().Filter("email", email).Filter("betaGroups", groupId).Limit(200));

if (inGroup.Data.Length == 0)
{
    var inApp = await client.ListBetaTestersAsync(
        new AppStoreConnectQuery().Filter("email", email).Filter("apps", appId).Limit(200));

    if (inApp.Data.Length > 0)
    {
        await client.AddBetaTestersToBetaGroupAsync(groupId, inApp.Data.Select(tester => tester.Id).ToArray());
    }
    else
    {
        await client.CreateBetaTesterAsync(new BetaTesterCreateRequest
        {
            Data = new BetaTesterCreateRequestData
            {
                Attributes = new BetaTesterCreateRequestDataAttributes { Email = email },
                Relationships = new BetaTesterCreateRequestDataRelationships
                {
                    BetaGroups = RelationshipDeclarationList.To("betaGroups", groupId)
                }
            }
        });
    }
}
```

Follow the review with `GetBetaDetailForBuildAsync`. Once the build is approved, TestFlight invites its testers by itself if `AutoNotifyEnabled` is on, as step 4 sets it. If it is off and the build isn't in testing yet, start with `CreateBuildBetaNotificationAsync`, which notifies every tester. Once it is in testing, invite a tester you add with `CreateBetaTesterInvitationAsync`.

- **If App Review rejects the build,** it can't be used in TestFlight any more, whether the build or the test information was the reason. App Store Connect shows why. Fix it, upload another build, and run this again with that one.
- **A review can be quick for a later build** of a version that was approved before. You can submit six builds in 24 hours, and one build of each version can be in review at a time.
- **To choose when testers hear about a build,** leave `AutoNotifyEnabled` off, and call `CreateBuildBetaNotificationAsync` once it is approved. That notifies every tester of the build, and you can't take it back, so don't use it for one tester.
- **To invite people with a link,** set `PublicLinkEnabled` on the group with `UpdateBetaGroupAsync`, and share its `PublicLink`. Anyone who gets the link can join, so set `PublicLinkLimitEnabled` and `PublicLinkLimit` too.
- **To remove a tester,** use `RemoveBetaTestersFromBetaGroupAsync` for one group, or `RemoveAppsFromBetaTesterAsync` for everything they test of an app. They keep a build they installed until it expires.
- **An app can have** 10,000 external testers. It needs an internal group before its first external one.

### TestFlight feedback and metrics

Testers send feedback from TestFlight, about a crash or with screenshots. This reads the crashes of an app, the latest first, with the log of each:

```csharp
var crashes = await client.ListBetaFeedbackCrashSubmissionsForAppAsync(
    appId, new AppStoreConnectQuery().Sort("-createdDate").Limit(200));

await foreach (var crash in client.EnumerateResourcesAsync(crashes))
{
    Console.WriteLine($"{crash.Attributes?.CreatedDate} {crash.Attributes?.DeviceModel}: {crash.Attributes?.Comment}");

    try
    {
        var log = await client.GetCrashLogForBetaFeedbackCrashSubmissionAsync(crash.Id);
        Console.WriteLine(log.Data.Attributes?.LogText);
    }
    catch (APIException exception) when (exception.HttpStatusCode == 404)
    {
        Console.WriteLine("This crash has no log.");
    }
}
```

- **Some crashes have no log.** App Store Connect Help says that logs can be downloaded for 120 days, and that there is none when the crash left the app unresponsive.
- **Feedback is personal data.** It has a tester's email address, comment and device, the logs describe that device, and a screenshot shows whatever was on the screen. `ListBetaFeedbackScreenshotSubmissionsForAppAsync` returns the URLs of the images, which expire.
- **No endpoint brings back feedback you delete.** The tester stays in TestFlight.
- **To count what testers do,** use `ListBetaTesterUsageMetricsForAppAsync`. Apple requires `groupBy` or a tester, so pass `new AppStoreConnectQuery().Parameter("groupBy", "betaTesters")`, or `Filter("betaTesters", testerId)`. There are metrics for a group, a tester, a build and a public link too.
- **To limit who can join through a public link,** give its group recruitment criteria with `CreateBetaRecruitmentCriterionAsync`. `ListBetaRecruitmentCriterionOptionsAsync` has the devices and versions to choose from. If you delete the criteria, expect that anyone who has the link can join.

### Sandbox testers

A sandbox tester is an Apple Account that buys without paying, in a build you signed for development or one from TestFlight. This prepares one for a new test of a subscription:

```csharp
// 1. Find the account by its email address. The endpoint has no filter for it.
string? sandboxTesterId = null;
var sandboxTesters = await client.ListSandboxTestersAsync(new AppStoreConnectQuery().Limit(200));

await foreach (var sandboxTester in client.EnumerateResourcesAsync(sandboxTesters))
{
    if (string.Equals(sandboxTester.Attributes?.AcAccountName, "hiker@example.com", StringComparison.OrdinalIgnoreCase))
    {
        sandboxTesterId = sandboxTester.Id;
        break;
    }
}

if (sandboxTesterId is null)
{
    throw new InvalidOperationException("Create the account on the App Store Connect website first. The API can't.");
}

// 2. Buy in Canada, and renew a monthly subscription every three minutes.
await client.UpdateSandboxTesterAsync(sandboxTesterId, new SandboxTesterV2UpdateRequest
{
    Data = new SandboxTesterV2UpdateRequestData
    {
        Id = sandboxTesterId,
        Attributes = new SandboxTesterV2UpdateRequestDataAttributes
        {
            Territory = TerritoryCode.Can,
            SubscriptionRenewalRate = SandboxTesterSubscriptionRenewalRate.MonthlyRenewalEveryThreeMinutes,
            InterruptPurchases = false
        }
    }
});

// 3. Delete every purchase the account made, in all your apps. You can't undo this.
await client.CreateSandboxTestersClearPurchaseHistoryRequestAsync(new SandboxTestersClearPurchaseHistoryRequestV2CreateRequest
{
    Data = new SandboxTestersClearPurchaseHistoryRequestV2CreateRequestData
    {
        Relationships = new SandboxTestersClearPurchaseHistoryRequestV2CreateRequestDataRelationships
        {
            SandboxTesters = RelationshipDeclarationList.To("sandboxTesters", sandboxTesterId)
        }
    }
});
```

- **Clearing the purchases takes a while** for an account with many of them. Nothing in the API says when it is done. Sign out of the account on the device and in again, which clears what the device remembers, then check in the app before you start a test. Your customers aren't affected.
- **After the territory changes,** the tester has to sign in again on the device. An account in a Sandbox Test Family has to leave it first.
- **Interrupted purchases** go on until you turn them off, or the tester agrees to the terms on the device.
- **These aren't your TestFlight testers.** Those are `BetaTester` resources, as [above](#inviting-external-testers).

### Background assets

A background asset is a pack of files that Apple hosts and your app downloads apart from its build. App Store Connect calls it an asset pack. You make one with Apple's packaging tool, `xcrun ba-package`, which [App Store Connect Help](https://developer.apple.com/help/app-store-connect/manage-asset-packs/overview-of-apple-hosted-asset-packs) introduces. This uploads it as a new version, and waits for App Store Connect to process it:

```csharp
var path = "Tutorial.aar";
var assetPackIdentifier = "Tutorial"; // The assetPackID in the manifest you packaged it with.

await using var file = File.OpenRead(path);

// 1. Find the asset pack, or create it the first time.
string? backgroundAssetId = null;
var backgroundAssets = await client.ListBackgroundAssetsForAppAsync(appId, new AppStoreConnectQuery()
    .Filter("assetPackIdentifier", assetPackIdentifier)
    .Limit(200));

await foreach (var backgroundAsset in client.EnumerateResourcesAsync(backgroundAssets))
{
    if (backgroundAsset.Attributes?.AssetPackIdentifier != assetPackIdentifier)
    {
        continue;
    }

    if (backgroundAsset.Attributes.Archived is true)
    {
        throw new InvalidOperationException("The asset pack is archived, and its ID can't be used again.");
    }

    backgroundAssetId = backgroundAsset.Id;
    break;
}

if (backgroundAssetId is null)
{
    var created = await client.CreateBackgroundAssetAsync(new BackgroundAssetCreateRequest
    {
        Data = new BackgroundAssetCreateRequestData
        {
            Attributes = new BackgroundAssetCreateRequestDataAttributes { AssetPackIdentifier = assetPackIdentifier },
            Relationships = new BackgroundAssetCreateRequestDataRelationships
            {
                App = RelationshipDeclaration.To("apps", appId)
            }
        }
    });

    backgroundAssetId = created.Data.Id;
}

// 2. Create its next version, which App Store Connect numbers.
var version = await client.CreateBackgroundAssetVersionAsync(new BackgroundAssetVersionCreateRequest
{
    Data = new BackgroundAssetVersionCreateRequestData
    {
        Relationships = new BackgroundAssetVersionCreateRequestDataRelationships
        {
            BackgroundAsset = RelationshipDeclaration.To("backgroundAssets", backgroundAssetId)
        }
    }
});

// 3. Reserve the file, send it and commit it.
var reserved = await client.CreateBackgroundAssetUploadFileAsync(new BackgroundAssetUploadFileCreateRequest
{
    Data = new BackgroundAssetUploadFileCreateRequestData
    {
        Attributes = new BackgroundAssetUploadFileCreateRequestDataAttributes
        {
            AssetType = BackgroundAssetUploadFileAssetType.Asset,
            FileName = Path.GetFileName(path),
            FileSize = file.Length
        },
        Relationships = new BackgroundAssetUploadFileCreateRequestDataRelationships
        {
            BackgroundAssetVersion = RelationshipDeclaration.To("backgroundAssetVersions", version.Data.Id)
        }
    }
});

await client.UploadFileAsync(reserved.Data.Attributes!.UploadOperations!, file);

await client.UpdateBackgroundAssetUploadFileAsync(reserved.Data.Id, new BackgroundAssetUploadFileUpdateRequest
{
    Data = new BackgroundAssetUploadFileUpdateRequestData
    {
        Id = reserved.Data.Id,
        Attributes = new BackgroundAssetUploadFileUpdateRequestDataAttributes { Uploaded = true }
    }
});

// 4. Wait for App Store Connect to process the version.
do
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    version = await client.GetBackgroundAssetVersionAsync(version.Data.Id);
}
while (version.Data.Attributes?.State is BackgroundAssetVersionState.AwaitingUpload or BackgroundAssetVersionState.Processing);

if (version.Data.Attributes?.State is not BackgroundAssetVersionState.Complete)
{
    var errors = version.Data.Attributes?.StateDetails?.Errors?.Select(error => $"{error.Code}: {error.Description}") ?? [];
    throw new InvalidOperationException($"The version is {version.Data.Attributes?.State}. {string.Join(" ", errors)}");
}
```

Testers in your team now get this version in TestFlight. For everyone else, submit it for review [as above](#submitting-in-app-purchases-for-review), through the item's `BackgroundAssetVersion`. Once App Review approves it, it replaces the version on the App Store by itself. It reaches every version of your app that people have, so make sure it works with the older ones.

- **Each run uploads another version,** even of the same file, so run it once for each change. That doesn't touch a version that is in review or live. The API can't delete a version.
- **If a run stops halfway,** run it again. The version it leaves behind stays `AwaitingUpload`, and nobody gets it. If it stopped at step 4, the version is there, so look it up with `ListVersionsForBackgroundAssetAsync` instead, sorted by `-version`.
- **If a version fails,** solve the errors, and run this again.
- **If your app isn't on the App Store yet,** submit the asset pack together with its first version. Do the same later for an app version that can't work without a new asset pack.
- **For testers outside your team,** submit the version on the App Store Connect website, after a build. Apple's guide does it with `CreateBetaAppReviewSubmissionAsync`, but documents only a build for that request.
- **To remove an asset pack,** set `Archived` with `UpdateBackgroundAssetAsync`. That removes all its versions, including the one that is live, and you can't undo it. You can't use its ID again either.
- **An app can have** 200 asset packs, and [200 GB](https://developer.apple.com/help/app-store-connect/reference/app-uploads/apple-hosted-asset-pack-size-limits) of them in total. A review submission takes 10.

### App Asset Library

Upload an image or a video once, then place it on as many App Store versions, custom product pages, in-app events, product page experiments and retention messages as you like. It replaces Apple's screenshot and app preview resources, which are deprecated.

```csharp
// Every app has one library. Its ID is stable, so you can cache it.
var library = await client.GetAppAssetLibraryForAppAsync(appId);

// 1. Reserve the image. Its category can't change later, and decides where you can place it.
var file = await File.ReadAllBytesAsync("menu-screen.png");

var image = await client.CreateAppAssetLibraryImageAsync(new AppAssetLibraryImageCreateRequest
{
    Data = new AppAssetLibraryImageCreateRequestData
    {
        Attributes = new AppAssetLibraryImageCreateRequestDataAttributes
        {
            FileName = "menu-screen.png",
            FileSize = file.Length,
            Category = AppAssetLibraryAssetCategory.AppScreenshotsAndPreviews
        },
        Relationships = new AppAssetLibraryImageCreateRequestDataRelationships
        {
            AssetLibrary = RelationshipDeclaration.To("appAssetLibraries", library.Data.Id)
        }
    }
});

// 2. Send the file, then commit it.
await client.UploadAssetAsync(image.Data.Attributes!.UploadOperations!, file);

image = await client.UpdateAppAssetLibraryImageAsync(image.Data.Id, new AppAssetLibraryImageUpdateRequest
{
    Data = new AppAssetLibraryImageUpdateRequestData
    {
        Id = image.Data.Id,
        Attributes = new AppAssetLibraryImageUpdateRequestDataAttributes { Uploaded = true }
    }
});

// 3. Wait for Apple to process it, which takes from a few seconds to a few minutes.
while (image.Data.Attributes!.State is AppAssetLibraryAssetState.UploadComplete)
{
    await Task.Delay(TimeSpan.FromSeconds(5));
    image = await client.GetAppAssetLibraryImageAsync(image.Data.Id);
}

if (image.Data.Attributes.State is AppAssetLibraryAssetState.Failed || image.Data.Attributes.SpecId is not { } specId)
{
    // A failure is final. Fix the file, delete the image and start again.
    var reasons = image.Data.Attributes.StateDetails?.Select(detail => $"{detail.Code}: {detail.Description}") ?? [];
    throw new InvalidOperationException($"The image is {image.Data.Attributes.State}. {string.Join(" ", reasons)}");
}

// 4. Find a device family that takes a screenshot of this size. Apple adds new ones, so don't hard-code
//    them. This takes the first. To choose, look the groups up in PlacementProfileGroups.
var catalog = await client.ListAppAssetLibraryRefDataAsync(
    new AppStoreConnectQuery().Fields("appAssetLibraryRefData", "placementTypes"));

var placementGroup = catalog.Data[0].Attributes!.PlacementTypes!
    .First(type => type.PlacementTypeId is AppAssetLibraryPlacementType.AppScreenshot)
    .SpecMappings!
    .First(mapping => mapping.Specs!.Contains(specId))
    .PlacementGroupId;

// 5. Find the text it goes with, in a language that the App Store version has.
var localizations = await client.ListLocalizationsForAppStoreVersionAsync(
    versionId,
    new AppStoreConnectQuery().Filter("locale", "en-US"));

// 6. Place it. Repeat this step for every place the image appears.
await client.CreateAppAssetLibraryPlacementAsync(new AppAssetLibraryPlacementCreateRequest
{
    Data = new AppAssetLibraryPlacementCreateRequestData
    {
        Attributes = new AppAssetLibraryPlacementCreateRequestDataAttributes
        {
            PlacementType = AppAssetLibraryPlacementType.AppScreenshot,
            PlacementGroup = placementGroup
        },
        Relationships = new AppAssetLibraryPlacementCreateRequestDataRelationships
        {
            Image = RelationshipDeclaration.To("appAssetLibraryImages", image.Data.Id),
            AppStoreVersionLocalization = RelationshipDeclaration.To("appStoreVersionLocalizations", localizations.Data[0].Id)
        }
    }
});
```

To place it on a [custom product page](#custom-product-pages), in a [product page experiment](#product-page-experiments) or on an [in-app event](#in-app-events) instead, use the ID of one of its localizations in step 6, with `AppCustomProductPageLocalization`, `AppStoreVersionExperimentTreatmentLocalization` or `AppEventLocalization`. An event takes other placement types and another category, which its section names.

- **The category** has to be one that the placement type accepts, which `AcceptsAssetCategories` lists in the reference data. Look it up before you reserve anything but a screenshot or a preview, because the wrong one means uploading the file again.
- **Videos** take the same steps, through `CreateAppAssetLibraryVideoAsync` and its siblings. Use `AppPreview` instead of `AppScreenshot` in steps 4 and 6, and `Video` instead of `Image` in step 6.
- **Retention messages** take an image, with `RetentionMessageAsset` as the placement type. Apple documents two ways to attach it: its guide passes a placement as the `Placement` of a new version, and its reference lets a placement name the `RetentionMessageVersion` it belongs to. It doesn't say how the two fit together.
- **If a part fails to upload,** call `UploadAssetAsync` again before you commit. Apple asks only for the parts that failed, so pass the operations one at a time if you need to know which did. The upload URLs expire, and then you have to delete the reservation and start again.
- **Large videos** need as much memory as the file, since `UploadAssetAsync` sends the parts in turn from memory.
- **To set the order** of a group's screenshots or previews, send all of its placements to `CreateAppAssetLibraryPlacementOrderingRequestAsync`. To read the order, list the localization's placements sorted by `placementGroupPosition`.
- **To replace an asset,** delete its placement, place the new one, and set the order again. Neither a placement nor a committed file can change. **To delete one,** delete its placements first.

### Custom product pages

A custom product page is another version of an app's product page, with an address of its own to share in an ad or a link. What people see on it is in a version, which goes through App Review. This creates a page, or finds the one that is there, and prepares its next version:

```csharp
// 1. Find the page by its name, or create it. So give every page a different name.
string? pageId = null;
var pages = await client.ListAppCustomProductPagesForAppAsync(appId, new AppStoreConnectQuery().Limit(200));

await foreach (var page in client.EnumerateResourcesAsync(pages))
{
    if (page.Attributes?.Name == "Winter hikes")
    {
        pageId = page.Id;
        break;
    }
}

if (pageId is null)
{
    // Apple has been seen refusing a page without a version and a language. You make up their IDs, but they
    // need the ${...} around them.
    var created = await client.CreateAppCustomProductPageAsync(new AppCustomProductPageCreateRequest
    {
        Data = new AppCustomProductPageCreateRequestData
        {
            Attributes = new AppCustomProductPageCreateRequestDataAttributes { Name = "Winter hikes" },
            Relationships = new AppCustomProductPageCreateRequestDataRelationships
            {
                App = RelationshipDeclaration.To("apps", appId),
                AppCustomProductPageVersions = RelationshipDeclarationList.To("appCustomProductPageVersions", "${version}")
            }
        },
        Included =
        [
            new AppCustomProductPageVersionInlineCreate
            {
                Id = "${version}",
                Relationships = new AppCustomProductPageVersionInlineCreateRelationships
                {
                    AppCustomProductPageLocalizations = RelationshipDeclarationList.To("appCustomProductPageLocalizations", "${localization}")
                }
            },
            new AppCustomProductPageLocalizationInlineCreate
            {
                Id = "${localization}",
                Attributes = new AppCustomProductPageLocalizationInlineCreateAttributes { Locale = "en-US" }
            }
        ]
    });

    pageId = created.Data.Id;
}

// 2. Find the version you can edit. If there is none, start the next one. People keep seeing the
//    approved one until App Review approves the new one.
string? versionId = null;
var versions = await client.ListVersionsForAppCustomProductPageAsync(pageId, new AppStoreConnectQuery().Limit(200));

await foreach (var version in client.EnumerateResourcesAsync(versions))
{
    switch (version.Attributes?.State)
    {
        case AppCustomProductPageVersionState.PrepareForSubmission or AppCustomProductPageVersionState.Rejected:
            versionId = version.Id;
            break;

        case AppCustomProductPageVersionState.Approved or AppCustomProductPageVersionState.ReplacedWithNewVersion:
            break;

        default:
            throw new InvalidOperationException($"A version is {version.Attributes?.State}. See below for what to do.");
    }
}

if (versionId is null)
{
    var next = await client.CreateAppCustomProductPageVersionAsync(new AppCustomProductPageVersionCreateRequest
    {
        Data = new AppCustomProductPageVersionCreateRequestData
        {
            Relationships = new AppCustomProductPageVersionCreateRequestDataRelationships
            {
                AppCustomProductPage = RelationshipDeclaration.To("appCustomProductPages", pageId)
            }
        }
    });

    versionId = next.Data.Id;
}

// 3. Write the text of a language, or change the one that is there. Repeat this for each language.
var localizations = await client.ListLocalizationsForAppCustomProductPageVersionAsync(
    versionId,
    new AppStoreConnectQuery().Filter("locale", "en-US"));

string localizationId;

if (localizations.Data.Length == 0)
{
    var added = await client.CreateAppCustomProductPageLocalizationAsync(new AppCustomProductPageLocalizationCreateRequest
    {
        Data = new AppCustomProductPageLocalizationCreateRequestData
        {
            Attributes = new AppCustomProductPageLocalizationCreateRequestDataAttributes
            {
                Locale = "en-US",
                PromotionalText = "Find a trail that is open in the snow."
            },
            Relationships = new AppCustomProductPageLocalizationCreateRequestDataRelationships
            {
                AppCustomProductPageVersion = RelationshipDeclaration.To("appCustomProductPageVersions", versionId)
            }
        }
    });

    localizationId = added.Data.Id;
}
else
{
    localizationId = localizations.Data[0].Id;

    await client.UpdateAppCustomProductPageLocalizationAsync(localizationId, new AppCustomProductPageLocalizationUpdateRequest
    {
        Data = new AppCustomProductPageLocalizationUpdateRequestData
        {
            Id = localizationId,
            Attributes = new AppCustomProductPageLocalizationUpdateRequestDataAttributes
            {
                PromotionalText = "Find a trail that is open in the snow."
            }
        }
    });
}
```

A new page starts empty, so place its screenshots with the [App Asset Library](#app-asset-library), on that `localizationId`. Read the placements it has first, with `ListPlacementsForAppCustomProductPageLocalizationAsync`, or running this twice adds the same ones again. Then submit the version for review [as above](#submitting-in-app-purchases-for-review), for `Platform.Ios`, through the item's `AppCustomProductPageVersion`. The `Url` of the page is the address to share, and new versions keep it.

- **If a version is in a review submission,** don't edit it. Apple doesn't allow that during review, and it locks the images of an app version as soon as that is in a submission, so expect the same here. If it is `ReadyForReview`, submit it, or take it out with `DeleteReviewSubmissionItemAsync`. If it is `WaitingForReview` or `InReview`, set `Canceled` on its submission with `UpdateReviewSubmissionAsync`, which takes everything in it out of review. If it is `Accepted`, something else in the submission was rejected, so fix or remove that.
- **If App Review rejected the version,** it is still in its submission. Edit it as above, and submit that same submission again, as for an [App Store version](#app-store-versions).
- **An app that isn't on the App Store yet** might have to wait. Apple's help says in one place that you can create a page once the app is out in at least one country or region, and in another to submit the page together with the first iOS version.
- **To start from a copy** instead of an empty page, set `AppStoreVersionTemplate` or `CustomProductPageTemplate` when you create it.
- **To show the page in search results,** give a localization some of the app's keywords with `AddSearchKeywordsToAppCustomProductPageLocalizationAsync`. `ListSearchKeywordsForAppAsync` has them, filtered by `platform` and `locale`. People who search for one of them then see this page instead of the default one, once it is approved and visible.
- **To take a page down,** set `Visible` to `false` with `UpdateAppCustomProductPageAsync`. Its address then opens the default product page, and you can bring the page back. `DeleteAppCustomProductPageAsync` does the same for good.
- **Custom product pages are for iPhone and iPad,** and an app can have up to 70.

### Product page experiments

An experiment shows some of the people who visit an app's product page a treatment, which is another version of the page, so you can find out which one brings more downloads. App Store Connect calls it a product page optimization test. The app has to be on the App Store, or available for pre-order. This sets up an experiment, and carries on with it when you run it again:

```csharp
// 1. Find the experiment you are preparing, or create it. An app has one at a time.
string? experimentId = null;
var experiments = await client.ListAppStoreVersionExperimentsForAppAsync(appId, new AppStoreConnectQuery().Limit(200));

await foreach (var experiment in client.EnumerateResourcesAsync(experiments))
{
    var attributes = experiment.Attributes;

    switch (attributes?.State)
    {
        case AppStoreVersionExperimentState.PrepareForSubmission or AppStoreVersionExperimentState.Rejected
            when attributes.Name == "Winter screenshots" && attributes.StartDate is null:
            experimentId = experiment.Id;
            break;

        case AppStoreVersionExperimentState.Completed or AppStoreVersionExperimentState.Stopped:
            break;

        default:
            throw new InvalidOperationException($"The experiment {attributes?.Name} is {attributes?.State}. See below for what to do.");
    }
}

if (experimentId is null)
{
    var created = await client.CreateAppStoreVersionExperimentAsync(new AppStoreVersionExperimentV2CreateRequest
    {
        Data = new AppStoreVersionExperimentV2CreateRequestData
        {
            Attributes = new AppStoreVersionExperimentV2CreateRequestDataAttributes
            {
                Name = "Winter screenshots",
                Platform = Platform.Ios,
                TrafficProportion = 30 // 30% of people see a treatment, and the rest your product page.
            },
            Relationships = new AppStoreVersionExperimentV2CreateRequestDataRelationships
            {
                App = RelationshipDeclaration.To("apps", appId)
            }
        }
    });

    experimentId = created.Data.Id;
}

// 2. Add a treatment. Repeat this for each one, up to three, with different names. They share the 30%.
var treatments = await client.ListTreatmentsForAppStoreVersionExperimentAsync(experimentId, new AppStoreConnectQuery().Limit(200));
var treatmentId = treatments.Data.FirstOrDefault(treatment => treatment.Attributes?.Name == "Snow first")?.Id;

if (treatmentId is null)
{
    var added = await client.CreateAppStoreVersionExperimentTreatmentAsync(new AppStoreVersionExperimentTreatmentCreateRequest
    {
        Data = new AppStoreVersionExperimentTreatmentCreateRequestData
        {
            Attributes = new AppStoreVersionExperimentTreatmentCreateRequestDataAttributes { Name = "Snow first" },
            Relationships = new AppStoreVersionExperimentTreatmentCreateRequestDataRelationships
            {
                AppStoreVersionExperimentV2 = RelationshipDeclaration.To("appStoreVersionExperiments", experimentId)
            }
        }
    });

    treatmentId = added.Data.Id;
}

// 3. Add a language. Repeat this for each one you want to test. People who see the product page in
//    another language aren't part of the experiment.
var localizations = await client.ListLocalizationsForAppStoreVersionExperimentTreatmentAsync(
    treatmentId,
    new AppStoreConnectQuery().Filter("locale", "en-US"));

var localizationId = localizations.Data.FirstOrDefault()?.Id;

if (localizationId is null)
{
    var added = await client.CreateAppStoreVersionExperimentTreatmentLocalizationAsync(new AppStoreVersionExperimentTreatmentLocalizationCreateRequest
    {
        Data = new AppStoreVersionExperimentTreatmentLocalizationCreateRequestData
        {
            Attributes = new AppStoreVersionExperimentTreatmentLocalizationCreateRequestDataAttributes { Locale = "en-US" },
            Relationships = new AppStoreVersionExperimentTreatmentLocalizationCreateRequestDataRelationships
            {
                AppStoreVersionExperimentTreatment = RelationshipDeclaration.To("appStoreVersionExperimentTreatments", treatmentId)
            }
        }
    });

    localizationId = added.Data.Id;
}
```

Now change the screenshots of that `localizationId` with the [App Asset Library](#app-asset-library). Apple doesn't document it, but a new localization has been seen starting with the screenshots of the product page. So list its placements with `ListPlacementsForAppStoreVersionExperimentTreatmentLocalizationAsync`, and delete the ones you don't want with `DeleteAppAssetLibraryPlacementAsync`.

If the `ReviewRequired` of the experiment is `true`, submit it for review [as above](#submitting-in-app-purchases-for-review), for `Platform.Ios`, through the item's `AppStoreVersionExperimentV2`. Then start it:

```csharp
var experiment = await client.GetAppStoreVersionExperimentAsync(experimentId);

// No state says that an experiment is running, so look at the start date. While App Review isn't done,
// this does nothing.
if (experiment.Data.Attributes
    is { StartDate: null, State: AppStoreVersionExperimentState.Approved }
    or { StartDate: null, State: AppStoreVersionExperimentState.PrepareForSubmission, ReviewRequired: false })
{
    // People see the treatments from now on, and you can't change the experiment anymore.
    await client.UpdateAppStoreVersionExperimentAsync(experimentId, new AppStoreVersionExperimentV2UpdateRequest
    {
        Data = new AppStoreVersionExperimentV2UpdateRequestData
        {
            Id = experimentId,
            Attributes = new AppStoreVersionExperimentV2UpdateRequestDataAttributes { Started = true }
        }
    });
}
```

It runs for up to 90 days, and App Analytics in App Store Connect shows how each treatment does. When one wins, apply it to the version that is on the App Store. **You can't undo this.** Everyone sees its screenshots and app previews from then on, and the experiment ends:

```csharp
// App Store Connect Help says you can apply one treatment of each experiment.
var treatments = await client.ListTreatmentsForAppStoreVersionExperimentAsync(experimentId, new AppStoreConnectQuery().Limit(200));

if (treatments.Data.Any(treatment => treatment.Attributes?.PromotedDate is not null))
{
    throw new InvalidOperationException("You already applied a treatment of this experiment.");
}

var winner = treatments.Data.First(treatment => treatment.Attributes?.Name == "Snow first");

// versionId has to be the version on the App Store, or the live page stays as it is. Find it with
// ListAppStoreVersionsForAppAsync, by the platform IOS and the appVersionState READY_FOR_DISTRIBUTION.
await client.CreateAppStoreVersionPromotionAsync(new AppStoreVersionPromotionCreateRequest
{
    Data = new AppStoreVersionPromotionCreateRequestData
    {
        Relationships = new AppStoreVersionPromotionCreateRequestDataRelationships
        {
            AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", versionId),
            AppStoreVersionExperimentTreatment = RelationshipDeclaration.To("appStoreVersionExperimentTreatments", winner.Id)
        }
    }
});
```

- **If your experiment is `Approved`,** start it. If it is still in review, wait.
- **If App Review rejected the experiment,** it is still in its submission. Edit it as above, and submit that same submission again, as for an [App Store version](#app-store-versions).
- **If another experiment is in the way,** finish that one first. Delete it with `DeleteAppStoreVersionExperimentAsync` if it hasn't started. Take it out of review before that, as for a [custom product page](#custom-product-pages). If it is running, apply a treatment, stop it, or wait for its end.
- **To stop an experiment without applying a treatment,** set `Started` to `false`. Apple doesn't say what `false` does, so check that the `State` is `Stopped` afterwards, or stop it on the App Store Connect website. You can't start it again. Apple doesn't say how soon everyone sees the original product page, or which icon people keep who downloaded the app from a treatment with another one.
- **If you are already preparing the next version of the app,** it has a copy of the old screenshots, which come back when you release it. App Store Connect can apply a treatment to both versions at once. Apple doesn't say whether the API takes a second request for the other version, so check its screenshots before you submit it.
- **To test an app icon,** set `AppIconName` on a treatment to the name of an alternate icon in the build that is on the App Store. Applying the treatment doesn't change the icon of the app. Make it the default icon in your next version.
- **If you release a version during an experiment,** and it changes what you are testing, the results can be off.

### In-app events

An in-app event shows people on the App Store that something is happening in your app, such as a competition or a premiere, on iPhone and iPad. This creates one as a draft, and carries on with the draft when you run it again:

```csharp
// 1. Find the event by its reference name, which only you see. Each event of an app needs a different one.
string? eventId = null;
var events = await client.ListAppEventsForAppAsync(appId, new AppStoreConnectQuery().Limit(200));

await foreach (var appEvent in client.EnumerateResourcesAsync(events))
{
    if (appEvent.Attributes?.ReferenceName != "Winter challenge")
    {
        continue;
    }

    if (appEvent.Attributes.EventState is not (AppEventState.Draft or AppEventState.Rejected))
    {
        throw new InvalidOperationException($"The event is {appEvent.Attributes.EventState}. See below for what you can change.");
    }

    eventId = appEvent.Id;
    break;
}

// 2. If there is none, create it, in every territory. It appears only where the app is available. A
//    draft that is there keeps its dates, so check those before you submit it.
if (eventId is null)
{
    var territoryIds = new List<string>();
    var territories = await client.ListTerritoriesAsync(new AppStoreConnectQuery().Limit(200));

    await foreach (var territory in client.EnumerateResourcesAsync(territories))
    {
        territoryIds.Add(territory.Id);
    }

    var start = new DateTimeOffset(DateTime.UtcNow.Date.AddDays(21), TimeSpan.Zero); // Your own date.

    var created = await client.CreateAppEventAsync(new AppEventCreateRequest
    {
        Data = new AppEventCreateRequestData
        {
            Attributes = new AppEventCreateRequestDataAttributes
            {
                ReferenceName = "Winter challenge",
                Badge = AppEventBadge.Challenge,
                Purpose = AppEventPurpose.AppropriateForAllUsers,
                Priority = AppEventPriority.Normal,
                PurchaseRequirement = "NO_COST_ASSOCIATED", // Or IN_APP_PURCHASE.
                PrimaryLocale = "en-US",
                DeepLink = "https://example.com/challenges/winter",
                TerritorySchedules =
                [
                    new AppEventCreateRequestDataAttributesTerritorySchedules
                    {
                        Territories = territoryIds.ToArray(),
                        PublishStart = start.AddDays(-7), // When people first see it, up to 14 days ahead.
                        EventStart = start,
                        EventEnd = start.AddDays(14) // Up to 31 days later.
                    }
                ]
            },
            Relationships = new AppEventCreateRequestDataRelationships
            {
                App = RelationshipDeclaration.To("apps", appId)
            }
        }
    });

    eventId = created.Data.Id;
}

// 3. Write the text of a language, or change the one that is there. Repeat this for each language,
//    and start with the primary one, which people see when theirs is missing.
string? localizationId = null;
var localizations = await client.ListLocalizationsForAppEventAsync(eventId, new AppStoreConnectQuery().Limit(200));

await foreach (var localization in client.EnumerateResourcesAsync(localizations))
{
    if (localization.Attributes?.Locale == "en-US")
    {
        localizationId = localization.Id;
        break;
    }
}

if (localizationId is null)
{
    var added = await client.CreateAppEventLocalizationAsync(new AppEventLocalizationCreateRequest
    {
        Data = new AppEventLocalizationCreateRequestData
        {
            Attributes = new AppEventLocalizationCreateRequestDataAttributes
            {
                Locale = "en-US",
                Name = "Winter Trail Challenge",
                ShortDescription = "Hike five snowy trails.",
                LongDescription = "Hike five snowy trails in two weeks, and earn a badge."
            },
            Relationships = new AppEventLocalizationCreateRequestDataRelationships
            {
                AppEvent = RelationshipDeclaration.To("appEvents", eventId)
            }
        }
    });

    localizationId = added.Data.Id;
}
else
{
    await client.UpdateAppEventLocalizationAsync(localizationId, new AppEventLocalizationUpdateRequest
    {
        Data = new AppEventLocalizationUpdateRequestData
        {
            Id = localizationId,
            Attributes = new AppEventLocalizationUpdateRequestDataAttributes
            {
                Name = "Winter Trail Challenge",
                ShortDescription = "Hike five snowy trails.",
                LongDescription = "Hike five snowy trails in two weeks, and earn a badge."
            }
        }
    });
}
```

The event needs an image or a video for its card and another one for its page. Upload them to the [App Asset Library](#app-asset-library) with `CreativeAssets` as the category. Then place them on that `localizationId`, as `EventCardAsset`, which is 16:9, and `EventDetailsPageAsset`, which is 9:16. `ListPlacementsForAppEventLocalizationAsync` shows the ones that are there. Then submit the event for review [as above](#submitting-in-app-purchases-for-review), for `Platform.Ios`, through the item's `AppEvent`. Once App Review approves it, it appears on the App Store on its publish date by itself.

- **To change an event that is in review,** take it out first, as for a [custom product page](#custom-product-pages). Only its schedules can change without that.
- **If App Review rejected the event,** it is still in its submission. Edit it as above, and submit that same submission again, as for an [App Store version](#app-store-versions).
- **Once App Review approved it,** `UpdateAppEventAsync` can still change its priority and its schedules, as long as the dates are in the future. Once people can see it, only the start and the end can change, and after it starts, only the end.
- **To change a schedule,** send all the schedules of the event, with all their territories. Apple doesn't say what happens to what you leave out.
- **To start at another time in some territories,** add a second schedule for those. All the start times have to be within 48 hours of each other.
- **If the event is over,** create another one, with a new reference name.
- **To cancel an event,** delete it with `DeleteAppEventAsync`. You can't undo this. Apple allows it for a draft, an approved event and an archived one, and doesn't say what people see who asked to be notified.
- **For an app that isn't on the App Store yet,** submit the event together with the first iOS version.
- **An app can have** 10 events on the App Store at a time, 15 approved ones and 50 drafts. At most 10 approved events and drafts can overlap.

### App Clips

An App Clip is a small part of an app that people can open without installing it. Each one needs a default experience, which is the card they see first, and it goes live together with an App Store version. This prepares the experience of the next iOS version, in one language:

```csharp
var file = await File.ReadAllBytesAsync("app-clip.png"); // 1800 x 1200 pixels, without transparency.
var subtitle = "Order a coffee in seconds."; // Up to 56 characters.
var checksum = AppStoreConnectAPIClient.ComputeSourceFileChecksum(file);

if (file.Length == 0 || string.IsNullOrWhiteSpace(subtitle))
{
    throw new InvalidOperationException("The card needs an image and a subtitle.");
}

// 1. Check that the version isn't in review or live. The section on App Store versions creates one.
var version = await client.GetAppStoreVersionAsync(versionId);

if (version.Data.Attributes?.AppVersionState is not (AppVersionState.PrepareForSubmission
    or AppVersionState.DeveloperRejected or AppVersionState.Rejected or AppVersionState.MetadataRejected
    or AppVersionState.InvalidBinary))
{
    throw new InvalidOperationException($"The version is {version.Data.Attributes?.AppVersionState}.");
}

// 2. Find the App Clip. It is there once you upload a build that has it.
string? appClipId = null;
var appClips = await client.ListAppClipsForAppAsync(appId, new AppStoreConnectQuery().Limit(200));

await foreach (var appClip in client.EnumerateResourcesAsync(appClips))
{
    if (appClip.Attributes?.BundleId == "com.example.app.Clip")
    {
        appClipId = appClip.Id;
        break;
    }
}

if (appClipId is null)
{
    throw new InvalidOperationException("Upload a build that has the App Clip first.");
}

// 3. Find the experience of the version, or create it. Stop unless it belongs to this App Clip.
AppClipDefaultExperience? experience = null;

try
{
    experience = (await client.GetAppClipDefaultExperienceForAppStoreVersionAsync(
        versionId,
        new AppStoreConnectQuery().Include("appClip"))).Data;
}
catch (APIException exception) when (exception.HttpStatusCode == 404)
{
    // Apple doesn't say whether a version without an experience answers like this or without data.
}

if (experience is not null && experience.Relationships?.GetValueOrDefault("appClip")?.ToOne()?.Id != appClipId)
{
    throw new InvalidOperationException("The version has the experience of another App Clip, or Apple didn't say whose it is.");
}

if (experience is null)
{
    experience = (await client.CreateAppClipDefaultExperienceAsync(new AppClipDefaultExperienceCreateRequest
    {
        Data = new AppClipDefaultExperienceCreateRequestData
        {
            Attributes = new AppClipDefaultExperienceCreateRequestDataAttributes { Action = AppClipAction.Open },
            Relationships = new AppClipDefaultExperienceCreateRequestDataRelationships
            {
                AppClip = RelationshipDeclaration.To("appClips", appClipId),
                ReleaseWithAppStoreVersion = RelationshipDeclaration.To("appStoreVersions", versionId)
            }
        }
    })).Data;
}
else if (experience.Attributes?.Action is not AppClipAction.Open)
{
    await client.UpdateAppClipDefaultExperienceAsync(experience.Id, new AppClipDefaultExperienceUpdateRequest
    {
        Data = new AppClipDefaultExperienceUpdateRequestData
        {
            Id = experience.Id,
            Attributes = new AppClipDefaultExperienceUpdateRequestDataAttributes { Action = AppClipAction.Open }
        }
    });
}

// 4. Write the subtitle, or change the one that is there. Repeat the rest for each language.
string? localizationId = null;
var localizations = await client.ListLocalizationsForAppClipDefaultExperienceAsync(
    experience.Id,
    new AppStoreConnectQuery().Limit(200));

await foreach (var localization in client.EnumerateResourcesAsync(localizations))
{
    if (localization.Attributes?.Locale == "en-US")
    {
        localizationId = localization.Id;
        break;
    }
}

if (localizationId is null)
{
    var added = await client.CreateAppClipDefaultExperienceLocalizationAsync(new AppClipDefaultExperienceLocalizationCreateRequest
    {
        Data = new AppClipDefaultExperienceLocalizationCreateRequestData
        {
            Attributes = new AppClipDefaultExperienceLocalizationCreateRequestDataAttributes
            {
                Locale = "en-US",
                Subtitle = subtitle
            },
            Relationships = new AppClipDefaultExperienceLocalizationCreateRequestDataRelationships
            {
                AppClipDefaultExperience = RelationshipDeclaration.To("appClipDefaultExperiences", experience.Id)
            }
        }
    });

    localizationId = added.Data.Id;
}
else
{
    await client.UpdateAppClipDefaultExperienceLocalizationAsync(localizationId, new AppClipDefaultExperienceLocalizationUpdateRequest
    {
        Data = new AppClipDefaultExperienceLocalizationUpdateRequestData
        {
            Id = localizationId,
            Attributes = new AppClipDefaultExperienceLocalizationUpdateRequestDataAttributes { Subtitle = subtitle }
        }
    });
}

// 5. Look at the header image it has. Keep the same file, and delete another one or an unfinished one.
AppClipHeaderImage? image = null;

try
{
    image = (await client.GetHeaderImageForAppClipDefaultExperienceLocalizationAsync(localizationId)).Data;
}
catch (APIException exception) when (exception.HttpStatusCode == 404)
{
    // Apple doesn't say whether a language without an image answers like this or without data.
}

if (image is not null)
{
    var replace = image.Attributes?.AssetDeliveryState?.State switch
    {
        AppMediaAssetStateState.AwaitingUpload or AppMediaAssetStateState.Failed => true,
        AppMediaAssetStateState.UploadComplete or AppMediaAssetStateState.Complete
            when image.Attributes.SourceFileChecksum is { } sent => !sent.Equals(checksum, StringComparison.OrdinalIgnoreCase),
        var state => throw new InvalidOperationException($"Can't tell which file the image is. It is {state}.")
    };

    if (replace)
    {
        await client.DeleteAppClipHeaderImageAsync(image.Id);
        image = null;
    }
}

// 6. Reserve the image, send it and commit it.
if (image is null)
{
    image = (await client.CreateAppClipHeaderImageAsync(new AppClipHeaderImageCreateRequest
    {
        Data = new AppClipHeaderImageCreateRequestData
        {
            Attributes = new AppClipHeaderImageCreateRequestDataAttributes
            {
                FileName = "app-clip.png",
                FileSize = file.Length
            },
            Relationships = new AppClipHeaderImageCreateRequestDataRelationships
            {
                AppClipDefaultExperienceLocalization = RelationshipDeclaration.To("appClipDefaultExperienceLocalizations", localizationId)
            }
        }
    })).Data;

    await client.UploadAssetAsync(image.Attributes!.UploadOperations!, file);

    image = (await client.UpdateAppClipHeaderImageAsync(image.Id, new AppClipHeaderImageUpdateRequest
    {
        Data = new AppClipHeaderImageUpdateRequestData
        {
            Id = image.Id,
            Attributes = new AppClipHeaderImageUpdateRequestDataAttributes
            {
                SourceFileChecksum = checksum,
                Uploaded = true
            }
        }
    })).Data;
}

// 7. Wait for App Store Connect to process it, which takes from a few seconds to a few minutes.
while (image.Attributes?.AssetDeliveryState?.State is AppMediaAssetStateState.UploadComplete)
{
    await Task.Delay(TimeSpan.FromSeconds(5));
    image = (await client.GetAppClipHeaderImageAsync(image.Id)).Data;
}

if (image.Attributes?.AssetDeliveryState is not { State: AppMediaAssetStateState.Complete })
{
    var errors = image.Attributes?.AssetDeliveryState?.Errors?.Select(error => $"{error.Code}: {error.Description}") ?? [];
    throw new InvalidOperationException($"The image is {image.Attributes?.AssetDeliveryState?.State}. {string.Join(" ", errors)}");
}
```

Then submit the version for review [as above](#submitting-in-app-purchases-for-review). People see the card once App Review approves the version and it is released. Until then nothing changes for them.

- **The primary language of the app** has to be one of the languages. If the app has more, Apple asks for the same ones here, each with a subtitle and an image.
- **To change a card that is live,** give the next version an experience of its own, as above. Apple doesn't let you change or delete one that is released. To start from a copy, name the live one as the `AppClipDefaultExperienceTemplate` when you create it.
- **Each later build needs the App Clip too,** or it is gone from the App Store with that version. That is also how you stop offering it.
- **To help App Review try it,** send up to three links that open it with `CreateAppClipAppStoreReviewDetailAsync`. `GetAppStoreReviewDetailForAppClipDefaultExperienceAsync` reads the ones it has, and `UpdateAppClipAppStoreReviewDetailAsync` replaces them.
- **To share it without a website,** use `https://appclip.apple.com/id?p=` with the bundle ID of the App Clip. The link works from iOS 16.4, once the version is approved.

An advanced experience gives one link a card of its own, for example for each restaurant of a chain. Unlike the default one, it doesn't wait for a version of the app, and Apple documents no review for it. You can't change its link later. So this looks for the link first:

```csharp
var link = "https://example.com/stores/1";
AppClipAdvancedExperience? store = null;
var experiences = await client.ListAdvancedExperiencesForAppClipAsync(appClipId, new AppStoreConnectQuery().Limit(200));

await foreach (var candidate in client.EnumerateResourcesAsync(experiences))
{
    if (candidate.Attributes?.Link == link)
    {
        store = candidate;
        break;
    }
}

if (store is null)
{
    // Upload an image only now, as in steps 6 and 7 above, but with CreateAppClipAdvancedExperienceImageAsync. The API
    // can't list or delete these images, so this method of your own has to save the ID, and return it the next time.
    var imageId = await GetOrUploadImageAsync(link);

    store = (await client.CreateAppClipAdvancedExperienceAsync(new AppClipAdvancedExperienceCreateRequest
    {
        Data = new AppClipAdvancedExperienceCreateRequestData
        {
            Attributes = new AppClipAdvancedExperienceCreateRequestDataAttributes
            {
                Link = link,
                Action = AppClipAction.Open,
                DefaultLanguage = AppClipAdvancedExperienceLanguage.En,
                IsPoweredBy = false // The experience is for your own business.
            },
            Relationships = new AppClipAdvancedExperienceCreateRequestDataRelationships
            {
                AppClip = RelationshipDeclaration.To("appClips", appClipId),
                HeaderImage = RelationshipDeclaration.To("appClipAdvancedExperienceImages", imageId),
                Localizations = RelationshipDeclarationList.To("appClipAdvancedExperienceLocalizations", "${EN}")
            }
        },
        Included =
        [
            // You make up the ID, but it needs the ${...} around it.
            new AppClipAdvancedExperienceLocalizationInlineCreate
            {
                Id = "${EN}",
                Attributes = new AppClipAdvancedExperienceLocalizationInlineCreateAttributes
                {
                    Language = AppClipAdvancedExperienceLanguage.En,
                    Title = "Order at Main Street", // Up to 30 characters.
                    Subtitle = "Skip the line at our first store."
                }
            }
        ]
    })).Data;
}
```

Nobody can use it before the App Clip itself is on the App Store, so release the version from the section above first. From then on, people can use an experience once its `Status` is `Received`, though developers have reported waiting days after that.

- **The primary language of the app** has to be one of the languages here too, and Apple asks for every language the app has. Add an entry to `Included` for each, and its ID to `Localizations`.
- **The link** has to be on a domain that is in the Associated Domains entitlement of the app and the App Clip, and that hosts an `apple-app-site-association` file naming the App Clip. It covers every link that starts with it, and the experience that matches the most of a link wins, so you often need only a few.
- **To check the domains,** read the build with `buildBundles` in its `include`, and find the bundle whose `BundleType` is `AppClip`. `GetAppClipDomainDebugStatusForBuildBundleAsync` checks them now, and `GetAppClipDomainCacheStatusForBuildBundleAsync` says what devices go by.
- **To change one,** use `UpdateAppClipAdvancedExperienceAsync`, and expect people to see it without a review. If you change the text, send every language again, since the ones you leave out may be gone.
- **To remove one,** set `Removed` with the same method, and read its `Status` afterwards. Apple says in one place that you can do this at any time, and in others only before it is released. A developer has reported an App Clip that still opened 48 hours later, and others that the link stays taken, also for their other apps. The code above finds a removed one as `Deactivated` and leaves it alone.
- **To let testers try links** in TestFlight, give the same bundle up to three with `CreateBetaAppClipInvocationAsync`. They open the App Clip without its card.

### Alternative distribution

People can also install an app from an alternative app marketplace, or from your own website. Apple offers the two in different regions, and [keeps track of them here](https://support.apple.com/en-us/118110). What you need depends on what you do:

- **Your app on the marketplace of someone else** needs no key and no domain. Add the marketplace in App Store Connect with the token it gives you, and turn on its notifications, or send it the ID of each package. Steps 1 and 2 of the second sample find that ID.
- **Your app on your own website** needs a domain, a key, and the files of each package. Apple has to approve you first.
- **Your own marketplace** needs the same, since people install the marketplace app from your website. Apple has to approve you here too.

Add the domain of your website once, with `CreateAlternativeDistributionDomainAsync`. It counts for all your apps. Then set up the key, once for each app. If your account has a key for all its apps and your server signs with it, skip this:

```csharp
var keyFile = $"alternative-distribution-{appId}.pem";
var password = Environment.GetEnvironmentVariable("DISTRIBUTION_KEY_PASSWORD"); // For the file with the private key.

if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(password))
{
    throw new InvalidOperationException("Set the app, and DISTRIBUTION_KEY_PASSWORD to a long random password.");
}

// 1. Read the key in use. This never replaces one, since people may have installed the app with it.
AlternativeDistributionKey? appKey = null;

try
{
    appKey = (await client.GetAlternativeDistributionKeyForAppAsync(appId)).Data;
}
catch (APIException exception) when (exception.HttpStatusCode == 404)
{
    // Apple doesn't say whether an app without a key answers like this or without data.
}

// A key without an app is for all of them. This throws if there are several.
appKey ??= (await client.ListAlternativeDistributionKeysAsync(
    new AppStoreConnectQuery().Exists("app", "false").Limit(200))).Data.SingleOrDefault();

// 2. Make the private key once, and save it before you add its public key, which is all that Apple gets.
using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);

if (File.Exists(keyFile))
{
    key.ImportFromEncryptedPem(await File.ReadAllTextAsync(keyFile), password);
}
else if (appKey is not null)
{
    throw new InvalidOperationException($"There is a key already. Put its private key in {keyFile}.");
}
else
{
    await File.WriteAllTextAsync(keyFile, key.ExportEncryptedPkcs8PrivateKeyPem(
        password,
        new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, 100_000)));
}

// 3. Add the public key, or check that it is the one in use.
if (appKey is null)
{
    appKey = (await client.CreateAlternativeDistributionKeyAsync(new AlternativeDistributionKeyCreateRequest
    {
        Data = new AlternativeDistributionKeyCreateRequestData
        {
            Attributes = new AlternativeDistributionKeyCreateRequestDataAttributes { PublicKey = key.ExportSubjectPublicKeyInfoPem() },
            Relationships = new AlternativeDistributionKeyCreateRequestDataRelationships { App = RelationshipDeclaration.To("apps", appId) }
        }
    })).Data;
}
else
{
    using var uploadedKey = ECDsa.Create();
    uploadedKey.ImportFromPem(appKey.Attributes?.PublicKey);

    if (!uploadedKey.ExportSubjectPublicKeyInfo().SequenceEqual(key.ExportSubjectPublicKeyInfo()))
    {
        throw new InvalidOperationException($"The key in use isn't the one in {keyFile}.");
    }
}

Console.WriteLine($"Sign your tokens with this key, and {appKey.Id} as their kid.");
```

Get the package of each version once it is approved. This doesn't need the sample above:

```csharp
// 1. Check that the version belongs to the app, and that it is approved.
var version = (await client.GetAppStoreVersionAsync(versionId, new AppStoreConnectQuery().Include("app"))).Data;

if (string.IsNullOrWhiteSpace(appId)
    || version.Relationships?.GetValueOrDefault("app")?.ToOne()?.Id != appId
    || version.Attributes?.AppVersionState is not (AppVersionState.PendingDeveloperRelease or AppVersionState.PendingAppleRelease
        or AppVersionState.ProcessingForDistribution or AppVersionState.ReadyForDistribution))
{
    throw new InvalidOperationException($"The version has to belong to the app and be approved. It is {version.Attributes?.AppVersionState}.");
}

// 2. Find its package. App Store Connect usually makes one, so create it only if there is none.
AlternativeDistributionPackage? package = null;

try
{
    package = (await client.GetAlternativeDistributionPackageForAppStoreVersionAsync(versionId)).Data;
}
catch (APIException exception) when (exception.HttpStatusCode == 404)
{
    // Apple doesn't say whether a version without a package answers like this or without data.
}

package ??= (await client.CreateAlternativeDistributionPackageAsync(new AlternativeDistributionPackageCreateRequest
{
    Data = new AlternativeDistributionPackageCreateRequestData
    {
        Relationships = new AlternativeDistributionPackageCreateRequestDataRelationships
        {
            AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", versionId)
        }
    }
})).Data;

// 3. Find the current version of the package. This throws if there are several, since only one can be current.
var packageVersion = (await client.ListVersionsForAlternativeDistributionPackageAsync(
        package.Id,
        new AppStoreConnectQuery().Filter("state", "COMPLETED").Limit(200))).Data.SingleOrDefault()
    ?? throw new InvalidOperationException("The package isn't ready, and Apple doesn't say how long it takes. Run this again later.");

// 4. Download its manifest and signature. The folder gets its final name once everything in it is checked, so don't
//    run this twice at once.
var folder = Path.Combine("packages", packageVersion.Id);

if (Directory.Exists(folder))
{
    return; // You have this one already.
}

var files = Path.Combine($"{folder}.partial", "files"); // Publish these.
var keyBlobs = Path.Combine($"{folder}.partial", "key-blobs"); // Your license server needs these. Don't publish them.
Directory.CreateDirectory(keyBlobs);

using var http = new HttpClient(); // The URLs work without your token, so don't log them.
ZipFile.ExtractToDirectory(await http.GetStreamAsync(packageVersion.Attributes?.Url), files, overwriteFiles: true);

// 5. Download the files that the manifest lists. A URL expires, so ask for each one right before you use it.
var manifest = JsonSerializer.Deserialize<Manifest>(
    await File.ReadAllTextAsync(Path.Combine(files, "manifest.json")),
    new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

foreach (var asset in manifest.Variants.Concat(manifest.Deltas))
{
    // Each checksum is for one part of the file. Together they have to cover all of it.
    var details = asset.VariantDetails ?? asset.DeltaDetails;
    var hash = details?.Hashes?.SingleOrDefault(entry => entry.Algorithm == "sha256");

    if (hash is not { ChunkSize: > 0, EncryptedChunkDigests: { Length: > 0 } digests }
        || digests.Length != (details?.CompressedSize + hash.ChunkSize - 1) / hash.ChunkSize)
    {
        throw new InvalidOperationException($"The manifest has no checksums for all of {asset.AssetPath}.");
    }

    string? url, keyBlob;

    if (asset.VariantDetails is not null)
    {
        var variant = (await client.GetAlternativeDistributionPackageVariantAsync(asset.PublicId)).Data.Attributes;
        (url, keyBlob) = (variant?.Url, variant?.AlternativeDistributionKeyBlob);
    }
    else
    {
        var delta = (await client.GetAlternativeDistributionPackageDeltaAsync(asset.PublicId)).Data.Attributes;
        (url, keyBlob) = (delta?.Url, delta?.AlternativeDistributionKeyBlob);
    }

    await File.WriteAllTextAsync(
        Path.Combine(keyBlobs, asset.PublicId),
        keyBlob ?? throw new InvalidOperationException($"Apple sent no key blob for {asset.AssetPath}."));

    var path = Path.Combine(files, asset.AssetPath);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    await using var source = await http.GetStreamAsync(url);
    await using var target = File.Create(path);
    var part = new byte[hash.ChunkSize];

    foreach (var digest in digests)
    {
        var length = await source.ReadAtLeastAsync(part, part.Length, throwOnEndOfStream: false);

        if (!Convert.ToHexString(SHA256.HashData(part.AsSpan(0, length))).Equals(digest, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"{asset.AssetPath} arrived damaged. Run this again.");
        }

        await target.WriteAsync(part.AsMemory(0, length));
    }
}

Directory.Move($"{folder}.partial", folder);

// The parts of the manifest that this reads.
record Manifest(Asset[] Variants, Asset[] Deltas);
record Asset(string PublicId, string AssetPath, AssetDetails? VariantDetails, AssetDetails? DeltaDetails);
record AssetDetails(long CompressedSize, AssetHash[]? Hashes);
record AssetHash(string Algorithm, int ChunkSize, string[]? EncryptedChunkDigests);
```

On a Mac, `dist_package_tool validate` checks the `files` folder and its signature. [Apple's guide](https://developer.apple.com/documentation/appstoreconnectapi/configuring-apps-for-web-distribution) leads to the rest: the install link, the tokens in it, and the servers that answer it.

- **Smaller updates come later.** Apple sends the variants first, which are the whole app for each group of devices. The deltas, which have only what changed since an earlier version, follow in another version of the package. You can publish without them. Run the second sample again later to get them, in a folder of their own.
- **Keep the private key safe,** out of git, and in one place. Whoever has the file and the password can sign installs as you. If you lose it, the app needs another key.
- **Don't delete a key or a domain that is in use.** The key signs the token for every install, update and repeated download, and people can install only from a domain that you registered. A domain counts for all your apps, and so does a key without an app. Apple doesn't say what happens to the apps that people have already, or whether you can undo it.
- **A marketplace hears about new packages** through a [webhook](#webhooks) of its marketplace app, with `AlternativeDistributionPackageVersionCreated`. Read the version in `Instance` with `GetAlternativeDistributionPackageVersionAsync`, and go on with step 4 of the second sample. If the developer didn't turn on notifications, ask them for the package ID and go on with step 3. App Store Connect sends nothing about your own marketplace app.
- **Two events say where a marketplace can offer an app,** in `Available` and `Territories`: `AlternativeDistributionPackageAvailableUpdated` for one package, and `AlternativeDistributionTerritoryAvailabilityUpdated` for the app in `AppId`. Apple only shows examples of them. We read `false` as a request to stop offering it in those territories.
- **To show the apps of your marketplace in Spotlight,** give Apple the URL of your sitemap with `CreateMarketplaceSearchDetailAsync`.
- **To offer a version only outside the App Store,** set its `ReviewType` to `Notarization` before you submit it.

### Performance metrics and diagnostics

`GetPerfPowerMetricsForAppAsync` and `GetPerfPowerMetricsForBuildAsync` read the power and performance figures Xcode shows, and `GetPerformanceOverviewForAppAsync` reads a summary of them. To find the code behind a problem, list the diagnostic signatures of a build, then read the logs of one.

```csharp
var query = new AppStoreConnectQuery().Filter("diagnosticType", "HANGS").Limit(5);
var signatures = await client.ListDiagnosticSignaturesForBuildAsync(buildId, query);

foreach (var signature in signatures.Data)
{
    Console.WriteLine($"{signature.Attributes?.Weight:P0} {signature.Attributes?.Signature}");

    var logs = await client.GetLogsForDiagnosticSignatureAsync(signature.Id);
}
```

The metrics, the overview and the logs aren't resources, so they have no `Data` and no next page. Apple reports nothing until an app has seen enough use, which can take a few days after a release.

### Webhooks

A webhook is a URL on your server that App Store Connect calls when something happens to an app, such as when a build is processed or App Review is done. This creates one and sends it a test. When you run it again, it changes the one that is there:

```csharp
var name = "Trails production"; // Your own name, which finds the webhook again.
var url = "https://example.com/webhooks/app-store-connect";
WebhookEventType[] eventTypes =
[
    WebhookEventType.BuildUploadStateUpdated,
    WebhookEventType.AppStoreVersionAppVersionStateUpdated
];

string? webhookId = null;
var webhooks = await client.ListWebhooksForAppAsync(appId, new AppStoreConnectQuery().Limit(200));

await foreach (var webhook in client.EnumerateResourcesAsync(webhooks))
{
    if (webhook.Attributes?.Name != name)
    {
        continue;
    }

    if (webhookId is not null)
    {
        throw new InvalidOperationException($"The app has several webhooks called {name}. Delete all but one.");
    }

    webhookId = webhook.Id;
}

if (webhookId is null)
{
    var created = await client.CreateWebhookAsync(new WebhookCreateRequest
    {
        Data = new WebhookCreateRequestData
        {
            Attributes = new WebhookCreateRequestDataAttributes
            {
                Name = name,
                Url = url,
                Secret = webhookSecret, // Your server needs the same one. See below.
                EventTypes = eventTypes,
                Enabled = true
            },
            Relationships = new WebhookCreateRequestDataRelationships
            {
                App = RelationshipDeclaration.To("apps", appId)
            }
        }
    });

    webhookId = created.Data.Id;
}
else
{
    await client.UpdateWebhookAsync(webhookId, new WebhookUpdateRequest
    {
        Data = new WebhookUpdateRequestData
        {
            Id = webhookId,
            Attributes = new WebhookUpdateRequestDataAttributes
            {
                Url = url,
                Secret = webhookSecret,
                EventTypes = eventTypes
            }
        }
    });
}

await client.CreateWebhookPingAsync(new WebhookPingCreateRequest
{
    Data = new WebhookPingCreateRequestData
    {
        Relationships = new WebhookPingCreateRequestDataRelationships
        {
            Webhook = RelationshipDeclaration.To("webhooks", webhookId)
        }
    }
});
```

Anyone can call your URL, so your server has to check that a call comes from App Store Connect. The secret is for that. Make up a long random one, such as `RandomNumberGenerator.GetHexString(64)`, and keep it where you keep your passwords, since you can't read it back. App Store Connect signs each call with it, and `WebhookNotification.Read` checks the signature before it reads the event. This is an endpoint in ASP.NET Core:

```csharp
// Use a database for these instead, so your server still knows them after a restart.
var handledEventIds = new ConcurrentDictionary<string, bool>();

app.MapPost("/webhooks/app-store-connect", async (HttpRequest request) =>
{
    // The signature is over the exact bytes, so read those. Don't take a parameter that the framework
    // fills from the JSON.
    using var body = new MemoryStream();
    await request.Body.CopyToAsync(body);

    WebhookNotification notification;

    try
    {
        notification = WebhookNotification.Read(body.ToArray(), request.Headers["x-apple-signature"], webhookSecret);
    }
    catch (WebhookSignatureException)
    {
        return Results.Unauthorized();
    }

    if (notification.Id is null)
    {
        // Your test can look like this, since Apple doesn't document what is in one.
        Console.WriteLine($"App Store Connect sent an event without an ID: {notification.Type ?? "no type"}.");
        return Results.Ok();
    }

    // The same event can arrive again, with the same ID. Two copies that arrive together can both get
    // past this, so whatever you do with an event has to be safe to do twice.
    if (handledEventIds.ContainsKey(notification.Id))
    {
        return Results.Ok();
    }

    if (notification is { EventType: WebhookEventType.BuildUploadStateUpdated, Attributes.NewState: "COMPLETE" })
    {
        Console.WriteLine($"Build upload {notification.Instance?.Id} is processed.");
    }

    handledEventIds.TryAdd(notification.Id, true);

    return Results.Ok();
});
```

- **Skip the events you have handled before,** as above. The signature proves who sent a call, and not that it is new, so anyone who has seen one can repeat it.
- **What changed** is in `Instance`, which every event has except a change of the territories for alternative distribution. The new state is in `NewValue` for an App Store version, in `NewExternalBuildState` for a build in external testing, and in `NewState` for a build upload or an asset pack version. The other events have no state.
- **An event that Apple adds later** doesn't throw. Its `EventType` is `_Unmapped`, and `Type` has Apple's name for it. Apple doesn't document what a test has in it, so expect the same there.
- **If your server was down,** list the deliveries with `ListDeliveriesForWebhookAsync` and `Include("event")`, for every state. Take the newest delivery of each event ID, and send it again with `CreateWebhookDeliveryAsync` if it is `Failed` and its event isn't a `Ping`. `Filter("createdDateGreaterThanOrEqualTo", ...)` keeps the list short.
- **Don't list only the failed ones.** Sending one again makes a new delivery of the same event, and App Store Connect doesn't send the first one again. That one is still in the list, so you would pick it again the next time, and fail. Apple doesn't say whether App Store Connect tries again by itself.
- **To change the secret,** pass both the old and the new one to `WebhookNotification.Read` first, because the new one takes effect immediately.
- **To stop the calls for a while,** set `Enabled` to `false` with `UpdateWebhookAsync`. Running the first sample again doesn't turn it back on. `DeleteWebhookAsync` is for good.
- **A webhook belongs to one app,** and an app can have 10. Most events don't say which app they are about, so give each app a URL of its own.

### Xcode Cloud

This starts a build of the newest commit of a branch. **Every run starts one,** which costs compute hours of your team and does all that the workflow does, such as sending the app to testers. The API can't cancel it. If the connection breaks while it starts one, the build may be there all the same. So before you run it again, look in App Store Connect, or at the newest of `ListBuildRunsForCiWorkflowAsync`, sorted by `-number`:

```csharp
var branch = "main";
var repositoryId = (await client.GetRepositoryIdForCiWorkflowAsync(workflowId)).Data.Id;
var references = await client.ListGitReferencesForScmRepositoryAsync(repositoryId, new AppStoreConnectQuery().Limit(200));
string? branchId = null;

await foreach (var reference in client.EnumerateResourcesAsync(references))
{
    // A tag can have the same name, but not the same canonical name.
    if (reference.Attributes?.CanonicalName == $"refs/heads/{branch}" && reference.Attributes.IsDeleted != true)
    {
        branchId = reference.Id;
        break;
    }
}

ArgumentNullException.ThrowIfNull(branchId); // Xcode Cloud doesn't know the branch.

var started = await client.CreateCiBuildRunAsync(new CiBuildRunCreateRequest
{
    Data = new CiBuildRunCreateRequestData
    {
        Relationships = new CiBuildRunCreateRequestDataRelationships
        {
            Workflow = RelationshipDeclaration.To("ciWorkflows", workflowId),
            SourceBranchOrTag = RelationshipDeclaration.To("scmGitReferences", branchId)
        }
    }
});

Console.WriteLine($"Started build {started.Data.Attributes?.Number}, with the ID {started.Data.Id}.");
```

This waits for a build, shows what failed, and downloads its files. It needs only the ID and starts nothing, so you can stop it and run it again at any time:

```csharp
var all = new AppStoreConnectQuery().Limit(200);
var run = (await client.GetCiBuildRunAsync(buildRunId)).Data;

while (run.Attributes?.ExecutionProgress is CiExecutionProgress.Pending or CiExecutionProgress.Running)
{
    await Task.Delay(TimeSpan.FromMinutes(1));
    run = (await client.GetCiBuildRunAsync(buildRunId)).Data;
}

var result = $"Build {run.Attributes?.Number} of commit {run.Attributes?.SourceCommit?.CommitSha} is {run.Attributes?.CompletionStatus}.";
Console.WriteLine(result);

var folder = Directory.CreateDirectory(Path.Combine("xcode-cloud", buildRunId)).FullName;
using var http = new HttpClient(); // The download URLs work without your token, so don't log them.

foreach (var action in (await client.ListActionsForCiBuildRunAsync(buildRunId, all)).Data)
{
    await foreach (var issue in client.EnumerateResourcesAsync(await client.ListIssuesForCiBuildActionAsync(action.Id, all)))
    {
        if (issue.Attributes?.IssueType is CiIssueType.Error or CiIssueType.TestFailure)
        {
            Console.WriteLine($"{action.Attributes?.Name}: {issue.Attributes.FileSource?.Path} {issue.Attributes.Message}");
        }
    }

    await foreach (var artifact in client.EnumerateResourcesAsync(await client.ListArtifactsForCiBuildActionAsync(action.Id, all)))
    {
        var path = Path.Combine(folder, $"{artifact.Id} {Path.GetFileName(artifact.Attributes?.FileName)}");

        if (!File.Exists(path))
        {
            // A URL expires, so ask for a new one right before you use it.
            var url = (await client.GetCiArtifactAsync(artifact.Id)).Data.Attributes?.DownloadUrl;

            await using (var file = File.Create($"{path}.partial"))
            {
                await (await http.GetStreamAsync(url)).CopyToAsync(file);
            }

            File.Move($"{path}.partial", path);
        }
    }
}

if (run.Attributes?.CompletionStatus is not CiCompletionStatus.Succeeded)
{
    throw new InvalidOperationException(result);
}
```

- **The workflow needs a manual start condition** that covers the branch, since Apple counts a build from the API as a manual one. To find the ID of the workflow, call `GetCiProductForAppAsync` and then `ListWorkflowsForCiProductAsync`. The API can't add an app to Xcode Cloud, so do that in Xcode.
- **For a tag,** look for `refs/tags/` instead. For a pull request, set `PullRequest`, and `SourceBranchOrTag` to `null`. To run an earlier build again, set `BuildRun` the same way. Apple doesn't say whether that builds the same commit, but the second sample shows which one it was.
- **Keep the files you need,** since Apple deletes them after 30 days. They, and the errors, can have private data of your team, so keep them out of public logs.
- **To change a workflow,** read it, change its actions or a start condition, and send all of that back with `UpdateCiWorkflowAsync`. Set `IsEnabled` to `false` to stop one. Deleting a workflow or a product deletes its builds too, for good.

### Users and access

Nobody joins your team until they accept an invitation, which Apple sends by email. This invites a developer who sees a single app. When you run it again, it doesn't send a second invitation while the first one is open:

```csharp
var email = "new.developer@example.com";

// 1. Stop if this person is on the team. The filters also match a part of an address, so compare it.
var users = await client.ListUsersAsync(new AppStoreConnectQuery().Filter("username", email).Limit(200));

await foreach (var user in client.EnumerateResourcesAsync(users))
{
    if (string.Equals(user.Attributes?.Username, email, StringComparison.OrdinalIgnoreCase))
    {
        return;
    }
}

// 2. An invitation is open for three days. Cancel one that expired, to make room for another.
var isInvited = false;
var invitations = await client.ListUserInvitationsAsync(new AppStoreConnectQuery().Filter("email", email).Limit(200));

await foreach (var invitation in client.EnumerateResourcesAsync(invitations))
{
    if (!string.Equals(invitation.Attributes?.Email, email, StringComparison.OrdinalIgnoreCase))
    {
        continue;
    }

    if (invitation.Attributes!.ExpirationDate <= DateTimeOffset.UtcNow)
    {
        await client.DeleteUserInvitationAsync(invitation.Id);
    }
    else
    {
        isInvited = true;
    }
}

// 3. Invite them.
if (!isInvited)
{
    await client.CreateUserInvitationAsync(new UserInvitationCreateRequest
    {
        Data = new UserInvitationCreateRequestData
        {
            Attributes = new UserInvitationCreateRequestDataAttributes
            {
                Email = email,
                FirstName = "New",
                LastName = "Developer",
                Roles = [UserRole.Developer],
                AllAppsVisible = false // They see only the apps below.
            },
            Relationships = new UserInvitationCreateRequestDataRelationships
            {
                VisibleApps = RelationshipDeclarationList.To("apps", appId)
            }
        }
    });
}
```

- **Someone can accept with another Apple Account.** Their `Username` is then not the address you invited, and running this again would invite them again. So keep a record of whom you invited.
- **Some people see all your apps,** whatever you send: an Admin, someone with the Finance role, anyone with `ProvisioningAllowed`, who can use certificates, identifiers and profiles, and anyone with access to reports. Apple deprecated that last one, so it reads as `UserRole._Unmapped`.
- **To change which apps a user sees,** use `AddVisibleAppsToUserAsync` or `RemoveVisibleAppsFromUserAsync`, which leave the other apps alone. `ReplaceVisibleAppsForUserAsync` replaces the whole list, so they lose every app you leave out. The `Roles` in `UpdateUserAsync` replace all roles too. If someone has `UserRole._Unmapped`, change their roles in App Store Connect, since a list without it takes that role away.
- **`DeleteUserAsync` removes someone from the team.** Apple says it can take up to 10 minutes. To undo it, invite them again.
- **To see who submitted an app for review,** add `submittedByActor` to the `include` of a review submission, and read it as an `Actor`. It can also be an API key.
- **Users, invitations and actors are personal data.** They have names and email addresses.

### Game Center

Achievements, leaderboards, leaderboard sets, activities and challenges belong to a game's Game Center detail, or to a group of games that share them. `CreateGameCenterDetailAsync` enables Game Center for an app, and `GetGameCenterDetailForAppAsync` finds the detail of one that has it.

The name, descriptions and image that players see of an achievement are in a version, which goes through App Review as one unit. The points, and whether players see it before they earn it, are on the achievement itself. You create the first version together with the achievement: give it an ID of your own in `Included`, and point at that ID.

```csharp
var detail = await client.GetGameCenterDetailForAppAsync(appId);

var achievement = await client.CreateGameCenterAchievementAsync(new GameCenterAchievementV2CreateRequest
{
    Data = new GameCenterAchievementV2CreateRequestData
    {
        Attributes = new GameCenterAchievementV2CreateRequestDataAttributes
        {
            ReferenceName = "Perfect milk",
            VendorIdentifier = "com.example.coffee.perfectmilk",
            Points = 10,
            ShowBeforeEarned = true,
            Repeatable = false
        },
        Relationships = new GameCenterAchievementV2CreateRequestDataRelationships
        {
            GameCenterDetail = RelationshipDeclaration.To("gameCenterDetails", detail.Data.Id),
            Versions = RelationshipDeclarationList.To("gameCenterAchievementVersions", "${version1}")
        }
    },
    Included = [new GameCenterAchievementVersionV2InlineCreate { Id = "${version1}" }]
});

var versions = await client.ListVersionsForGameCenterAchievementAsync(achievement.Data.Id);

var localization = await client.CreateGameCenterAchievementLocalizationAsync(new GameCenterAchievementLocalizationV2CreateRequest
{
    Data = new GameCenterAchievementLocalizationV2CreateRequestData
    {
        Attributes = new GameCenterAchievementLocalizationV2CreateRequestDataAttributes
        {
            Locale = "en-US",
            Name = "Perfect milk",
            BeforeEarnedDescription = "Steam milk to the perfect texture.",
            AfterEarnedDescription = "You steamed milk to the perfect texture."
        },
        Relationships = new GameCenterAchievementLocalizationV2CreateRequestDataRelationships
        {
            Version = RelationshipDeclaration.To("gameCenterAchievementVersions", versions.Data[0].Id)
        }
    }
});
```

Give the localization an image with `CreateGameCenterAchievementImageAsync`, `UploadAssetAsync` and `UpdateGameCenterAchievementImageAsync`, then submit the version for review as above, through the item's `GameCenterAchievementVersion`. To change what players see later, create another version.

Leaderboards, leaderboard sets, activities and challenges work the same way. Before you can submit an activity or a challenge, its version also needs a default image of its own, besides at least one localization.

Matchmaking is different. Rule sets and queues belong to your development team rather than to a game. Start with `CreateGameCenterMatchmakingRuleSetAsync`.

### Deprecated endpoints

When Apple deprecates an endpoint or a type, this library keeps it working and marks it `[Obsolete]`, with a message that names the replacement wherever Apple gives one. A build that uses one shows a CS0618 warning.

| Deprecated | Use instead |
|---|---|
| `CreateInAppPurchaseLocalizationAsync` and the other v1 in-app purchase localization methods | `CreateInAppPurchaseLocalizationV2Async` and its siblings, against a version |
| `CreateInAppPurchaseImageAsync` and the other v1 in-app purchase image methods | `CreateInAppPurchaseImageV2Async` and its siblings, against a version |
| `CreateSubscriptionLocalizationAsync`, `CreateSubscriptionImageAsync`, `CreateSubscriptionGroupLocalizationAsync`, and their siblings | The matching `...V2Async` methods, against a subscription or subscription group version |
| `ListLocalizationsForInAppPurchaseAsync`, `ListImagesForInAppPurchaseAsync` | `ListLocalizationsForInAppPurchaseVersionAsync`, `ListImagesForInAppPurchaseVersionAsync` |
| `ListLocalizationsForSubscriptionAsync`, `ListImagesForSubscriptionAsync`, `ListLocalizationsForSubscriptionGroupAsync` | `ListLocalizationsForSubscriptionVersionAsync`, `ListImagesForSubscriptionVersionAsync`, `ListLocalizationsForSubscriptionGroupVersionAsync` |
| `CreateInAppPurchaseSubmissionAsync`, `CreateSubscriptionSubmissionAsync`, `CreateSubscriptionGroupSubmissionAsync` | A review submission, as above |
| `CreateSubscriptionAvailabilityAsync`, `GetSubscriptionAvailabilityAsync`, `ListAvailableTerritoriesForSubscriptionAvailabilityAsync`, `GetAvailabilityForSubscriptionAsync` | The `SubscriptionPlanAvailability` methods, such as `CreateSubscriptionPlanAvailabilityAsync` and `ListPlanAvailabilitiesForSubscriptionAsync` |
| `AgeRatingDeclarationFrequency.InfrequentOrMild`, `AgeRatingDeclarationFrequency.FrequentOrIntense` | `Infrequent`, `Frequent`. Apple can still return the old values for an older declaration. |

Apple named no replacement for these, which are marked the same way:

- `BetaTesterInvitationCreateRequestDataRelationships.BetaTester`.
- `ListTerritoriesForAppTagAsync`.
- `SalesReportType.Installs`, and the sub types only it uses: `SummaryInstallType`, `SummaryTerritory` and `SummaryChannel`. Apple stopped generating this report on November 4, 2026, and you can still download the ones from before.

### Error Handling

Any non-success response throws an `APIException`, which carries the status code and Apple's parsed `Errors` array. Compare `ErrorDetail.Code` by prefix rather than by exact match, since Apple appends more specific suffixes.

```csharp
try
{
    var response = await client.ListAppsAsync();
}
catch (APIException ex)
{
    Console.WriteLine($"HTTP {ex.HttpStatusCode}");

    foreach (var error in ex.Errors ?? [])
    {
        Console.WriteLine($"{error.Code}: {error.Detail}");
    }

    // Rate-limit information from the failed response itself
    Console.WriteLine(ex.RateLimit?.UserHourRemaining);
}
```

`client.LastRateLimit` carries the same information from the most recent response, successful or not, and is `null` when that response carried no `X-Rate-Limit` header. It is client-wide state, so read it right after the call you care about, or prefer `APIException.RateLimit` on the failure path.

## Using with Dependency Injection

`AppStoreConnectAPIClient` is thread-safe and meant to be registered as a singleton. Construct it directly. The `HttpClient` it creates for itself sets `PooledConnectionLifetime` to five minutes, so pooled connections are dropped and DNS is resolved again on that cycle. That is the stale-DNS problem `IHttpClientFactory` is usually brought in to solve. The DI container disposes the client at shutdown, and the client disposes the `HttpClient` it owns.

```csharp
builder.Services.AddSingleton(_ =>
{
    var privateKey = File.ReadAllText("/path/to/AuthKey_ABCDEFGHIJ.p8");

    return new AppStoreConnectAPIClient(
        privateKey,
        keyId: "ABCDEFGHIJ",
        issuerId: "99b16628-15e4-4668-972b-eeff55eeff55"
    );
});
```

Reach for `IHttpClientFactory` when you want your own handlers in the chain, such as logging, retries, or a proxy. Register a typed client so the factory owns the `HttpClient` and rotates its handlers for you. Typed clients are transient by default, which costs nothing here: the client holds no state between requests. If the custom handlers aren't worth the extra wiring, stay with the singleton above.

```csharp
builder.Services.AddHttpClient<AppStoreConnectAPIClient>()
    .AddTypedClient(httpClient =>
    {
        var privateKey = File.ReadAllText("/path/to/AuthKey_ABCDEFGHIJ.p8");

        return new AppStoreConnectAPIClient(
            privateKey,
            keyId: "ABCDEFGHIJ",
            issuerId: "99b16628-15e4-4668-972b-eeff55eeff55",
            httpClient: httpClient
        );
    });
```

A client handed an `HttpClient` never disposes it, so the factory keeps that lifetime. What doesn't work is calling `IHttpClientFactory.CreateClient` inside an `AddSingleton` factory and holding on to the result. The captured client pins one handler chain for the life of the process, and the connection recycling you registered the factory for never happens.

## Coverage

This covers every operation of version 4.6.1 of the App Store Connect API that isn't deprecated. Of the deprecated ones, it has only those that Apple deprecated after this library had them. What stays out is mostly the older version of Game Center, and the screenshots and previews that the [App Asset Library](#app-asset-library) replaced.
