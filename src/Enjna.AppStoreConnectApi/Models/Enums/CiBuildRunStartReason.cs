using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What started a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildrun/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiBuildRunStartReason>))]
public enum CiBuildRunStartReason
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A branch or a tag changed.
    /// </summary>
    [EnumMember(Value = "GIT_REF_CHANGE")]
    GitRefChange,

    /// <summary>
    /// Someone started it by hand, or through the API.
    /// </summary>
    [EnumMember(Value = "MANUAL")]
    Manual,

    /// <summary>
    /// Someone started an earlier build again.
    /// </summary>
    [EnumMember(Value = "MANUAL_REBUILD")]
    ManualRebuild,

    /// <summary>
    /// A pull request was opened.
    /// </summary>
    [EnumMember(Value = "PULL_REQUEST_OPEN")]
    PullRequestOpen,

    /// <summary>
    /// A pull request changed.
    /// </summary>
    [EnumMember(Value = "PULL_REQUEST_UPDATE")]
    PullRequestUpdate,

    /// <summary>
    /// The schedule of the workflow.
    /// </summary>
    [EnumMember(Value = "SCHEDULE")]
    Schedule
}
