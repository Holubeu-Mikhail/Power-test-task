using Newtonsoft.Json;

namespace PowerTestTask.WeatherApi
{
    public sealed class DaySummaryJson
    {
        [JsonProperty("maxtemp_c")]
        public decimal MaxtempC { get; set; }

        [JsonProperty("mintemp_c")]
        public decimal MintempC { get; set; }

        [JsonProperty("condition")]
        public ConditionJson Condition { get; set; }
    }
}
