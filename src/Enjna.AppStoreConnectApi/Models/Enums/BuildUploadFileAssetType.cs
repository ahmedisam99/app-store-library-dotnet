using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What a file of a build upload is.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadfile/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<BuildUploadFileAssetType>))]
public enum BuildUploadFileAssetType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The build itself, as an <c>.ipa</c> or <c>.pkg</c> file.
    /// </summary>
    [EnumMember(Value = "ASSET")]
    Asset,

    /// <summary>
    /// A description of the build. Apple doesn't say what goes in it, or when an upload needs one.
    /// </summary>
    [EnumMember(Value = "ASSET_DESCRIPTION")]
    AssetDescription,

    /// <summary>
    /// Apple doesn't say what this is, or when an upload needs one.
    /// </summary>
    [EnumMember(Value = "ASSET_SPI")]
    AssetSpi
}
