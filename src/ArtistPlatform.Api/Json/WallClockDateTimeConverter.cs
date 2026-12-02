using System.Text.Json;
using System.Text.Json.Serialization;

namespace ArtistPlatform.Api.Json;

/// <summary>
/// Serializa DateTime como "wall clock" (sem sufixo de fuso, ex.: 2026-11-05T20:00:00).
/// Datas com Kind == Utc (ex.: CreatedAt, PaidAt) são convertidas para o horário do Brasil
/// antes da serialização. Datas "Unspecified" (horários de evento digitados pelo usuário)
/// são serializadas como estão. Na leitura, aceita o padrão ISO (com ou sem fuso).
/// </summary>
public class WallClockDateTimeConverter : JsonConverter<DateTime>
{
    private static readonly TimeZoneInfo BrazilTz =
        TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.GetDateTime();

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        // Datas UTC (CreatedAt, PaidAt etc.) → converte para horário do Brasil
        if (value.Kind == DateTimeKind.Utc)
            value = TimeZoneInfo.ConvertTimeFromUtc(value, BrazilTz);

        writer.WriteStringValue(DateTime.SpecifyKind(value, DateTimeKind.Unspecified));
    }
}
