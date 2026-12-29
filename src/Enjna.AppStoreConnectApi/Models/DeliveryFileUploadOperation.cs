using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One part of the upload of a file that can be very large, such as a build. App Store Connect
/// returns these when you reserve the file, and decides how it wants it split.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/deliveryfileuploadoperation"/>
public sealed class DeliveryFileUploadOperation
{
    /// <summary>
    /// The HTTP method to use for this part, usually <c>PUT</c>.
    /// </summary>
    [JsonPropertyName("method")]
    public string? Method { get; set; }

    /// <summary>
    /// The pre-signed, unauthenticated and time-limited URL to send this part to. Don't share it.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// The number of bytes of the original file this part carries.
    /// </summary>
    [JsonPropertyName("length")]
    public long? Length { get; set; }

    /// <summary>
    /// The byte offset into the original file at which this part starts.
    /// </summary>
    [JsonPropertyName("offset")]
    public long? Offset { get; set; }

    /// <summary>
    /// The headers to send with this part, verbatim.
    /// </summary>
    [JsonPropertyName("requestHeaders")]
    public UploadOperationHeader[]? RequestHeaders { get; set; }

    /// <summary>
    /// When the URL stops working.
    /// </summary>
    [JsonPropertyName("expiration")]
    public DateTimeOffset? Expiration { get; set; }

    /// <summary>
    /// The number of this part, counting from 1.
    /// </summary>
    [JsonPropertyName("partNumber")]
    public long? PartNumber { get; set; }

    /// <summary>
    /// The entity tag of this part. Apple doesn't say what it is for.
    /// </summary>
    [JsonPropertyName("entityTag")]
    public string? EntityTag { get; set; }
}
