using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to rename a treatment, or to change its app icon.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatmentupdaterequest"/>
public sealed class AppStoreVersionExperimentTreatmentUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppStoreVersionExperimentTreatmentUpdateRequestData Data { get; set; }
}
