using EcommerceAPI.DTOS;
using EcommerceAPI.Models;
using EcommerceAPI.Repositories.Interface;
using EcommerceAPI.Services.Interfaces;

namespace EcommerceAPI.Services.Implementation
{
    public class CategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<Category>> GetAll()
             => await _repo.GetAllAsync();

        public async Task<Category> GetById(int id)
            => await _repo.GetByIdAsync(id);

        public async Task Add(CategoryDto dto)
        {
            var category = new Category
            {
                CategoryName = dto.CategoryName,
                ParentId = dto.ParentId
            };

            await _repo.AddAsync(category);
        }

        public async Task Update(int id, CategoryDto dto)
        {
            var category = await _repo.GetByIdAsync(id);

            if (category == null) throw new Exception("Category not found");

            category.CategoryName = dto.CategoryName;
            category.ParentId = dto.ParentId;
            category.UpdatedAt = DateTime.Now;

            await _repo.UpdateAsync(category);
        }

        public async Task Delete(int id)
        {
            var category = await _repo.GetByIdAsync(id);

            if (category == null) throw new Exception("Category not found");

            await _repo.DeleteAsync(category);
        }
    }
}
