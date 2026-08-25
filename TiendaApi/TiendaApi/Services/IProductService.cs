using TiendaApi.Models;

namespace TiendaApi.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Products>> GetAllProductsAsync();
        Task<Products?> GetProductByIdAsync(int id);
    }
}