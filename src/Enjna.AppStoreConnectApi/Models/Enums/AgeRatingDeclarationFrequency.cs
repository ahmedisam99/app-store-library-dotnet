using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How often an app shows one kind of content.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ageratingdeclaration/attributes-data.dictionary"/>
/// <seealso href="https://developer.apple.com/help/app-store-connect/reference/app-information/age-ratings-values-and-definitions"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AgeRatingDeclarationFrequency>))]
public enum AgeRatingDeclarationFrequency
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The app never shows it.
    /// </summary>
    [EnumMember(Value = "NONE")]
    None,

    /// <summary>
    /// The app shows it rarely, or in a mild form. Apple can still return this for an older
    /// declaration.
    /// </summary>
    [Obsolete("Apple deprecated this value in App Store Connect API 4.1. Use Infrequent instead.")]
    [EnumMember(Value = "INFREQUENT_OR_MILD")]
    InfrequentOrMild,

    /// <summary>
    /// The app shows it often, or in an intense form. Apple can still return this for an older
    /// declaration.
    /// </summary>
    [Obsolete("Apple deprecated this value in App Store Connect API 4.1. Use Frequent instead.")]
    [EnumMember(Value = "FREQUENT_OR_INTENSE")]
    FrequentOrIntense,

    /// <summary>
    /// The app shows it rarely.
    /// </summary>
    [EnumMember(Value = "INFREQUENT")]
    Infrequent,

    /// <summary>
    /// The app shows it often.
    /// </summary>
    [EnumMember(Value = "FREQUENT")]
    Frequent
}
