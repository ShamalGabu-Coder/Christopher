using ChristopherGroup.PWA.Models;
using System.ComponentModel.Design;
using System.Text;
using System.Text.Json;

namespace ChristopherGroup.PWA.Services
{
    public interface IUserService
    {
        Task<string> Login(LoginModel user);
    }
    public class UserService : IUserService
    {
        private IHttpService _httpService;
        private ILocalStorageService _localStorageService;
        private IConfiguration _config;
        public bool IsAuthenticated { get; private set; }
        public UserService(IConfiguration configuration, ILocalStorageService localStorageService, IHttpService httpService)
        {
            _config = configuration;
            _localStorageService = localStorageService;
            _httpService = httpService;
        }
        public async Task<string> Login(LoginModel userDto)
        {
            var result = await _httpService.HttpPost<LoginSuccessModel>("api/Account/login", userDto);

            if (string.IsNullOrEmpty(result.ErrorMessage))
            {
                IsAuthenticated = true;
                //var userStr = "{\"UserName\":\"" + result.UserName + "\"}";
                //var base64User = Convert.ToBase64String(Encoding.UTF8.GetBytes(userStr));
                await _localStorageService.SetItem("User", result.UserName);
                await _localStorageService.SetItem("token", result.Token);

                return result.Token;
            }

            return string.Empty;
        }
    }
}
