using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi;

/// <summary>
/// Reads a time that Apple's reference documents as a date and time, and its example responses send
/// as a date. A date reads as midnight UTC, where the serializer would use the time zone of the
/// machine.
/// </summary>
internal sealed class DateOrDateTimeOffsetConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return DateOnly.TryParseExact(
            reader.GetString(),
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date)
            ? new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero)
            : reader.GetDateTimeOffset();
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}
