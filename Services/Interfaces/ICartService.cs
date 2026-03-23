
using EcommerceAPI.DTOS;

namespace EcommerceAPI.Services.Interfaces
{
    public interface ICartService
    {
        Task<object> GetCartAsync(int? userId, string? sessionId);
        Task<object> AddToCartAsync(int? userId, string? sessionId, AddCartItemDto dto);
        Task<object> UpdateItemAsync(int itemId, int quantity);
        Task<object> RemoveItemAsync(int itemId);
        Task<object> ClearCartAsync(int? userId, string? sessionId);
        Task<object> MergeCartAsync(int userId, MergeCartDto dto);
        Task<object> ApplyCoupon(int? userId, string? sessionId, ApplyCouponDto dto);
        Task<object> RemoveCoupon(int? userId, string? sessionId);
    }
}