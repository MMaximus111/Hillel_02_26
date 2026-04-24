using System.Text.Json;

namespace Lesson14;

public class WeatherForecast
{
    private readonly HttpClient _httpClient;

    public WeatherForecast(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient();
    }

    public async Task<string> GetWeatherAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("City cannot be empty.", nameof(city));
        }

        var geoUrl =
            $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city.Trim())}&count=1&language=en&format=json";

        using var geoResponse = await _httpClient.GetAsync(geoUrl).ConfigureAwait(false);
        geoResponse.EnsureSuccessStatusCode();

        using var geoDoc = JsonDocument.Parse(await geoResponse.Content.ReadAsStringAsync().ConfigureAwait(false));

        if (!geoDoc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
        {
            return $"No location found for \"{city}\".";
        }

        var place = results[0];
        var lat = place.GetProperty("latitude").GetDouble();
        var lon = place.GetProperty("longitude").GetDouble();
        var name = place.TryGetProperty("name", out var nameEl) ? nameEl.GetString() ?? city : city;
        var country = place.TryGetProperty("country", out var countryEl) ? countryEl.GetString() ?? "" : "";

        var forecastUrl =
            "https://api.open-meteo.com/v1/forecast?" +
            $"latitude={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}&" +
            $"longitude={lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}&" +
            "current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m&" +
            "wind_speed_unit=kmh&timezone=auto";

        using var forecastResponse = await _httpClient.GetAsync(forecastUrl).ConfigureAwait(false);
        forecastResponse.EnsureSuccessStatusCode();

        using var forecastDoc =
            JsonDocument.Parse(await forecastResponse.Content.ReadAsStringAsync().ConfigureAwait(false));

        var current = forecastDoc.RootElement.GetProperty("current");
        var temp = current.GetProperty("temperature_2m").GetDouble();
        var apparent = current.GetProperty("apparent_temperature").GetDouble();
        var humidity = current.GetProperty("relative_humidity_2m").GetInt32();
        var wind = current.GetProperty("wind_speed_10m").GetDouble();
        var code = current.GetProperty("weather_code").GetInt32();

        var summary = DescribeWeatherCode(code);
        var location = string.IsNullOrEmpty(country) ? name : $"{name}, {country}";

        return $"{location}: {summary}. {temp:F1} °C (feels like {apparent:F1} °C), " +
               $"humidity {humidity} %, wind {wind:F1} km/h.";
    }

    private static string DescribeWeatherCode(int code) =>
        code switch
        {
            0 => "Clear sky",
            1 => "Mainly clear",
            2 => "Partly cloudy",
            3 => "Overcast",
            45 or 48 => "Fog",
            51 or 53 or 55 => "Drizzle",
            56 or 57 => "Freezing drizzle",
            61 or 63 or 65 => "Rain",
            66 or 67 => "Freezing rain",
            71 or 73 or 75 => "Snow",
            77 => "Snow grains",
            80 or 81 or 82 => "Rain showers",
            85 or 86 => "Snow showers",
            95 => "Thunderstorm",
            96 or 99 => "Thunderstorm with hail",
            _ => $"Weather code {code}"
        };
}
