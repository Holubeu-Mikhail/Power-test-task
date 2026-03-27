using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using PowerTestTask.Models;
using PowerTestTask.Services;

namespace PowerTestTask.Controllers
{
    public sealed class HomeController : Controller
    {
        private readonly IWeatherReportService _weatherReportService;

        public HomeController()
            : this(new WeatherReportService())
        {
        }

        public HomeController(IWeatherReportService weatherReportService)
        {
            _weatherReportService = weatherReportService ?? throw new ArgumentNullException(nameof(weatherReportService));
        }

        public async Task<ActionResult> Index(CancellationToken cancellationToken)
        {
            try
            {
                WeatherPageViewModel pageModel = await _weatherReportService.GetMoscowWeatherAsync(cancellationToken);

                WeatherIndexViewModel viewModel = WeatherIndexViewModel.FromSuccess(pageModel);
                return View(viewModel);
            }
            catch (Exception)
            {
                const string message = "Не удалось загрузить погоду. Проверьте подключение к сети и попробуйте снова.";
                WeatherIndexViewModel viewModel = WeatherIndexViewModel.FromFailure(message);
                return View(viewModel);
            }
        }
    }
}
