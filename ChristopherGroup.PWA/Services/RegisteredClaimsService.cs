using System.Net.Http.Json;
using ChristopherGroup.PWA.Models;
using static System.Net.WebRequestMethods;
namespace ChristopherGroup.PWA.Services
{
    public interface IRegisteredClaimsService
    {
        Task<RegisteredClaimsOverviewModel> GetOverviewAsync();
    }
    public class RegisteredClaimsService : IRegisteredClaimsService
    {
        private IHttpService _httpService;

        public RegisteredClaimsService(IHttpService httpService)
        {
            _httpService = httpService;
        }
        public async Task<RegisteredClaimsOverviewModel> GetOverviewAsync()
        {
            return await _httpService.HttpGet<RegisteredClaimsOverviewModel>("api/registeredclaims/overview");
        }
    }
}
