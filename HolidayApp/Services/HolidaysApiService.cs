using System.Text.Json;
using HolidayApp.Models;

namespace HolidayApp.Services;

public class HolidaysApiService : IHolidaysApiService
{
    private static readonly HttpClient client;

    static HolidaysApiService()
    {
        client = new HttpClient()
        {
            BaseAddress = new Uri("https://date.nager.at")
        };
    }

    public async Task<List<HolidayModel>> GetHolidays(string countryCode, int year)
    {
        var url = $"/api/v3/PublicHolidays/{year}/{countryCode}";
        var response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(response.ReasonPhrase);

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<HolidayModel>>(json) ?? new List<HolidayModel>();
    }
}