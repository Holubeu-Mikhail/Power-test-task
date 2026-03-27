namespace PowerTestTask.Models
{
    public sealed class WeatherPageViewModel
    {
        public LocationSummaryViewModel Location { get; set; }

        public CurrentWeatherViewModel Current { get; set; }

        public HourlyWeatherViewModel[] Hourly { get; set; }

        public ForecastDayViewModel[] ForecastThreeDays { get; set; }
    }
}
