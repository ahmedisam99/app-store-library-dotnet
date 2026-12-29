using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to answer the questions that decide the age rating of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ageratingdeclarationupdaterequest"/>
public sealed class AgeRatingDeclarationUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AgeRatingDeclarationUpdateRequestData Data { get; set; }
}
