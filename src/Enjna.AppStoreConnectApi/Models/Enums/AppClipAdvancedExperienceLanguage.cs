using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A language of an advanced App Clip experience. It has no region, unlike the locales of the other
/// resources.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperiencelanguage"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppClipAdvancedExperienceLanguage>))]
public enum AppClipAdvancedExperienceLanguage
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Arabic.
    /// </summary>
    [EnumMember(Value = "AR")]
    Ar,

    /// <summary>
    /// Catalan.
    /// </summary>
    [EnumMember(Value = "CA")]
    Ca,

    /// <summary>
    /// Czech.
    /// </summary>
    [EnumMember(Value = "CS")]
    Cs,

    /// <summary>
    /// Danish.
    /// </summary>
    [EnumMember(Value = "DA")]
    Da,

    /// <summary>
    /// German.
    /// </summary>
    [EnumMember(Value = "DE")]
    De,

    /// <summary>
    /// Greek.
    /// </summary>
    [EnumMember(Value = "EL")]
    El,

    /// <summary>
    /// English.
    /// </summary>
    [EnumMember(Value = "EN")]
    En,

    /// <summary>
    /// Spanish.
    /// </summary>
    [EnumMember(Value = "ES")]
    Es,

    /// <summary>
    /// Finnish.
    /// </summary>
    [EnumMember(Value = "FI")]
    Fi,

    /// <summary>
    /// French.
    /// </summary>
    [EnumMember(Value = "FR")]
    Fr,

    /// <summary>
    /// Hebrew.
    /// </summary>
    [EnumMember(Value = "HE")]
    He,

    /// <summary>
    /// Hindi.
    /// </summary>
    [EnumMember(Value = "HI")]
    Hi,

    /// <summary>
    /// Croatian.
    /// </summary>
    [EnumMember(Value = "HR")]
    Hr,

    /// <summary>
    /// Hungarian.
    /// </summary>
    [EnumMember(Value = "HU")]
    Hu,

    /// <summary>
    /// Indonesian.
    /// </summary>
    [EnumMember(Value = "ID")]
    Id,

    /// <summary>
    /// Italian.
    /// </summary>
    [EnumMember(Value = "IT")]
    It,

    /// <summary>
    /// Japanese.
    /// </summary>
    [EnumMember(Value = "JA")]
    Ja,

    /// <summary>
    /// Korean.
    /// </summary>
    [EnumMember(Value = "KO")]
    Ko,

    /// <summary>
    /// Malay.
    /// </summary>
    [EnumMember(Value = "MS")]
    Ms,

    /// <summary>
    /// Dutch.
    /// </summary>
    [EnumMember(Value = "NL")]
    Nl,

    /// <summary>
    /// Norwegian.
    /// </summary>
    [EnumMember(Value = "NO")]
    No,

    /// <summary>
    /// Polish.
    /// </summary>
    [EnumMember(Value = "PL")]
    Pl,

    /// <summary>
    /// Portuguese.
    /// </summary>
    [EnumMember(Value = "PT")]
    Pt,

    /// <summary>
    /// Romanian.
    /// </summary>
    [EnumMember(Value = "RO")]
    Ro,

    /// <summary>
    /// Russian.
    /// </summary>
    [EnumMember(Value = "RU")]
    Ru,

    /// <summary>
    /// Slovak.
    /// </summary>
    [EnumMember(Value = "SK")]
    Sk,

    /// <summary>
    /// Swedish.
    /// </summary>
    [EnumMember(Value = "SV")]
    Sv,

    /// <summary>
    /// Thai.
    /// </summary>
    [EnumMember(Value = "TH")]
    Th,

    /// <summary>
    /// Turkish.
    /// </summary>
    [EnumMember(Value = "TR")]
    Tr,

    /// <summary>
    /// Ukrainian.
    /// </summary>
    [EnumMember(Value = "UK")]
    Uk,

    /// <summary>
    /// Vietnamese.
    /// </summary>
    [EnumMember(Value = "VI")]
    Vi,

    /// <summary>
    /// Chinese.
    /// </summary>
    [EnumMember(Value = "ZH")]
    Zh
}
