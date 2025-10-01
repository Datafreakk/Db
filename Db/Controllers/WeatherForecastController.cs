using Microsoft.AspNetCore.Mvc;
using Db.Models;
using Db.Repositories;

namespace Db.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly IWeatherForecastRepository _repository;
        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(
            IWeatherForecastRepository repository,
            ILogger<WeatherForecastController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // GET: api/WeatherForecast
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WeatherForecast>>> GetWeatherForecasts()
        {
            var forecasts = await _repository.GetAllAsync();
            return Ok(forecasts);
        }

        // GET: api/WeatherForecast/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WeatherForecast>> GetWeatherForecast(int id)
        {
            var forecast = await _repository.GetByIdAsync(id);

            if (forecast == null)
            {
                return NotFound();
            }

            return Ok(forecast);
        }

        // POST: api/WeatherForecast
        [HttpPost]
        public async Task<ActionResult<WeatherForecast>> CreateWeatherForecast(WeatherForecast weatherForecast)
        {
            var createdForecast = await _repository.CreateAsync(weatherForecast);
            return CreatedAtAction(
                nameof(GetWeatherForecast),
                new { id = createdForecast.Id },
                createdForecast);
        }

        // PUT: api/WeatherForecast/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWeatherForecast(int id, WeatherForecast weatherForecast)
        {
            if (id != weatherForecast.Id)
            {
                return BadRequest("ID in URL doesn't match ID in request body");
            }

            var updatedForecast = await _repository.UpdateAsync(weatherForecast);
            
            if (updatedForecast == null)
            {
                return NotFound($"Weather forecast with ID {id} not found");
            }

            return Ok(updatedForecast); // 200 OK with updated object in body
        }
        

        // DELETE: api/WeatherForecast/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWeatherForecast(int id)
        {
            var success = await _repository.DeleteAsync(id);
            
            if (!success)
            {
                return NotFound($"Weather forecast with ID {id} not found");
            }
            
            return NoContent();
        }
    }
}
