using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Serpens.WebApiA.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class WeatherForecastController(ILogger<WeatherForecastController> logger, IHttpClientFactory httpClientFactory) : ControllerBase
{
    [HttpGet("withouttrace", Name = "GetWeatherForecastWithoutTrace")]
    public async Task<IActionResult> GetWithoutTrace(bool shouldFail = false)
    {
        var id = Guid.NewGuid();
        var name = "michal";

        using var _ = logger.BeginPropertyScope(("Id", id));

        logger.LogInformation("Generating weather forecast {Name}", name);

        try
        {
            if (shouldFail)
            {
                throw new Exception("Something went wrong");
            }

            return await FetchWeatherForecastAsync();
        }
        catch (Exception e)
        {
            return StatusCode(statusCode: 500, e.Message);
        }
    }

    [HttpGet("withtrace", Name = "GetWeatherForecastWithTrace")]
    public async Task<IActionResult> GetWithTrace(bool shouldFail = false)
    {
        var id = Guid.NewGuid();
        var name = "michal";

        using var activity = Program.ActivitySource.StartActivity();
        activity?.SetTag("ShouldFail", shouldFail);
        activity?.SetTag("Controller", nameof(WeatherForecastController));
        activity?.SetTag("Action", nameof(GetWithTrace));
        activity?.SetTag("Id", id.ToString());
        activity?.SetTag("Who", name);

        using var _ = logger.BeginPropertyScope(("GET_Id", id));

        logger.LogInformation("Generating weather forecast {Name}", name);

        try
        {
            if (shouldFail)
            {
                throw new Exception("Something went wrong");
            }

            return await FetchWeatherForecastAsync();
        }
        catch (Exception e)
        {
            activity?.SetStatus(ActivityStatusCode.Error, e.Message);
            activity?.AddException(e);

            logger.LogError(e, "Error occurred");

            return StatusCode(statusCode: 500, e.Message);
        }
    }

    private async Task<IActionResult> FetchWeatherForecastAsync()
    {
        var httpClient = httpClientFactory.CreateClient("webapi_b");
        var response = await httpClient.GetFromJsonAsync<IEnumerable<WeatherForecast>>("weatherforecast");

        return Ok(response);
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
