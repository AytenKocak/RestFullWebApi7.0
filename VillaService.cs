

using AytenVilla_Utility;
using WebVilla.Models;
using WebVilla.Models.Dto;
using WebVilla.Service.IService;

namespace WebVilla.Service
{
    public class VillaService : BaseService, IVillaService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly string _villaUrl;

        public VillaService(IHttpClientFactory clientFactory, IConfiguration configuration)
            : base(clientFactory)
        {
            _clientFactory = clientFactory;
            _villaUrl = configuration.GetValue<string>("ServiceUrls:VillaAPI");

          
        }
        //Bura çok önemli url kısmı api deki route kısmı ile birebir aynı olmalı

        public async Task<T> GetAllAsync<T>()
        {
            var url = _villaUrl + "/villaAPI";  
       

            return await SendAsync<T>(new APIRequest
            {
                ApiType = ApiType.GET,
                Url = url
            });
        }

        public Task<T> GetAsync<T>(int id)
        {
            return SendAsync<T>(new APIRequest
            {
                ApiType = ApiType.GET,
                Url = _villaUrl + $"/villaAPI/{id}" 
            });
        }


        public Task<T> CreateAsync<T>(VillaCreateDTO dto)
        {
            return SendAsync<T>(new APIRequest
            {
                ApiType = ApiType.POST,
                Url = _villaUrl + "villaAPI",
                Data = dto
            });
        }

        public Task<T> UpdateAsync<T>(VillaUpdateDTO dto)
        {
            return SendAsync<T>(new APIRequest
            {
                ApiType = ApiType.PUT,
                Url = _villaUrl + "villaAPI" + dto.Id,
                Data = dto
            });
        }

        public Task<T> DeleteAsync<T>(int id)
        {
            return SendAsync<T>(new APIRequest
            {
                ApiType = ApiType.DELETE,
                Url = _villaUrl + $"/villaAPI/{id}"
            });
        }
    }
}
