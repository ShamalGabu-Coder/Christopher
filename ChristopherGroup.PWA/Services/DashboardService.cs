using System.Net.Http.Json;
using ChristopherGroup.PWA.Models;
using static System.Net.WebRequestMethods;
namespace ChristopherGroup.PWA.Services
{
    public interface IDashboardService
    {
        Task<DashboardOverview> GetOverviewAsync();
    }
    public class DashboardService : IDashboardService
    {
        private IHttpService _httpService;

        public DashboardService(IHttpService httpService)
        {
            _httpService = httpService;
        }
        public async Task<DashboardOverview> GetOverviewAsync()
        {
            return await _httpService.HttpGet<DashboardOverview>("api/dashboard/overview");
        }
    }
}