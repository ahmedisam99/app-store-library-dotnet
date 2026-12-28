using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a Game Center activity.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivitycreaterequest"/>
public sealed class GameCenterActivityCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterActivityCreateRequestData Data { get; set; }

    /// <summary>
    /// The version the <c>versions</c> relationship of this request points at. Create the activity
    /// and its first version in one request by listing the version here.
    /// </summary>
    [JsonPropertyName("included")]
    public GameCenterActivityVersionInlineCreate[]? Included { get; set; }
}
