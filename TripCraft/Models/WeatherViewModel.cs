using System;
using System.ComponentModel.DataAnnotations;
 
namespace TripCraft.Models
{
    public class WeatherViewModel
    {
        public string Destination { get; set; } = string.Empty;
        public string? ResolvedName { get; set; }
        public double? TemperatureC { get; set; }
        public string? Condition { get; set; }
        public int? Humidity { get; set; }
        public double? WindSpeedKmh { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
