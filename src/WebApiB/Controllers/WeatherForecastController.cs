using Microsoft.AspNetCore.Mvc;

namespace Serpens.WebApiB.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController(IHttpClientFactory httpClientFactory, ILogger<WeatherForecastController> logger) : ControllerBase
{
    [HttpGet(Name = "GetWeatherForecast")]
    public async Task<IActionResult> Get()
    {
        logger.LogInformation("WebApiB GetWeatherForecast called");

        var httpClient = httpClientFactory.CreateClient("webapi_c");
        var response = await httpClient.GetFromJsonAsync<IEnumerable<WeatherForecast>>("weatherforecast");
        return Ok(response);
    }
}
