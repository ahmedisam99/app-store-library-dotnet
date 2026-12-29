using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Infos resource.
/// </summary>
/// <remarks>
/// Apple deprecated its other attributes, such as the age rating of the app. Read the rating in
/// each territory with
/// <see cref="AppStoreConnectAPIClient.ListTerritoryAgeRatingsForAppInfoAsync"/>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfo/attributes-data.dictionary"/>
public sealed class AppInfoAttributes
{
    /// <summary>
    /// Where the app information sits in review, which decides whether you can edit it.
    /// </summary>
    [JsonPropertyName("state")]
    public AppInfoState? State { get; set; }
}
