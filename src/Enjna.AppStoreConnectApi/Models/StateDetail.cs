using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// Something App Store Connect has to say about the state of a resource, such as a validation
/// error.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/statedetail"/>
public sealed class StateDetail
{
    /// <summary>
    /// The code that identifies the kind of detail.
    /// </summary>
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    /// <summary>
    /// A human-readable explanation of the detail.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
