using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a provisioning profile.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/profilecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class ProfileCreateRequestDataRelationships
{
    /// <summary>
    /// The bundle ID of the app, of type <c>bundleIds</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public required RelationshipDeclaration BundleId { get; set; }

    /// <summary>
    /// The devices the app can run on, of type <c>devices</c>. A development or ad hoc profile
    /// needs at least one.
    /// </summary>
    [JsonPropertyName("devices")]
    public RelationshipDeclarationList? Devices { get; set; }

    /// <summary>
    /// The certificates that can sign the app, of type <c>certificates</c>. A development profile
    /// can have several, and one for the App Store has a single distribution certificate. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("certificates")]
    public required RelationshipDeclarationList Certificates { get; set; }
}
