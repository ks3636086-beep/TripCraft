using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using TripCraft.Models;

namespace TripCraft.Controllers
{
    public class WeatherController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IMemoryCache _cache;

        public WeatherController(IHttpClientFactory httpClientFactory, IMemoryCache cache)
        {
            _httpClientFactory = httpClientFactory;
            _cache = cache;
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
                client.Timeout = TimeSpan.FromSeconds(20);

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

        // GET: /Weather/GetForecast?destination=Manali&travelDate=2026-12-30
        [HttpGet]
        public async Task<IActionResult> GetForecast(string? destination, string? travelDate)
        {
            if (string.IsNullOrWhiteSpace(destination))
                return Json(new { ok = false, message = "Destination missing." });

            var cacheKey = $"wx:{destination.Trim().ToLowerInvariant()}:{travelDate ?? "now"}";
            if (_cache.TryGetValue(cacheKey, out object? cachedForecast) && cachedForecast != null)
                return Json(cachedForecast);

            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(20);

                // 1. Open-Meteo Geocoding (existing logic reuse)
                var geo = await GeocodeAsync(client, destination);
                if (geo == null)
                    return Json(new { ok = false, message = "Destination coordinates nahi mile." });

                // 2. Current + 16-day daily forecast
                var url = $"https://api.open-meteo.com/v1/forecast?latitude={geo.Value.Lat}&longitude={geo.Value.Lon}" +
                          $"&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m" +
                          $"&daily=temperature_2m_max,temperature_2m_min,weather_code" +
                          $"&forecast_days=16&timezone=auto";

                using var doc = JsonDocument.Parse(await client.GetStringAsync(url));
                var cur = doc.RootElement.GetProperty("current");
                var curTemp = cur.GetProperty("temperature_2m").GetDouble();
                var curCode = cur.GetProperty("weather_code").GetInt32();

                object? selected = null;
                if (DateTime.TryParse(travelDate, out var targetDate))
                {
                    var daily = doc.RootElement.GetProperty("daily");
                    var dates = daily.GetProperty("time");
                    var maxs = daily.GetProperty("temperature_2m_max");
                    var mins = daily.GetProperty("temperature_2m_min");
                    var codes = daily.GetProperty("weather_code");
                    var targetStr = targetDate.ToString("yyyy-MM-dd");

                    for (int i = 0; i < dates.GetArrayLength(); i++)
                    {
                        if (dates[i].GetString() == targetStr)
                        {
                            var maxT = maxs[i].GetDouble();
                            var minT = mins[i].GetDouble();
                            var dCode = codes[i].GetInt32();
                            selected = new
                            {
                                date = targetStr,
                                maxTemp = maxT,
                                minTemp = minT,
                                condition = MapWeatherCode(dCode),
                                packingTip = GetPackingTip(minT, dCode)
                            };
                            break;
                        }
                    }
                }

                var payload = new
                {
                    ok = true,
                    place = geo.Value.Name,
                    current = new
                    {
                        temp = curTemp,
                        humidity = cur.GetProperty("relative_humidity_2m").GetInt32(),
                        wind = cur.GetProperty("wind_speed_10m").GetDouble(),
                        condition = MapWeatherCode(curCode),
                        packingTip = GetPackingTip(curTemp, curCode)
                    },
                    selected
                };
                _cache.Set(cacheKey, payload, TimeSpan.FromMinutes(20));
                return Json(payload);
            }
            catch (TaskCanceledException)
            {
                return Json(new { ok = false, message = "Weather API timeout ho gayi. Dobara try karein." });
            }
            catch
            {
                return Json(new { ok = false, message = "Weather data abhi load nahi ho paaya." });
            }
        }

        // GET: /Weather/GetDistance?fromCity=Gorakhpur&destination=Manali
        [HttpGet]
        public async Task<IActionResult> GetDistance(string? fromCity, double? fromLat, double? fromLon, string? destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
                return Json(new { ok = false, message = "Destination missing." });

            var distCacheKey = fromLat.HasValue && fromLon.HasValue
                ? $"dist:{Math.Round(fromLat.Value, 2)},{Math.Round(fromLon.Value, 2)}->{destination.Trim().ToLowerInvariant()}"
                : $"dist:{(fromCity ?? "").Trim().ToLowerInvariant()}->{destination.Trim().ToLowerInvariant()}";
            if (_cache.TryGetValue(distCacheKey, out object? cachedDist) && cachedDist != null)
                return Json(cachedDist);

            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(20);

                var destGeo = await GeocodeAsync(client, destination);
                if (destGeo == null)
                    return Json(new { ok = false, message = "Destination location nahi mili." });

                double startLat, startLon;
                string startName;

                if (fromLat.HasValue && fromLon.HasValue)
                {
                    startLat = fromLat.Value;
                    startLon = fromLon.Value;
                    startName = "Your Location";
                }
                else if (!string.IsNullOrWhiteSpace(fromCity))
                {
                    var fromGeo = await GeocodeAsync(client, fromCity);
                    if (fromGeo == null)
                        return Json(new { ok = false, message = $"'{fromCity}' nahi mila. Sahi city naam daalein." });
                    startLat = fromGeo.Value.Lat;
                    startLon = fromGeo.Value.Lon;
                    startName = fromGeo.Value.Name;
                }
                else
                {
                    return Json(new { ok = false, message = "From City daalein ya Location allow karein." });
                }

                // OSRM driving route API (lon,lat order with InvariantCulture)
                var inv = System.Globalization.CultureInfo.InvariantCulture;
                var osrmUrl = $"https://router.project-osrm.org/route/v1/driving/" +
                              $"{startLon.ToString(inv)},{startLat.ToString(inv)};" +
                              $"{destGeo.Value.Lon.ToString(inv)},{destGeo.Value.Lat.ToString(inv)}?overview=false";

                try
                {
                    using var req = new HttpRequestMessage(HttpMethod.Get, osrmUrl);
                    req.Headers.UserAgent.ParseAdd("TripCraftApp/1.0");
                    using var res = await client.SendAsync(req);

                    if (res.IsSuccessStatusCode)
                    {
                        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
                        if (doc.RootElement.TryGetProperty("code", out var codeEl) &&
                            codeEl.GetString() == "Ok" &&
                            doc.RootElement.TryGetProperty("routes", out var routes) &&
                            routes.GetArrayLength() > 0)
                        {
                            var route = routes[0];
                            var km = Math.Round(route.GetProperty("distance").GetDouble() / 1000.0, 1);
                            var totalMins = (int)Math.Round(route.GetProperty("duration").GetDouble() / 60.0);
                            var hours = totalMins / 60;
                            var mins = totalMins % 60;

                            var roadResult = new
                            {
                                ok = true,
                                from = startName,
                                to = destGeo.Value.Name,
                                distanceKm = km,
                                durationText = hours > 0 ? $"{hours} hr {mins} min" : $"{mins} min"
                            };
                            _cache.Set(distCacheKey, roadResult, TimeSpan.FromHours(24));
                            return Json(roadResult);
                        }
                    }
                }
                catch
                {
                    // Fallback below if OSRM times out or has no driving route
                }

                // Fallback: straight-line aerial distance (Haversine formula)
                var airKm = Math.Round(HaversineKm(startLat, startLon, destGeo.Value.Lat, destGeo.Value.Lon), 1);
                var flightHrs = Math.Max(1, (int)Math.Round(airKm / 700.0));
                return Json(new
                {
                    ok = true,
                    from = startName,
                    to = destGeo.Value.Name,
                    distanceKm = airKm,
                    durationText = $"~{flightHrs} hr flight (approx. aerial)"
                });
            }
            catch (TaskCanceledException)
            {
                return Json(new { ok = false, message = "Distance API timeout ho gayi. Dobara try karein." });
            }
            catch
            {
                return Json(new { ok = false, message = "Distance calculate nahi ho paaya." });
            }
        }

        private async Task<(double Lat, double Lon, string Name)?> GeocodeAsync(HttpClient client, string place)
        {
            var geoCacheKey = $"geo:{place.Trim().ToLowerInvariant()}";
            if (_cache.TryGetValue(geoCacheKey, out (double Lat, double Lon, string Name) cachedGeo))
                return cachedGeo;

            var candidates = new List<string>();
            var trimmed = place.Trim();
            if (!string.IsNullOrEmpty(trimmed))
                candidates.Add(trimmed);

            // Split multi-part names like "Ubud & Seminyak, Bali" or "Goa, India"
            foreach (var part in trimmed.Split(new[] { ',', '&', '/', '-', '|', '–' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var clean = part.Trim();
                if (clean.Length >= 2 && !candidates.Contains(clean, StringComparer.OrdinalIgnoreCase))
                    candidates.Add(clean);
            }

            foreach (var candidate in candidates)
            {
                var geoUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(candidate)}&count=1&language=en&format=json";
                using var geoDoc = JsonDocument.Parse(await client.GetStringAsync(geoUrl));
                if (geoDoc.RootElement.TryGetProperty("results", out var results) && results.GetArrayLength() > 0)
                {
                    var first = results[0];
                    var lat = first.GetProperty("latitude").GetDouble();
                    var lon = first.GetProperty("longitude").GetDouble();
                    var name = first.GetProperty("name").GetString() ?? candidate;
                    var result = (lat, lon, name);
                    _cache.Set(geoCacheKey, result, TimeSpan.FromHours(24));
                    return result;
                }
            }

            return null;
        }

        private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371.0;
            var dLat = (lat2 - lat1) * Math.PI / 180.0;
            var dLon = (lon2 - lon1) * Math.PI / 180.0;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        private static string GetPackingTip(double tempC, int code)
        {
            if (code is 71 or 73 or 75 || tempC <= 8) return "Heavy woolens, thermal wear & gloves zaroor rakhein.";
            if (code is 51 or 53 or 55 or 61 or 63 or 65 or 95 or 96 or 99) return "Umbrella / raincoat & waterproof shoes carry karein.";
            if (tempC <= 18) return "Light jacket ya sweater carry karein.";
            if (tempC >= 30) return "Cotton clothes, sunscreen & sunglasses zaroor rakhein.";
            return "Comfortable casual clothes aur walking shoes best rahenge.";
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