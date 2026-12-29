using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where an app encryption declaration sits in Apple's review.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationstate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppEncryptionDeclarationState>))]
public enum AppEncryptionDeclarationState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Apple approved the declaration, so you can attach it to a build.
    /// </summary>
    [EnumMember(Value = "APPROVED")]
    Approved,

    /// <summary>
    /// The declaration isn't valid.
    /// </summary>
    [EnumMember(Value = "INVALID")]
    Invalid,

    /// <summary>
    /// The declaration has expired.
    /// </summary>
    [EnumMember(Value = "EXPIRED")]
    Expired,

    /// <summary>
    /// Apple is reviewing the declaration.
    /// </summary>
    [EnumMember(Value = "IN_REVIEW")]
    InReview,

    /// <summary>
    /// Apple rejected the declaration.
    /// </summary>
    [EnumMember(Value = "REJECTED")]
    Rejected,

    /// <summary>
    /// You created the declaration, and Apple hasn't started to review it.
    /// </summary>
    [EnumMember(Value = "CREATED")]
    Created
}
