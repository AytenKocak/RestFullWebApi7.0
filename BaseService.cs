using AytenVilla_Utility;
using Newtonsoft.Json;
using System.Text;
using WebVilla.Models;
using WebVilla.Service.IService;

namespace WebVilla.Service
{
    public class BaseService : IBaseService
    {
        protected readonly IHttpClientFactory _httpClient;

        public BaseService(IHttpClientFactory httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<T> SendAsync<T>(APIRequest apiRequest)
        {
            try
            {
                var client = _httpClient.CreateClient();

                HttpRequestMessage message = new HttpRequestMessage
                {
                    RequestUri = new Uri(apiRequest.Url),
                    Headers = { { "Accept", "application/json" } }
                };

                if (apiRequest.Data != null)
                {
                    message.Content = new StringContent(
                        JsonConvert.SerializeObject(apiRequest.Data),
                        Encoding.UTF8,
                        "application/json"
                    );
                }

                message.Method = apiRequest.ApiType switch
                {
                    ApiType.POST => HttpMethod.Post,
                    ApiType.PUT => HttpMethod.Put,
                    ApiType.DELETE => HttpMethod.Delete,
                    _ => HttpMethod.Get
                };

                HttpResponseMessage apiResponse = await client.SendAsync(message);
                var apiContent = await apiResponse.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<T>(apiContent);
            }
            catch (Exception ex)
            {
                // Hata durumunda boş bir response dönebilir veya log ekleyebilirsin
                var errorResponse = JsonConvert.SerializeObject(new APIResponse
                {
                    IsSuccess = false,
                    ErrorMessages = new List<string> { ex.Message },
                });

                return JsonConvert.DeserializeObject<T>(errorResponse);
            }
        }
    }
}
