using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What is in a file that a build made.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciartifact/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiArtifactFileType>))]
public enum CiArtifactFileType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The Xcode archive.
    /// </summary>
    [EnumMember(Value = "ARCHIVE")]
    Archive,

    /// <summary>
    /// The app or framework, exported from the archive.
    /// </summary>
    [EnumMember(Value = "ARCHIVE_EXPORT")]
    ArchiveExport,

    /// <summary>
    /// The logs.
    /// </summary>
    [EnumMember(Value = "LOG_BUNDLE")]
    LogBundle,

    /// <summary>
    /// The result bundle, which Xcode opens.
    /// </summary>
    [EnumMember(Value = "RESULT_BUNDLE")]
    ResultBundle,

    /// <summary>
    /// What the test action built to run the tests.
    /// </summary>
    [EnumMember(Value = "TEST_PRODUCTS")]
    TestProducts,

    /// <summary>
    /// What <c>xcodebuild</c> built.
    /// </summary>
    [EnumMember(Value = "XCODEBUILD_PRODUCTS")]
    XcodebuildProducts,

    /// <summary>
    /// The Mac app that Apple notarized, with its ticket.
    /// </summary>
    [EnumMember(Value = "STAPLED_NOTARIZED_ARCHIVE")]
    StapledNotarizedArchive
}
