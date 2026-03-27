namespace PowerTestTask.Models
{
    public sealed class CurrentWeatherViewModel
    {
        public decimal TemperatureCelsius { get; set; }

        public decimal FeelsLikeCelsius { get; set; }

        public int HumidityPercent { get; set; }

        public decimal WindKilometersPerHour { get; set; }

        public string ConditionDescription { get; set; }

        public string ConditionIconUrl { get; set; }

        public string LastUpdatedLabel { get; set; }
    }
}
