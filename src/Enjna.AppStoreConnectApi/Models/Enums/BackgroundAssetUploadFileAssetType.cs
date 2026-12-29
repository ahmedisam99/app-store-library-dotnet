using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What a file of an asset pack version is.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetuploadfile/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<BackgroundAssetUploadFileAssetType>))]
public enum BackgroundAssetUploadFileAssetType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The asset pack itself, as the <c>.aar</c> file that Apple's packaging tool makes.
    /// </summary>
    [EnumMember(Value = "ASSET")]
    Asset,

    /// <summary>
    /// The manifest of the asset pack, as a JSON file. It is optional. Send it before the asset
    /// pack to have it checked first.
    /// </summary>
    [EnumMember(Value = "MANIFEST")]
    Manifest
}
