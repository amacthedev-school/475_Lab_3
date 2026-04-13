using HolidayApp.Models;

namespace HolidayApp.Services;

public interface IHolidaysApiService
{
    Task<List<HolidayModel>> GetHolidays(string countryCode, int year);
}