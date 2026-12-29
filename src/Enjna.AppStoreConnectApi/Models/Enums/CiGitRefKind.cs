using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What a Git reference is.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cigitrefkind"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiGitRefKind>))]
public enum CiGitRefKind
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A branch.
    /// </summary>
    [EnumMember(Value = "BRANCH")]
    Branch,

    /// <summary>
    /// A tag.
    /// </summary>
    [EnumMember(Value = "TAG")]
    Tag
}
