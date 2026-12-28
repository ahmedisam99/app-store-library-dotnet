# App Store Library for .NET

Two independent NuGet packages for Apple's App Store APIs. Each has its own version, and neither depends on the other, so install whichever you need.

| Package | For | Guide |
| --- | --- | --- |
| [`Enjna.AppStoreServerLibrary`](https://www.nuget.org/packages/Enjna.AppStoreServerLibrary) | The [App Store Server API](https://developer.apple.com/documentation/appstoreserverapi), [App Store Server Notifications](https://developer.apple.com/documentation/appstoreservernotifications), the [Retention Messaging API](https://developer.apple.com/documentation/retentionmessaging), and the [Advanced Commerce API](https://developer.apple.com/documentation/advancedcommerceapi): look up and verify purchases, handle notifications, and sign offers | [Read it](src/Enjna.AppStoreServerLibrary/README.md) |
| [`Enjna.AppStoreConnectApi`](https://www.nuget.org/packages/Enjna.AppStoreConnectApi) | The [App Store Connect API](https://developer.apple.com/documentation/appstoreconnectapi): manage apps, in-app purchases, subscriptions, TestFlight, customer reviews and reports | [Read it](src/Enjna.AppStoreConnectApi/README.md) |

```bash
dotnet add package Enjna.AppStoreServerLibrary
dotnet add package Enjna.AppStoreConnectApi
```

Both need .NET 8.0 or later. The two APIs use different keys, and neither key works on the other API. Each guide explains how to get its own.

The [API reference](https://ahmedisam99.github.io/app-store-library-dotnet/) lists every type and method.

## Contributing

[`AGENTS.md`](AGENTS.md) holds the working rules, for people and agents alike, and [`docs/`](docs/README.md) the decisions behind the code.

> This is a community-maintained project and is not affiliated with Apple. For official App Store Server libraries, see [Swift](https://github.com/apple/app-store-server-library-swift), [Node.js](https://github.com/apple/app-store-server-library-node), [Python](https://github.com/apple/app-store-server-library-python), and [Java](https://github.com/apple/app-store-server-library-java).
