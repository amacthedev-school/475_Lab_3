using Microsoft.AspNetCore.Mvc;
using HolidayApp.Services;
using HolidayApp.Models;

namespace HolidayApp.Controllers;

public class HomeController : Controller
{
    private readonly IHolidaysApiService _service;

    public HomeController(IHolidaysApiService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetHolidays(string countryCode, int year)
    {
        if (string.IsNullOrWhiteSpace(countryCode) || year <= 0)
            return BadRequest("Invalid country code or year.");
       
           
        var holidays = await _service.GetHolidays(countryCode, year);
        return Json(holidays);
    }
}