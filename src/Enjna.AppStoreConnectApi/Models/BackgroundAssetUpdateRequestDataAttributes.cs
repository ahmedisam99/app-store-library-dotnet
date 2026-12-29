using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that archives an asset pack.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BackgroundAssetUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Set this to <c>true</c> to archive the asset pack, which you can't undo. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get => Get<bool>(); set => Set(value); }
}
