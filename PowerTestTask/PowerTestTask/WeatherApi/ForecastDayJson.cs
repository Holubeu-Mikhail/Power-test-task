using Newtonsoft.Json;

namespace PowerTestTask.WeatherApi
{
    public sealed class ForecastDayJson
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("day")]
        public DaySummaryJson Day { get; set; }

        [JsonProperty("hour")]
        public HourJson[] Hour { get; set; }
    }
}
