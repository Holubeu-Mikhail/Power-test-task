using System.Threading;
using System.Threading.Tasks;
using PowerTestTask.Models;

namespace PowerTestTask.Services
{
    public interface IWeatherReportService
    {
        Task<WeatherPageViewModel> GetMoscowWeatherAsync(CancellationToken cancellationToken);
    }
}
