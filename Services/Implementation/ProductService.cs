using EcommerceAPI.DTOS;
using EcommerceAPI.Models;
using EcommerceAPI.Repositories.Interface;
using EcommerceAPI.Services.Interfaces;

namespace EcommerceAPI.Services.Implementation
{
    public class ProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<Product>> GetAll()
                => await _repo.GetAllAsync();

        public async Task<Product> GetById(int id)
            => await _repo.GetByIdAsync(id);

        public async Task Add(ProductDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                Price = dto.Price,
                Availability = dto.Availability,
                ImgUrl = dto.ImgUrl,
                Offer = dto.Offer,
                Summary = dto.Summary,
                CategoryId = dto.CategoryId
            };

            await _repo.AddAsync(product);
        }

        public async Task Update(int id, ProductDto dto)
        {
            var product = await _repo.GetByIdAsync(id);

            if (product == null) throw new Exception("Product not found");

            product.ProductName = dto.ProductName;
            product.Price = dto.Price;
            product.Availability = dto.Availability;
            product.ImgUrl = dto.ImgUrl;
            product.Offer = dto.Offer;
            product.Summary = dto.Summary;
            product.CategoryId = dto.CategoryId;
            product.UpdatedAt = DateTime.Now;

            await _repo.UpdateAsync(product);
        }

        public async Task Delete(int id)
        {
            var product = await _repo.GetByIdAsync(id);

            if (product == null) throw new Exception("Product not found");

            await _repo.DeleteAsync(product);
        }
    }
}