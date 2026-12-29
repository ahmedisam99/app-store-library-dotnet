using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How the checksum of a file is computed.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/checksumalgorithm"/>
[JsonConverter(typeof(JsonEnumMemberConverter<ChecksumAlgorithm>))]
public enum ChecksumAlgorithm
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// MD5.
    /// </summary>
    [EnumMember(Value = "MD5")]
    Md5,

    /// <summary>
    /// SHA-256.
    /// </summary>
    [EnumMember(Value = "SHA_256")]
    Sha256
}
