using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Retention Message Versions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessageversion/attributes-data.dictionary"/>
public sealed class RetentionMessageVersionAttributes
{
    /// <summary>
    /// Where the version sits in the App Review workflow.
    /// </summary>
    [JsonPropertyName("state")]
    public RetentionMessageVersionState? State { get; set; }
}
