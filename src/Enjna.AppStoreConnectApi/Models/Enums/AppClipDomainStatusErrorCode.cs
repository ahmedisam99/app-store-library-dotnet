using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Why App Store Connect couldn't verify a domain of an App Clip.
/// </summary>
/// <remarks>
/// Apple lists these values without describing them, so the descriptions here only spell out their
/// names. The association file is the <c>apple-app-site-association</c> file that the server of the
/// domain hosts.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdomainstatus/attributes-data.dictionary/domains-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppClipDomainStatusErrorCode>))]
public enum AppClipDomainStatusErrorCode
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The server of the domain sent an HTTP response that can't be used.
    /// </summary>
    [EnumMember(Value = "BAD_HTTP_RESPONSE")]
    BadHttpResponse,

    /// <summary>
    /// The association file isn't valid JSON.
    /// </summary>
    [EnumMember(Value = "BAD_JSON_CONTENT")]
    BadJsonContent,

    /// <summary>
    /// The signature of the association file isn't valid.
    /// </summary>
    [EnumMember(Value = "BAD_PKCS7_SIGNATURE")]
    BadPkcs7Signature,

    /// <summary>
    /// The association file can't be reached.
    /// </summary>
    [EnumMember(Value = "CANNOT_REACH_AASA_FILE")]
    CannotReachAasaFile,

    /// <summary>
    /// The server redirects to another site, which isn't allowed.
    /// </summary>
    [EnumMember(Value = "CROSS_SITE_REDIRECTS_FORBIDDEN")]
    CrossSiteRedirectsForbidden,

    /// <summary>
    /// The domain can't be looked up.
    /// </summary>
    [EnumMember(Value = "DNS_ERROR")]
    DnsError,

    /// <summary>
    /// The server redirects to an address without HTTPS, which isn't allowed.
    /// </summary>
    [EnumMember(Value = "INSECURE_REDIRECTS_FORBIDDEN")]
    InsecureRedirectsForbidden,

    /// <summary>
    /// A part of the domain is missing in the Associated Domains entitlement.
    /// </summary>
    [EnumMember(Value = "INVALID_ENTITLEMENT_MISSING_SECTION")]
    InvalidEntitlementMissingSection,

    /// <summary>
    /// The domain has a syntax error in the Associated Domains entitlement.
    /// </summary>
    [EnumMember(Value = "INVALID_ENTITLEMENT_SYNTAX_ERROR")]
    InvalidEntitlementSyntaxError,

    /// <summary>
    /// The Associated Domains entitlement has a part that isn't handled.
    /// </summary>
    [EnumMember(Value = "INVALID_ENTITLEMENT_UNHANDLED_SECTION")]
    InvalidEntitlementUnhandledSection,

    /// <summary>
    /// The Associated Domains entitlement has an unknown ID.
    /// </summary>
    [EnumMember(Value = "INVALID_ENTITLEMENT_UNKNOWN_ID")]
    InvalidEntitlementUnknownId,

    /// <summary>
    /// The network failed.
    /// </summary>
    [EnumMember(Value = "NETWORK_ERROR")]
    NetworkError,

    /// <summary>
    /// The network failed for the moment.
    /// </summary>
    [EnumMember(Value = "NETWORK_ERROR_TEMPORARY")]
    NetworkErrorTemporary,

    /// <summary>
    /// Something else went wrong.
    /// </summary>
    [EnumMember(Value = "OTHER_ERROR")]
    OtherError,

    /// <summary>
    /// The server took too long to answer.
    /// </summary>
    [EnumMember(Value = "TIMEOUT")]
    Timeout,

    /// <summary>
    /// The secure connection to the server failed.
    /// </summary>
    [EnumMember(Value = "TLS_ERROR")]
    TlsError,

    /// <summary>
    /// The server redirects too many times.
    /// </summary>
    [EnumMember(Value = "TOO_MANY_REDIRECTS")]
    TooManyRedirects,

    /// <summary>
    /// Something unexpected went wrong.
    /// </summary>
    [EnumMember(Value = "UNEXPECTED_ERROR")]
    UnexpectedError
}
