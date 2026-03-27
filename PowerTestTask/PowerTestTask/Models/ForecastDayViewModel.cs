namespace PowerTestTask.Models
{
    public sealed class ForecastDayViewModel
    {
        public string DateLabel { get; set; }

        public decimal MaxTemperatureCelsius { get; set; }

        public decimal MinTemperatureCelsius { get; set; }

        public string ConditionDescription { get; set; }

        public string ConditionIconUrl { get; set; }
    }
}
