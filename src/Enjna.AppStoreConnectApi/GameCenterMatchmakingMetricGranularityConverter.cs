using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

/// <summary>
/// Reads a granularity in both of the forms Apple documents. Its reference says a duration such as
/// <c>PT15M</c>, and its example responses send the number of seconds, such as <c>900</c>.
/// </summary>
internal sealed class GameCenterMatchmakingMetricGranularityConverter : JsonConverter<GameCenterMatchmakingMetricGranularity>
{
    private static readonly JsonEnumMemberConverter<GameCenterMatchmakingMetricGranularity> DurationConverter = new();

    public override GameCenterMatchmakingMetricGranularity Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.Number)
        {
            return DurationConverter.Read(ref reader, typeToConvert, options);
        }

        return reader.GetDouble() switch
        {
            900 => GameCenterMatchmakingMetricGranularity.FifteenMinutes,
            3600 => GameCenterMatchmakingMetricGranularity.OneHour,
            86400 => GameCenterMatchmakingMetricGranularity.OneDay,
            _ => GameCenterMatchmakingMetricGranularity._Unmapped
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        GameCenterMatchmakingMetricGranularity value,
        JsonSerializerOptions options)
    {
        DurationConverter.Write(writer, value, options);
    }
}
