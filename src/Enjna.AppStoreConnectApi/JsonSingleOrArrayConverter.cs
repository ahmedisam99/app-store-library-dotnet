using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi;

/// <summary>
/// A JSON converter for a member that Apple documents as a single value and sends as a list. It
/// reads a single value as a list of one, so neither form fails the whole response.
/// </summary>
internal sealed class JsonSingleOrArrayConverter<T> : JsonConverter<T[]>
{
    public override T[]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType == JsonTokenType.StartArray
            ? JsonSerializer.Deserialize<T[]>(ref reader, options)
            : new[] { JsonSerializer.Deserialize<T>(ref reader, options)! };
    }

    public override void Write(Utf8JsonWriter writer, T[] value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, options);
    }
}
