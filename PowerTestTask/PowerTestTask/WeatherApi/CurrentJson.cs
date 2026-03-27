using Newtonsoft.Json;

namespace PowerTestTask.WeatherApi
{
    public sealed class CurrentJson
    {
        [JsonProperty("temp_c")]
        public decimal TempC { get; set; }

        [JsonProperty("feelslike_c")]
        public decimal FeelslikeC { get; set; }

        [JsonProperty("humidity")]
        public int Humidity { get; set; }

        [JsonProperty("wind_kph")]
        public decimal WindKph { get; set; }

        [JsonProperty("last_updated")]
        public string LastUpdated { get; set; }

        [JsonProperty("condition")]
        public ConditionJson Condition { get; set; }
    }
}
