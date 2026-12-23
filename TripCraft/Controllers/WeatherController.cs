using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using TripCraft.Models;

namespace TripCraft.Controllers
{
    public class WeatherController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public WeatherController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? destination)
        {
            var vm = new WeatherViewModel { Destination = destination ?? string.Empty };

            if (string.IsNullOrWhiteSpace(destination))
                return View(vm);

            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(10);

                // 1. Geocoding API: destination -> lat/lon
                var geoUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(destination)}&count=1&language=en&format=json";
                using var geoDoc = JsonDocument.Parse(await client.GetStringAsync(geoUrl));

                if (!geoDoc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
                {
                    vm.ErrorMessage = "Destination nahi mila. Sahi naam daal kar try karo (e.g. Goa, Manali).";
                    return View(vm);
                }

                var first = results[0];
                var lat = first.GetProperty("latitude").GetDouble();
                var lon = first.GetProperty("longitude").GetDouble();
                var city = first.GetProperty("name").GetString();
                var state = first.TryGetProperty("admin1", out var s) ? s.GetString() : "";
                var country = first.TryGetProperty("country", out var c) ? c.GetString() : "";
                vm.ResolvedName = $"{city}, {state}, {country}";

                // 2. Forecast API: current weather
                var weatherUrl = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m";
                using var weatherDoc = JsonDocument.Parse(await client.GetStringAsync(weatherUrl));
                var current = weatherDoc.RootElement.GetProperty("current");

                vm.TemperatureC = current.GetProperty("temperature_2m").GetDouble();
                vm.Humidity = current.GetProperty("relative_humidity_2m").GetInt32();
                vm.WindSpeedKmh = current.GetProperty("wind_speed_10m").GetDouble();
                vm.Condition = MapWeatherCode(current.GetProperty("weather_code").GetInt32());
            }
            catch (Exception)
            {
                vm.ErrorMessage = "Weather server abhi respond nahi kar raha. Please thodi der baad try karo.";
            }

            return View(vm);
        }

        private static string MapWeatherCode(int code) => code switch
        {
            0 => "Clear Sky",
            1 or 2 or 3 => "Partly Cloudy",
            45 or 48 => "Fog",
            51 or 53 or 55 or 61 or 63 or 65 => "Rain",
            71 or 73 or 75 => "Snow",
            95 or 96 or 99 => "Thunderstorm",
            _ => "Moderate"
        };
    }
}