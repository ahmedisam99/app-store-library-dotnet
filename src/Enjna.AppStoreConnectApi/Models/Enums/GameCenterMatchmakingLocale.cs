using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The language and region of a player in a sample match request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingtestrequestinlinecreate/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GameCenterMatchmakingLocale>))]
public enum GameCenterMatchmakingLocale
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Arabic.
    /// </summary>
    [EnumMember(Value = "AR-SA")]
    ArSa,

    /// <summary>
    /// Catalan.
    /// </summary>
    [EnumMember(Value = "CA-ES")]
    CaEs,

    /// <summary>
    /// Czech.
    /// </summary>
    [EnumMember(Value = "CS-CZ")]
    CsCz,

    /// <summary>
    /// Danish.
    /// </summary>
    [EnumMember(Value = "DA-DK")]
    DaDk,

    /// <summary>
    /// German.
    /// </summary>
    [EnumMember(Value = "DE-DE")]
    DeDe,

    /// <summary>
    /// Greek.
    /// </summary>
    [EnumMember(Value = "EL-GR")]
    ElGr,

    /// <summary>
    /// English, in Australia.
    /// </summary>
    [EnumMember(Value = "EN-AU")]
    EnAu,

    /// <summary>
    /// English, in the United Kingdom.
    /// </summary>
    [EnumMember(Value = "EN-GB")]
    EnGb,

    /// <summary>
    /// English, in the United States.
    /// </summary>
    [EnumMember(Value = "EN-US")]
    EnUs,

    /// <summary>
    /// English, in the Cayman Islands.
    /// </summary>
    [EnumMember(Value = "EN-KY")]
    EnKy,

    /// <summary>
    /// Spanish, in Spain.
    /// </summary>
    [EnumMember(Value = "ES-ES")]
    EsEs,

    /// <summary>
    /// Spanish, in Mexico.
    /// </summary>
    [EnumMember(Value = "ES-MX")]
    EsMx,

    /// <summary>
    /// Finnish.
    /// </summary>
    [EnumMember(Value = "FI-FI")]
    FiFi,

    /// <summary>
    /// French, in Canada.
    /// </summary>
    [EnumMember(Value = "FR-CA")]
    FrCa,

    /// <summary>
    /// French, in France.
    /// </summary>
    [EnumMember(Value = "FR-FR")]
    FrFr,

    /// <summary>
    /// Hindi.
    /// </summary>
    [EnumMember(Value = "HI-IN")]
    HiIn,

    /// <summary>
    /// Croatian.
    /// </summary>
    [EnumMember(Value = "HR-HR")]
    HrHr,

    /// <summary>
    /// Hungarian.
    /// </summary>
    [EnumMember(Value = "HU-HU")]
    HuHu,

    /// <summary>
    /// Indonesian.
    /// </summary>
    [EnumMember(Value = "ID-ID")]
    IdId,

    /// <summary>
    /// Italian.
    /// </summary>
    [EnumMember(Value = "IT-IT")]
    ItIt,

    /// <summary>
    /// Hebrew.
    /// </summary>
    [EnumMember(Value = "IW-IL")]
    IwIl,

    /// <summary>
    /// Japanese.
    /// </summary>
    [EnumMember(Value = "JA-JP")]
    JaJp,

    /// <summary>
    /// Korean.
    /// </summary>
    [EnumMember(Value = "KO-KR")]
    KoKr,

    /// <summary>
    /// Malay.
    /// </summary>
    [EnumMember(Value = "MS-MY")]
    MsMy,

    /// <summary>
    /// Dutch.
    /// </summary>
    [EnumMember(Value = "NL-NL")]
    NlNl,

    /// <summary>
    /// Norwegian.
    /// </summary>
    [EnumMember(Value = "NO-NO")]
    NoNo,

    /// <summary>
    /// Polish.
    /// </summary>
    [EnumMember(Value = "PL-PL")]
    PlPl,

    /// <summary>
    /// Portuguese, in Brazil.
    /// </summary>
    [EnumMember(Value = "PT-BR")]
    PtBr,

    /// <summary>
    /// Portuguese, in Portugal.
    /// </summary>
    [EnumMember(Value = "PT-PT")]
    PtPt,

    /// <summary>
    /// Romanian.
    /// </summary>
    [EnumMember(Value = "RO-RO")]
    RoRo,

    /// <summary>
    /// Russian.
    /// </summary>
    [EnumMember(Value = "RU-RU")]
    RuRu,

    /// <summary>
    /// Slovak.
    /// </summary>
    [EnumMember(Value = "SK-SK")]
    SkSk,

    /// <summary>
    /// Swedish.
    /// </summary>
    [EnumMember(Value = "SV-SE")]
    SvSe,

    /// <summary>
    /// Thai.
    /// </summary>
    [EnumMember(Value = "TH-TH")]
    ThTh,

    /// <summary>
    /// Turkish.
    /// </summary>
    [EnumMember(Value = "TR-TR")]
    TrTr,

    /// <summary>
    /// Ukrainian.
    /// </summary>
    [EnumMember(Value = "UK-UA")]
    UkUa,

    /// <summary>
    /// Chinese, in mainland China.
    /// </summary>
    [EnumMember(Value = "ZH-CN")]
    ZhCn,

    /// <summary>
    /// Chinese, in Taiwan.
    /// </summary>
    [EnumMember(Value = "ZH-TW")]
    ZhTw,

    /// <summary>
    /// Chinese, in Hong Kong.
    /// </summary>
    [EnumMember(Value = "ZH-HK")]
    ZhHk
}
