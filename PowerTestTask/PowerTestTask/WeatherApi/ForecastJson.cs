using Newtonsoft.Json;

namespace PowerTestTask.WeatherApi
{
    public sealed class ForecastJson
    {
        [JsonProperty("forecastday")]
        public ForecastDayJson[] ForecastDay { get; set; }
    }
}
