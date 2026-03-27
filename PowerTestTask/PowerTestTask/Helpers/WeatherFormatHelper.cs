using System;
using System.Globalization;

namespace PowerTestTask.Helpers
{
    public static class WeatherFormatHelper
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        public static string FormatCelsius(decimal value)
        {
            decimal rounded = decimal.Round(value, 1, MidpointRounding.AwayFromZero);
            string text = rounded.ToString("0.#", Invariant);
            return string.Format(Invariant, "{0} °C", text);
        }

        public static string FormatWindKilometersPerHour(decimal value)
        {
            decimal rounded = decimal.Round(value, 1, MidpointRounding.AwayFromZero);
            return string.Format(Invariant, "{0} км/ч", rounded.ToString("0.#", Invariant));
        }
    }
}
