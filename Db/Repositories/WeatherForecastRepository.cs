using Db.Data;
using Db.Models;
using Microsoft.EntityFrameworkCore;

namespace Db.Repositories
{
    public class WeatherForecastRepository : IWeatherForecastRepository
    {
        private readonly ApplicationDbContext _context;

        public WeatherForecastRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WeatherForecast>> GetAllAsync()
        {
            return await _context.WeatherForecasts.ToListAsync();
        }

        public async Task<WeatherForecast?> GetByIdAsync(int id)
        {
            return await _context.WeatherForecasts.FindAsync(id);
        }

        public async Task<WeatherForecast> CreateAsync(WeatherForecast weatherForecast)
        {
            _context.WeatherForecasts.Add(weatherForecast);
            await _context.SaveChangesAsync();
            return weatherForecast;
        }

        public async Task<WeatherForecast> UpdateAsync(WeatherForecast weatherForecast)
        {
            // First check if the entity exists
            var existingForecast = await _context.WeatherForecasts.FindAsync(weatherForecast.Id);
            if (existingForecast == null)
            {
                return null; // Return null  if entity not found
            }

            // Update the properties of the existing entity
            _context.Entry(existingForecast).CurrentValues.SetValues(weatherForecast);
            await _context.SaveChangesAsync();
            return existingForecast;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var weatherForecast = await _context.WeatherForecasts.FindAsync(id);
            if (weatherForecast == null)
            {
                return false; // Return false if entity not found
            }
            
            _context.WeatherForecasts.Remove(weatherForecast);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}