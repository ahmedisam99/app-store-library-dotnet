using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that declares the encryption in an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationcreaterequest/data-data.dictionary"/>
public sealed class AppEncryptionDeclarationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appEncryptionDeclarations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appEncryptionDeclarations";

    /// <summary>
    /// The attributes that describe the declaration to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppEncryptionDeclarationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppEncryptionDeclarationCreateRequestDataRelationships Relationships { get; set; }
}
