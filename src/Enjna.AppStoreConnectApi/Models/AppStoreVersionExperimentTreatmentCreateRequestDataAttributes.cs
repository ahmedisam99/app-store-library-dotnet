using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds a treatment to an App Store version experiment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatmentcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreVersionExperimentTreatmentCreateRequestDataAttributes
{
    /// <summary>
    /// The name that you know the treatment by in App Store Connect and App Analytics. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The name of the app icon that the treatment shows, or <c>null</c> for the icon of the app.
    /// It has to be an alternate icon in the build that is on the App Store. People who download
    /// the app from the treatment also see that icon on their device.
    /// </summary>
    [JsonPropertyName("appIconName")]
    public string? AppIconName { get; set; }
}
