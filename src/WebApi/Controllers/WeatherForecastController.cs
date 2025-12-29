using Microsoft.AspNetCore.Mvc;

namespace Serpens.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class WeatherForecastController(ILogger<WeatherForecastController> logger) : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        var Id = Guid.NewGuid();
        using var _ = logger.BeginPropertyScope((nameof(Id), Id));

        var name = "michal";
        logger.LogInformation("Generating weather forecast {Name}", name);

        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }
}

public static class LoggerExtensions
{
    public static IDisposable BeginPropertyScope(this ILogger logger, params ValueTuple<string, object?>[] properties)
    {
        var dictionary = properties.ToDictionary(tuple => tuple.Item1, tuple => tuple.Item2);

        return logger.BeginScope(dictionary)!;
    }
}