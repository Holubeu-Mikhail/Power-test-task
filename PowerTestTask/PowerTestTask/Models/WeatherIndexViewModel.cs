using System;

namespace PowerTestTask.Models
{
    public sealed class WeatherIndexViewModel
    {
        private WeatherIndexViewModel(bool isSuccess, WeatherPageViewModel page, string errorMessage)
        {
            IsSuccess = isSuccess;
            Page = page;
            ErrorMessage = errorMessage ?? string.Empty;
        }

        public bool IsSuccess { get; }

        public WeatherPageViewModel Page { get; }

        public string ErrorMessage { get; }

        public static WeatherIndexViewModel FromSuccess(WeatherPageViewModel page)
        {
            if (page == null)
            {
                throw new ArgumentNullException(nameof(page));
            }

            return new WeatherIndexViewModel(true, page, string.Empty);
        }

        public static WeatherIndexViewModel FromFailure(string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(errorMessage))
            {
                throw new ArgumentException("Сообщение об ошибке обязательно.", nameof(errorMessage));
            }

            return new WeatherIndexViewModel(false, null, errorMessage);
        }
    }
}
