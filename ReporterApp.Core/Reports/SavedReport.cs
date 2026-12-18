using ReporterApp.Core.Reports.Utils;
using System.Text.Json.Serialization;

namespace ReporterApp.Core.Reports;

public class SavedReport
{
    public const int CurrentVersion = 1;

    [JsonPropertyName("version")]
    public int Version { get; set; } = CurrentVersion;

    [JsonPropertyName("group")]
    public string Group { get; set; } = string.Empty;

    [JsonPropertyName("date")]
    [JsonConverter(typeof(ReportDateJsonConverter))]
    public DateTime Date { get; set; }

    [JsonPropertyName("cars")]
    public List<Car> Cars { get; set; } = new();
}
