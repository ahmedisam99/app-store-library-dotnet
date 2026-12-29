using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What changed files do to a start condition.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cifilesandfoldersrule"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiFilesAndFoldersRuleMode>))]
public enum CiFilesAndFoldersRuleMode
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Start a build only if a changed file matches.
    /// </summary>
    [EnumMember(Value = "START_IF_ANY_FILE_MATCHES")]
    StartIfAnyFileMatches,

    /// <summary>
    /// Start a build unless every changed file matches.
    /// </summary>
    [EnumMember(Value = "DO_NOT_START_IF_ALL_FILES_MATCH")]
    DoNotStartIfAllFilesMatch
}
