using Newtonsoft.Json;

namespace PowerTestTask.WeatherApi
{
    public sealed class CurrentWeatherApiDocument
    {
        [JsonProperty("location")]
        public LocationJson Location { get; set; }

        [JsonProperty("current")]
        public CurrentJson Current { get; set; }
    }
}
