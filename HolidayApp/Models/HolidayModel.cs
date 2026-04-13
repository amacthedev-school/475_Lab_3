using System.Text.Json.Serialization;

namespace HolidayApp.Models;

public class HolidayModel
{
    [JsonPropertyName("date")]
    public DateTime? Date { get; set; }

    [JsonPropertyName("localName")]
    public string? LocalName { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("countryCode")]
    public string? LocalCode { get; set; }

    [JsonPropertyName("global")]
    public bool GlobalHoliday { get; set; }
}