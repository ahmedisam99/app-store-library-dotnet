using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

/// <summary>
/// Reads the ID of a resource that Apple's reference documents as a string, and its example
/// responses send as an object with the type and the ID.
/// </summary>
internal sealed class ResourceIdOrStringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.StartObject => JsonSerializer.Deserialize<ResourceIdentifier>(ref reader, options)!.Id,
            _ => throw new JsonException($"Unable to convert a {reader.TokenType} token to a resource ID")
        };
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}
