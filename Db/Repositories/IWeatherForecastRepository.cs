using Db.Models;

namespace Db.Repositories
{
    public interface IWeatherForecastRepository
    {
        Task<IEnumerable<WeatherForecast>> GetAllAsync();
        Task<WeatherForecast?> GetByIdAsync(int id);
        Task<WeatherForecast> CreateAsync(WeatherForecast weatherForecast);
        Task<WeatherForecast> UpdateAsync(WeatherForecast weatherForecast);
        Task<bool> DeleteAsync(int id);
    }
}