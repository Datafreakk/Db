using System.ComponentModel.DataAnnotations;

namespace Db.Models
{
    public class WeatherForecast
    {
        public int Id { get; set; } // Added Id property to fix the error  
        public DateOnly Date { get; set; }
        public int TemperatureC { get; set; }
        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
        public string? Summary { get; set; }
    }
}