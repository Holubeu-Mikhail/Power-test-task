using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PowerTestTask.Models;
using PowerTestTask.WeatherApi;

namespace PowerTestTask.Services
{
    public sealed class WeatherReportService : IWeatherReportService
    {
        private static readonly HttpClient SharedHttpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private static readonly JsonSerializerSettings DocumentSerializerSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");

        public async Task<WeatherPageViewModel> GetMoscowWeatherAsync(CancellationToken cancellationToken)
        {
            string apiKey = ConfigurationManager.AppSettings["WeatherApi.ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("Weather API key is not configured.");
            }

            string latitudeText = ConfigurationManager.AppSettings["WeatherApi.Latitude"];
            string longitudeText = ConfigurationManager.AppSettings["WeatherApi.Longitude"];

            if (string.IsNullOrWhiteSpace(latitudeText) || string.IsNullOrWhiteSpace(longitudeText))
            {
                throw new InvalidOperationException("Weather API coordinates are not configured.");
            }

            double latitude = double.Parse(latitudeText, CultureInfo.InvariantCulture);
            double longitude = double.Parse(longitudeText, CultureInfo.InvariantCulture);
            string coordinateQuery = string.Format(CultureInfo.InvariantCulture, "{0},{1}", latitude, longitude);

            string currentRequestUri = string.Format(
                CultureInfo.InvariantCulture,
                "http://api.weatherapi.com/v1/current.json?key={0}&q={1}",
                Uri.EscapeDataString(apiKey),
                Uri.EscapeDataString(coordinateQuery));

            string forecastRequestUri = string.Format(
                CultureInfo.InvariantCulture,
                "http://api.weatherapi.com/v1/forecast.json?key={0}&q={1}&days=3",
                Uri.EscapeDataString(apiKey),
                Uri.EscapeDataString(coordinateQuery));

            Task<HttpResponseMessage> currentRequestTask = SharedHttpClient.GetAsync(currentRequestUri, cancellationToken);
            Task<HttpResponseMessage> forecastRequestTask = SharedHttpClient.GetAsync(forecastRequestUri, cancellationToken);

            await Task.WhenAll(currentRequestTask, forecastRequestTask).ConfigureAwait(false);

            using (HttpResponseMessage currentResponse = await currentRequestTask.ConfigureAwait(false))
            using (HttpResponseMessage forecastResponse = await forecastRequestTask.ConfigureAwait(false))
            {
                if (!currentResponse.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException("Current weather request was not successful.");
                }

                if (!forecastResponse.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException("Forecast weather request was not successful.");
                }

                string currentJson = await currentResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
                string forecastJson = await forecastResponse.Content.ReadAsStringAsync().ConfigureAwait(false);

                CurrentWeatherApiDocument currentDocument = JsonConvert.DeserializeObject<CurrentWeatherApiDocument>(
                    currentJson,
                    DocumentSerializerSettings);

                ForecastWeatherApiDocument forecastDocument = JsonConvert.DeserializeObject<ForecastWeatherApiDocument>(
                    forecastJson,
                    DocumentSerializerSettings);

                if (currentDocument == null || currentDocument.Location == null || currentDocument.Current == null)
                {
                    throw new InvalidOperationException("Current weather response is incomplete.");
                }

                if (forecastDocument == null
                    || forecastDocument.Forecast == null
                    || forecastDocument.Forecast.ForecastDay == null
                    || forecastDocument.Forecast.ForecastDay.Length < 2)
                {
                    throw new InvalidOperationException("Forecast weather response is incomplete.");
                }

                LocationJson location = currentDocument.Location;
                CurrentJson current = currentDocument.Current;

                if (string.IsNullOrWhiteSpace(location.LocalTime))
                {
                    throw new InvalidOperationException("Location local time is missing.");
                }

                IReadOnlyList<HourlyWeatherViewModel> hourly = BuildHourlyWeatherSequence(
                    location.LocalTime,
                    forecastDocument.Forecast.ForecastDay);

                IReadOnlyList<ForecastDayViewModel> threeDayForecast = BuildThreeDayForecast(forecastDocument.Forecast.ForecastDay);

                WeatherPageViewModel pageModel = new WeatherPageViewModel
                {
                    Location = BuildLocationSummary(location),
                    Current = BuildCurrentWeather(current),
                    Hourly = hourly.ToArray(),
                    ForecastThreeDays = threeDayForecast.ToArray()
                };

                return pageModel;
            }
        }

        private static LocationSummaryViewModel BuildLocationSummary(LocationJson location)
        {
            string region = location.Region ?? string.Empty;
            string country = location.Country ?? string.Empty;
            string regionLine = string.Join(", ", new[] { region, country }.Where(part => !string.IsNullOrWhiteSpace(part)));

            if (string.IsNullOrWhiteSpace(regionLine))
            {
                regionLine = "Россия";
            }

            string localTimeLabel = location.LocalTime ?? string.Empty;

            LocationSummaryViewModel summary = new LocationSummaryViewModel
            {
                DisplayName = "Москва",
                RegionLine = regionLine,
                LocalTimeLabel = localTimeLabel
            };

            return summary;
        }

        private static CurrentWeatherViewModel BuildCurrentWeather(CurrentJson current)
        {
            ConditionJson condition = current.Condition;
            string description = condition != null && condition.Text != null ? condition.Text.Trim() : "—";
            string iconUrl = NormalizeIconUrl(condition != null ? condition.Icon : null);

            CurrentWeatherViewModel model = new CurrentWeatherViewModel
            {
                TemperatureCelsius = current.TempC,
                FeelsLikeCelsius = current.FeelslikeC,
                HumidityPercent = current.Humidity,
                WindKilometersPerHour = current.WindKph,
                ConditionDescription = description,
                ConditionIconUrl = iconUrl,
                LastUpdatedLabel = current.LastUpdated ?? string.Empty
            };

            return model;
        }

        private static IReadOnlyList<HourlyWeatherViewModel> BuildHourlyWeatherSequence(
            string locationLocalTime,
            IList<ForecastDayJson> forecastDays)
        {
            DateTime nowLocal = DateTime.ParseExact(locationLocalTime, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            DateTime startOfCurrentHour = new DateTime(nowLocal.Year, nowLocal.Month, nowLocal.Day, nowLocal.Hour, 0, 0, DateTimeKind.Unspecified);
            DateTime todayDate = nowLocal.Date;
            DateTime tomorrowDate = todayDate.AddDays(1);

            ForecastDayJson todayForecast = forecastDays[0];
            ForecastDayJson tomorrowForecast = forecastDays[1];

            List<HourJson> matchedHours = new List<HourJson>();

            if (todayForecast.Hour != null)
            {
                foreach (HourJson hour in todayForecast.Hour)
                {
                    if (string.IsNullOrWhiteSpace(hour.Time))
                    {
                        continue;
                    }

                    DateTime hourLocal = DateTime.ParseExact(hour.Time, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

                    if (hourLocal.Date == todayDate && hourLocal >= startOfCurrentHour)
                    {
                        matchedHours.Add(hour);
                    }
                }
            }

            if (tomorrowForecast.Hour != null)
            {
                foreach (HourJson hour in tomorrowForecast.Hour)
                {
                    if (string.IsNullOrWhiteSpace(hour.Time))
                    {
                        continue;
                    }

                    DateTime hourLocal = DateTime.ParseExact(hour.Time, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

                    if (hourLocal.Date == tomorrowDate)
                    {
                        matchedHours.Add(hour);
                    }
                }
            }

            List<HourlyWeatherViewModel> result = matchedHours
                .OrderBy(hour => hour.TimeEpoch)
                .Select(MapHourlyWeather)
                .ToList();

            return result;
        }

        private static HourlyWeatherViewModel MapHourlyWeather(HourJson hour)
        {
            ConditionJson condition = hour.Condition;
            string description = condition != null && condition.Text != null ? condition.Text.Trim() : "—";
            string iconUrl = NormalizeIconUrl(condition != null ? condition.Icon : null);

            string rawTime = hour.Time ?? string.Empty;
            string dateLabel = string.Empty;
            string clockLabel = rawTime;

            string[] timeParts = rawTime.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);

            if (timeParts.Length > 0)
            {
                dateLabel = timeParts[0];
            }

            if (timeParts.Length > 1)
            {
                clockLabel = timeParts[1];
            }

            HourlyWeatherViewModel model = new HourlyWeatherViewModel
            {
                DateLabel = dateLabel,
                ClockLabel = clockLabel,
                TemperatureCelsius = hour.TempC,
                ConditionDescription = description,
                ConditionIconUrl = iconUrl
            };

            return model;
        }

        private static IReadOnlyList<ForecastDayViewModel> BuildThreeDayForecast(IList<ForecastDayJson> forecastDays)
        {
            List<ForecastDayViewModel> days = new List<ForecastDayViewModel>();

            foreach (ForecastDayJson day in forecastDays.Take(3))
            {
                if (string.IsNullOrWhiteSpace(day.Date) || day.Day == null)
                {
                    continue;
                }

                DateTime parsedDate = DateTime.ParseExact(day.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                string dateLabel = parsedDate.ToString("dddd, d MMMM", RussianCulture);

                if (dateLabel.Length > 0)
                {
                    dateLabel = char.ToUpper(dateLabel[0], RussianCulture) + dateLabel.Substring(1);
                }

                ConditionJson condition = day.Day.Condition;
                string description = condition != null && condition.Text != null ? condition.Text.Trim() : "—";
                string iconUrl = NormalizeIconUrl(condition != null ? condition.Icon : null);

                ForecastDayViewModel item = new ForecastDayViewModel
                {
                    DateLabel = dateLabel,
                    MaxTemperatureCelsius = day.Day.MaxtempC,
                    MinTemperatureCelsius = day.Day.MintempC,
                    ConditionDescription = description,
                    ConditionIconUrl = iconUrl
                };

                days.Add(item);
            }

            return days;
        }

        private static string NormalizeIconUrl(string iconPath)
        {
            if (string.IsNullOrWhiteSpace(iconPath))
            {
                return string.Empty;
            }

            if (iconPath.StartsWith("//", StringComparison.Ordinal))
            {
                return "https:" + iconPath;
            }

            return iconPath;
        }
    }
}
