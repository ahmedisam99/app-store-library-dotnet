using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi;

/// <summary>
/// Reads a string that Apple's reference documents as one and its example responses send as a JSON
/// Boolean. A Boolean reads as <c>true</c> or <c>false</c>.
/// </summary>
internal sealed class StringOrBooleanConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.True => "true",
            JsonTokenType.False => "false",
            JsonTokenType.String => reader.GetString(),
            _ => throw new JsonException($"Unable to convert a {reader.TokenType} token to a string or a Boolean")
        };
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}
