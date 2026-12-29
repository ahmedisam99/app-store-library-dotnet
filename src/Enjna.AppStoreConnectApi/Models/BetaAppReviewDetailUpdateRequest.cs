using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change what App Review has to know to test the beta builds of an
/// app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappreviewdetailupdaterequest"/>
public sealed class BetaAppReviewDetailUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BetaAppReviewDetailUpdateRequestData Data { get; set; }
}
