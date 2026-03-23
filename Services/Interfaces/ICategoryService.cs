using EcommerceAPI.DTOS;
using EcommerceAPI.Models;

namespace EcommerceAPI.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAll();

        Task<Category> GetById(int id);

        Task Add(CategoryDto dto);

        Task Update(int id, CategoryDto dto);

        Task Delete(int id);
    }
}