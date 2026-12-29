using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Build Uploads resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildupload/attributes-data.dictionary"/>
public sealed class BuildUploadAttributes
{
    /// <summary>
    /// The version number of the app, such as <c>1.4.0</c>. It is the
    /// <c>CFBundleShortVersionString</c> in the <c>Info.plist</c> of the build.
    /// </summary>
    [JsonPropertyName("cfBundleShortVersionString")]
    public string? CfBundleShortVersionString { get; set; }

    /// <summary>
    /// The build number, such as <c>57</c>. It is the <c>CFBundleVersion</c> in the
    /// <c>Info.plist</c> of the build.
    /// </summary>
    [JsonPropertyName("cfBundleVersion")]
    public string? CfBundleVersion { get; set; }

    /// <summary>
    /// The platform of the build.
    /// </summary>
    [JsonPropertyName("platform")]
    public Platform? Platform { get; set; }

    /// <summary>
    /// How far the upload got, and what App Store Connect has to say about it.
    /// </summary>
    [JsonPropertyName("state")]
    public BuildUploadAttributesState? State { get; set; }

    /// <summary>
    /// When the upload started.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// When the build was uploaded.
    /// </summary>
    [JsonPropertyName("uploadedDate")]
    public DateTimeOffset? UploadedDate { get; set; }
}
