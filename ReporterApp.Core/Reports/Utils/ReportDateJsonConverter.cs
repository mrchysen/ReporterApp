using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ReporterApp.Core.Reports.Utils;

public class ReportDateJsonConverter : JsonConverter<DateTime>
{
    private const string DateFormat = "yyyy-MM-dd";

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return default;
        }

        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("Report date must be a string.");
        }

        var value = reader.GetString();

        if (!string.IsNullOrWhiteSpace(value) &&
            DateTime.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        if (reader.TryGetDateTime(out var dateTime))
        {
            return dateTime;
        }

        throw new JsonException($"Invalid report date: '{value}'.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(DateFormat, CultureInfo.InvariantCulture));
}
