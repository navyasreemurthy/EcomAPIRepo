using EcommerceAPI.DTOS;
using EcommerceAPI.Models;

namespace EcommerceAPI.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAll();

        Task<Product> GetById(int id);

        Task Add(ProductDto dto);

        Task Update(int id, ProductDto dto);

        Task Delete(int id);
    }
}