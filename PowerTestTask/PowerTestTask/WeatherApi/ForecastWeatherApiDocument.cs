using Newtonsoft.Json;

namespace PowerTestTask.WeatherApi
{
    public sealed class ForecastWeatherApiDocument
    {
        [JsonProperty("location")]
        public LocationJson Location { get; set; }

        [JsonProperty("forecast")]
        public ForecastJson Forecast { get; set; }
    }
}
