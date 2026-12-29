using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The format of a file of a build upload, as a uniform type identifier.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadfile/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<BuildUploadFileUti>))]
public enum BuildUploadFileUti
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A binary property list.
    /// </summary>
    [EnumMember(Value = "com.apple.binary-property-list")]
    BinaryPropertyList,

    /// <summary>
    /// An <c>.ipa</c> file, which has an app for iOS, tvOS or visionOS.
    /// </summary>
    [EnumMember(Value = "com.apple.ipa")]
    Ipa,

    /// <summary>
    /// A <c>.pkg</c> file, which has an app for macOS.
    /// </summary>
    [EnumMember(Value = "com.apple.pkg")]
    Pkg,

    /// <summary>
    /// An XML property list.
    /// </summary>
    [EnumMember(Value = "com.apple.xml-property-list")]
    XmlPropertyList,

    /// <summary>
    /// A ZIP archive.
    /// </summary>
    [EnumMember(Value = "com.pkware.zip-archive")]
    ZipArchive
}
