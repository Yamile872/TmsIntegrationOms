using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TmsIntegrationOms.Domain.Dtos;

public class FlexibleDateTimeConverter : JsonConverter<DateTime>
{
    private static readonly string[] Formats =
    {
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-dd HH:mm:ss.fff",
        "yyyy-MM-ddTHH:mm:ss",
        "yyyy-MM-ddTHH:mm:ssK",
        "O"
    };

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value)) return default;

        if (DateTime.TryParseExact(value, Formats, CultureInfo.InvariantCulture, 
                DateTimeStyles.None, out var result))
            return result;

        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, 
                DateTimeStyles.None, out var generic))
            return generic;

        throw new FormatException($"No se pudo interpretar la fecha '{value}'.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
}