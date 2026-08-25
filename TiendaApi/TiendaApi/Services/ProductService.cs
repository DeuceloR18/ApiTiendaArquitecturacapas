using TiendaApi.Repositories;
using TiendaApi.Models;


namespace TiendaApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Products>> GetAllProductsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Products?> GetProductByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}