using WebVilla.Models;

namespace WebVilla.Service.IService
{
    public interface IBaseService
    {
        Task<T> SendAsync<T>(APIRequest apiRequest);
    }
}
