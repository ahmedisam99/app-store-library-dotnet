using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a treatment of an App Store version experiment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatmentupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreVersionExperimentTreatmentUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name that you know the treatment by in App Store Connect and App Analytics.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The name of the app icon that the treatment shows. It has to be an alternate icon in the
    /// build that is on the App Store. People who download the app from the treatment also see that
    /// icon on their device.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("appIconName")]
    public string? AppIconName { get => Get<string?>(); set => Set(value); }
}
