using Newtonsoft.Json;

namespace PowerTestTask.WeatherApi
{
    public sealed class ConditionJson
    {
        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }
    }
}
