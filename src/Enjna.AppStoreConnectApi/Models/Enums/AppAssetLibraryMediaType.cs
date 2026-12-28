using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether a placement shows an image or a video.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibrarymediatype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppAssetLibraryMediaType>))]
public enum AppAssetLibraryMediaType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The placement shows an image.
    /// </summary>
    [EnumMember(Value = "IMAGE")]
    Image,

    /// <summary>
    /// The placement shows a video.
    /// </summary>
    [EnumMember(Value = "VIDEO")]
    Video
}
