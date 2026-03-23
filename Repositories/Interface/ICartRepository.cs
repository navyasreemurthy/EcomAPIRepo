using EcommerceAPI.Models;

namespace EcommerceAPI.Repositories.Interface
{

    public interface ICartRepository
    {
        Task<Cart?> GetCartAsync(int? userId, string? sessionId);

        Task<Cart> CreateCartAsync(int? userId, string? sessionId);

        Task<CartItem?> GetCartItemAsync(int itemId);

        Task AddCartItemAsync(CartItem item);

        void RemoveCartItem(CartItem item);

        void RemoveCartItems(List<CartItem> items);

        Task SaveChangesAsync();
    }
}
