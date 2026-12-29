using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that starts the upload of a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BuildUploadCreateRequestDataAttributes
{
    /// <summary>
    /// The version number of the app, such as <c>1.4.0</c>. It is the
    /// <c>CFBundleShortVersionString</c> in the <c>Info.plist</c> of the build. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("cfBundleShortVersionString")]
    public required string CfBundleShortVersionString { get; set; }

    /// <summary>
    /// The build number, such as <c>57</c>. It is the <c>CFBundleVersion</c> in the
    /// <c>Info.plist</c> of the build. This attribute is required.
    /// </summary>
    [JsonPropertyName("cfBundleVersion")]
    public required string CfBundleVersion { get; set; }

    /// <summary>
    /// The platform of the build. This attribute is required.
    /// </summary>
    [JsonPropertyName("platform")]
    public required Platform Platform { get; set; }
}
