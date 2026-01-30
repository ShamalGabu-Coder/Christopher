using Microsoft.AspNetCore.Components;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using System.Text;
using Microsoft.JSInterop;
using System.Net.Http.Headers;

namespace ChristopherGroup.PWA.Services
{
    /*public interface IHttpService
    {
        Task<T> Get<T>(string uri);
        Task Post(string uri, object value);
        Task<T> Post<T>(string uri, object value);
        Task Put(string uri, object value);
        Task<T> Put<T>(string uri, object value);
        Task Delete(string uri);
        Task<T> Delete<T>(string uri);
    }

    public class HttpService : IHttpService
    {
        private HttpClient _httpClient;
        private NavigationManager _navigationManager;
        private ILocalStorageService _localStorageService;
        private IConfiguration _configuration;

        public HttpService(
            HttpClient httpClient,
            NavigationManager navigationManager,
            ILocalStorageService localStorageService,
            IConfiguration configuration
        )
        {
            _httpClient = httpClient;
            _navigationManager = navigationManager;
            _localStorageService = localStorageService;
            _configuration = configuration;
        }

        public async Task<T> Get<T>(string uri)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            return await sendRequest<T>(request);
        }

        public async Task Post(string uri, object value)
        {
            var request = createRequest(HttpMethod.Post, uri, value);
            await sendRequest(request);
        }

        public async Task<T> Post<T>(string uri, object value)
        {
            var request = createRequest(HttpMethod.Post, uri, value);
            return await sendRequest<T>(request);
        }

        public async Task Put(string uri, object value)
        {
            var request = createRequest(HttpMethod.Put, uri, value);
            await sendRequest(request);
        }

        public async Task<T> Put<T>(string uri, object value)
        {
            var request = createRequest(HttpMethod.Put, uri, value);
            return await sendRequest<T>(request);
        }

        public async Task Delete(string uri)
        {
            var request = createRequest(HttpMethod.Delete, uri);
            await sendRequest(request);
        }

        public async Task<T> Delete<T>(string uri)
        {
            var request = createRequest(HttpMethod.Delete, uri);
            return await sendRequest<T>(request);
        }

        // helper methods

        private HttpRequestMessage createRequest(HttpMethod method, string uri, object value = null)
        {

            var request = new HttpRequestMessage(method, uri);
            request.Headers.Add("Access-Control-Allow-Origin", "*");
            if (value != null)
                request.Content = new StringContent(JsonSerializer.Serialize(value), Encoding.UTF8, "application/json");
            return request;
        }

        private async Task sendRequest(HttpRequestMessage request)
        {

            // send request
            using var response = await _httpClient.SendAsync(request);

            // auto logout on 401 response
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                _navigationManager.NavigateTo("/");
                return;
            }

            await handleErrors(response);
        }

        private async Task<T> sendRequest<T>(HttpRequestMessage request)
        {
            // send request
            using var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            await _localStorageService.SetItem<string>("content", content);
            // auto logout on 401 response
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                _navigationManager.NavigateTo("/");
                return default;
            }

            await handleErrors(response);

            var options = new JsonSerializerOptions();
            options.PropertyNameCaseInsensitive = true;
            options.Converters.Add(new StringConverter());

            return await response.Content.ReadFromJsonAsync<T>(options);
        }

        private async Task handleErrors(HttpResponseMessage response)
        {
            // throw exception on error response
            if (!response.IsSuccessStatusCode)
            {
                var errors = response.Content.ReadAsStringAsync();

                throw new Exception(errors.Result);
            }
        }
    
    }*/
    public interface IHttpService
    {
        Task<HttpClient> GetClient();
        Task<T> HttpGet<T>(string url);
        Task<T?> HttpPost<T>(string url, object body);
        Task<bool> HttpPostHtmlResponse(string url, object body);
    }

    public class HttpService : IHttpService
    {
        private readonly IJSRuntime jsRuntime;
        private readonly IConfiguration _config;
        private readonly NavigationManager navManager;

        public HttpService(IJSRuntime JsRuntime, IConfiguration config, NavigationManager navManager)
        {
            jsRuntime = JsRuntime;
            _config = config;
            this.navManager = navManager;
        }

        public async Task<HttpClient> GetClient()
        {
            var client = new HttpClient();

            var token = await jsRuntime.InvokeAsync<string>(
                "localStorage.getItem", "token");

            if (!string.IsNullOrWhiteSpace(token))
            {
                token = token.Replace("\"", "");
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            client.BaseAddress = new Uri(
                _config.GetValue<string>("apiurl") ?? string.Empty);

            return client;
        }

        public async Task<T> HttpGet<T>(string url)
        {
            try
            {
                using (var _httpClient = await GetClient())
                {
                    var response = await _httpClient.GetAsync(url);

                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        //await jsRuntime.InvokeVoidAsync("showToast");
                        await Task.Delay(2000);
                        navManager.NavigateTo("/login");
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? Activator.CreateInstance<T>(); ;
                    }
                    return Activator.CreateInstance<T>();
                }
            }
            catch (Exception ex)
            {
                //await jsRuntime.InvokeVoidAsync("showAPIErrorToast");
                throw ex;
            }
        }

        public async Task<T?> HttpPost<T>(string url, object body)
        {
            try
            {
                using (var _httpClient = await GetClient())
                {
                    var response = await _httpClient.PostAsJsonAsync(url, body);

                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        //await jsRuntime.InvokeVoidAsync("showToast");
                        await Task.Delay(2000);
                        navManager.NavigateTo("/login");
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    }

                    return default;
                }
            }
            catch (Exception ex)
            {
                //await jsRuntime.InvokeVoidAsync("showAPIErrorToast");
                throw;
            }
        }
        public async Task<bool> HttpPostHtmlResponse(string url, object body)
        {
            try
            {
                using (var _httpClient = await GetClient())
                {
                    var response = await _httpClient.PostAsJsonAsync(url, body);

                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        //await jsRuntime.InvokeVoidAsync("showToast");
                        await Task.Delay(2000);
                        navManager.NavigateTo("/login");
                    }

                    return response.IsSuccessStatusCode;

                }
            }
            catch (Exception ex)
            {
                //await jsRuntime.InvokeVoidAsync("showAPIErrorToast");
                throw;
            }
        }

    }
}
