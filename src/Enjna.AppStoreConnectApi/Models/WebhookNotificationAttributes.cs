using System;
using System.Linq;
using System.Text.Json;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The details of an event that App Store Connect sent to the URL of a webhook. Each kind of event
/// has only some of them, and the rest are <c>null</c>.
/// </summary>
/// <remarks>
/// The states are Apple's own strings, since they come from a different enum for each kind of event.
/// Compare them with the values Apple documents, such as <c>READY_FOR_DISTRIBUTION</c>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhook-events"/>
public sealed class WebhookNotificationAttributes
{
    internal WebhookNotificationAttributes(JsonElement attributes)
    {
        Timestamp = Text("timestamp") is not null
            && WebhookNotification.Member(attributes, "timestamp") is { } timestamp
            && timestamp.TryGetDateTimeOffset(out var date)
                ? date
                : null;
        NewValue = Text("newValue");
        OldValue = Text("oldValue");
        NewState = Text("newState");
        OldState = Text("oldState");
        NewExternalBuildState = Text("newExternalBuildState");
        OldExternalBuildState = Text("oldExternalBuildState");
        AppId = Text("appId");
        Available = WebhookNotification.Member(attributes, "available")?.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => null
        };
        Territories = WebhookNotification.Member(attributes, "territories") is { ValueKind: JsonValueKind.Array } territories
            ? territories.EnumerateArray().Select(territory => WebhookNotification.Text(territory)).OfType<string>().ToArray()
            : null;

        string? Text(string name) => WebhookNotification.Text(WebhookNotification.Member(attributes, name));
    }

    /// <summary>
    /// When it happened. Apple's example of a
    /// <see cref="WebhookEventType.BuildUploadStateUpdated"/> has none.
    /// </summary>
    public DateTimeOffset? Timestamp { get; }

    /// <summary>
    /// The new state of an App Store version, which is one of <see cref="AppVersionState"/>. Only
    /// an <see cref="WebhookEventType.AppStoreVersionAppVersionStateUpdated"/> has it.
    /// </summary>
    public string? NewValue { get; }

    /// <summary>
    /// The state an App Store version had before. Only an
    /// <see cref="WebhookEventType.AppStoreVersionAppVersionStateUpdated"/> has it.
    /// </summary>
    public string? OldValue { get; }

    /// <summary>
    /// The new state of a build upload or of an asset pack version. These events have it:
    /// <see cref="WebhookEventType.BuildUploadStateUpdated"/> (one of <see cref="BuildUploadState"/>),
    /// <see cref="WebhookEventType.BackgroundAssetVersionStateUpdated"/>
    /// (<see cref="BackgroundAssetVersionState"/>),
    /// <see cref="WebhookEventType.BackgroundAssetVersionExternalBetaReleaseStateUpdated"/>
    /// (<see cref="BackgroundAssetVersionExternalBetaReleaseState"/>) and
    /// <see cref="WebhookEventType.BackgroundAssetVersionAppStoreReleaseStateUpdated"/>
    /// (<see cref="BackgroundAssetVersionAppStoreReleaseState"/>).
    /// </summary>
    public string? NewState { get; }

    /// <summary>
    /// The state it had before. The events that have <see cref="NewState"/> have it, except that
    /// Apple's example of a <see cref="WebhookEventType.BuildUploadStateUpdated"/> has none.
    /// </summary>
    public string? OldState { get; }

    /// <summary>
    /// The new state of a build in external testing, which is one of
    /// <see cref="ExternalBetaState"/>. Only a
    /// <see cref="WebhookEventType.BuildBetaDetailExternalBuildStateUpdated"/> has it.
    /// </summary>
    public string? NewExternalBuildState { get; }

    /// <summary>
    /// The state a build had in external testing before. Only a
    /// <see cref="WebhookEventType.BuildBetaDetailExternalBuildStateUpdated"/> has it.
    /// </summary>
    public string? OldExternalBuildState { get; }

    /// <summary>
    /// The ID of the app that an alternative app marketplace distributes. Only the events about
    /// alternative distribution have it.
    /// </summary>
    public string? AppId { get; }

    /// <summary>
    /// Whether an alternative app marketplace can distribute the app in the
    /// <see cref="Territories"/>. These events have it:
    /// <see cref="WebhookEventType.AlternativeDistributionPackageAvailableUpdated"/> and
    /// <see cref="WebhookEventType.AlternativeDistributionTerritoryAvailabilityUpdated"/>.
    /// </summary>
    public bool? Available { get; }

    /// <summary>
    /// The territories that <see cref="Available"/> is about, such as <c>DEU</c>.
    /// </summary>
    public string[]? Territories { get; }
}
