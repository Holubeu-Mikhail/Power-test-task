namespace PowerTestTask.Models
{
    public sealed class HourlyWeatherViewModel
    {
        public string DateLabel { get; set; }

        public string ClockLabel { get; set; }

        public decimal TemperatureCelsius { get; set; }

        public string ConditionDescription { get; set; }

        public string ConditionIconUrl { get; set; }
    }
}
