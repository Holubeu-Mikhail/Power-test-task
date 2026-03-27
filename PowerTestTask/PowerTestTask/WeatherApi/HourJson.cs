using Newtonsoft.Json;

namespace PowerTestTask.WeatherApi
{
    public sealed class HourJson
    {
        [JsonProperty("time_epoch")]
        public long TimeEpoch { get; set; }

        [JsonProperty("time")]
        public string Time { get; set; }

        [JsonProperty("temp_c")]
        public decimal TempC { get; set; }

        [JsonProperty("condition")]
        public ConditionJson Condition { get; set; }
    }
}
