using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The still image that represents a video before it plays.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/previewframeimage"/>
public sealed class PreviewFrameImage
{
    /// <summary>
    /// The image. It can be here before App Store Connect finishes generating it, so check
    /// <see cref="State"/>.
    /// </summary>
    [JsonPropertyName("image")]
    public ImageAsset? Image { get; set; }

    /// <summary>
    /// How far App Store Connect got with generating the image.
    /// </summary>
    [JsonPropertyName("state")]
    [JsonConverter(typeof(StateConverter))]
    public AppMediaPreviewFrameImageState? State { get; set; }

    // Apple's schema has an object here, while its example responses have the bare state as a string.
    private sealed class StateConverter : JsonConverter<AppMediaPreviewFrameImageState>
    {
        public override AppMediaPreviewFrameImageState? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                return JsonSerializer.Deserialize<AppMediaPreviewFrameImageState>(ref reader, options);
            }

            return new AppMediaPreviewFrameImageState
            {
                State = JsonSerializer.Deserialize<AppMediaPreviewFrameImageStateState>(ref reader, options)
            };
        }

        public override void Write(
            Utf8JsonWriter writer,
            AppMediaPreviewFrameImageState value,
            JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}
