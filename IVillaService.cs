namespace WebVilla.Service.IService
{
    public interface IVillaService: IBaseService
    {
        Task<T> GetAllAsync<T>();
    }
}
