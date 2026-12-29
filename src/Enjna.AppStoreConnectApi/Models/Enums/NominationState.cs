using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether Apple has a nomination.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/nomination/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<NominationState>))]
public enum NominationState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Only your team sees it.
    /// </summary>
    [EnumMember(Value = "DRAFT")]
    Draft,

    /// <summary>
    /// Apple has it. You can still change it, but not its type or its apps.
    /// </summary>
    [EnumMember(Value = "SUBMITTED")]
    Submitted,

    /// <summary>
    /// You put it away for good. You can delete it, but not change or restore it.
    /// </summary>
    [EnumMember(Value = "ARCHIVED")]
    Archived
}
