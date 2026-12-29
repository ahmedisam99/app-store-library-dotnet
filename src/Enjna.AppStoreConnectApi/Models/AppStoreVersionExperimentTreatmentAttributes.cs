using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Store Version Experiment Treatments resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatment/attributes-data.dictionary"/>
public sealed class AppStoreVersionExperimentTreatmentAttributes
{
    /// <summary>
    /// The name that you know the treatment by in App Store Connect and App Analytics.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The app icon that the treatment shows, or <c>null</c> if it shows the icon of the app.
    /// </summary>
    [JsonPropertyName("appIcon")]
    public ImageAsset? AppIcon { get; set; }

    /// <summary>
    /// The name of the app icon that the treatment shows, or <c>null</c> for the icon of the app.
    /// It has to be an alternate icon in the build that is on the App Store. People who download
    /// the app from the treatment also see that icon on their device.
    /// </summary>
    [JsonPropertyName("appIconName")]
    public string? AppIconName { get; set; }

    /// <summary>
    /// When you applied the treatment to the product page, or <c>null</c> if you haven't.
    /// </summary>
    [JsonPropertyName("promotedDate")]
    public DateTimeOffset? PromotedDate { get; set; }
}
