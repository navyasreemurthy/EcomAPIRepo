//using EcommerceAPI.Models;
//using EcommerceAPI.Repositories.Interface;
//using EcommerceAPI.Services.Interfaces;

//using EcommerceAPI.DTOS;
//using Microsoft.AspNetCore.Cors.Infrastructure;

//namespace EcommerceAPI.Services.Implementation
//{
//    public class CartService : ICartService
//    {
//        private readonly ICartRepository _cartRepo;
//        private readonly IProductRepository _productRepo;

//        public CartService(ICartRepository cartRepo, IProductRepository productRepo)
//        {
//            _cartRepo = cartRepo;
//            _productRepo = productRepo;
//        }

//        private async Task<Cart> GetOrCreateCart(int? userId, string? sessionId)
//        {
//            var cart = await _cartRepo.GetCartAsync(userId, sessionId);

//            if (cart == null)
//                cart = await _cartRepo.CreateCartAsync(userId, sessionId);

//            return cart;
//        }

//        public async Task<object> GetCartAsync(int? userId, string? sessionId)
//        {
//            var cart = await GetOrCreateCart(userId, sessionId);

//            return new
//            {
//                id = cart.Id,
//                items = cart.Items.Select(i => new
//                {
//                    itemId = i.Id,
//                    productId = i.ProductId,
//                    productName = i.Product.Name,
//                    price = i.Price,
//                    quantity = i.Quantity,
//                    total = i.Price * i.Quantity
//                }),
//                totalAmount = cart.Items.Sum(i => i.Price * i.Quantity)
//            };
//        }

//        public async Task<object> AddToCartAsync(int? userId, string? sessionId, AddCartItemDto dto)
//        {
//            var cart = await GetOrCreateCart(userId, sessionId);
//            var product = await _productRepo.GetByIdAsync(dto.ProductId);
//            var existing = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);

//            if (existing != null)
//                existing.Quantity += dto.Quantity;
//            else
//            {
//                await _cartRepo.AddCartItemAsync(new CartItem
//                {
//                    CartId = cart.Id,
//                    ProductId = dto.ProductId,
//                    Quantity = dto.Quantity,
//                    Price = product.Price
//                });
//            }

//            await _cartRepo.SaveChangesAsync();
//            return await GetCartAsync(userId, sessionId);
//        }

//        public async Task<object> UpdateItemAsync(int itemId, int quantity)
//        {
//            var item = await _cartRepo.GetCartItemAsync(itemId);

//            if (item == null)
//                return "Item not found";

//            item.Quantity = quantity;

//            await _cartRepo.SaveChangesAsync();
//            return "Updated";
//        }

//        public async Task<object> RemoveItemAsync(int itemId)
//        {
//            var item = await _cartRepo.GetCartItemAsync(itemId);

//            if (item == null)
//                return "Item not found";

//            _cartRepo.RemoveCartItem(item);

//            await _cartRepo.SaveChangesAsync();
//            return "Removed";
//        }

//        public async Task<object> ClearCartAsync(int? userId, string? sessionId)
//        {
//            var cart = await _cartRepo.GetCartAsync(userId, sessionId);

//            if (cart == null)
//                return "Cart empty";

//            _cartRepo.RemoveCartItems(cart.Items);

//            await _cartRepo.SaveChangesAsync();
//            return "Cart cleared";
//        }

//        public async Task<object> MergeCartAsync(int userId, MergeCartDto dto)
//        {
//            var cart = await GetOrCreateCart(userId, null);

//            foreach (var item in dto.Items)
//            {
//                var existing = cart.Items.FirstOrDefault(i => i.ProductId == item.ProductId);

//                if (existing != null)
//                    existing.Quantity += item.Quantity;
//                else
//                {
//                    var product = await _productRepo.GetByIdAsync(item.ProductId);
//                    await _cartRepo.AddCartItemAsync(new CartItem
//                    {
//                        CartId = cart.Id,
//                        ProductId = item.ProductId,
//                        Quantity = item.Quantity,
//                        Price = product.Price
//                    });
//                }
//            }

//            await _cartRepo.SaveChangesAsync();
//            return await GetCartAsync(userId, null);
//        }
//    }
//}
using EcommerceAPI.Models;
using EcommerceAPI.Repositories.Interface;
using EcommerceAPI.Services.Interfaces;
using EcommerceAPI.DTOS;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceAPI.Services.Implementation
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;
        private readonly ICouponRepository _couponRepo; // Step 4: Add this

        
        public CartService(ICartRepository cartRepo, IProductRepository productRepo, ICouponRepository couponRepo)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
            _couponRepo = couponRepo;
        }

        private async Task<Cart> GetOrCreateCart(int? userId, string? sessionId)
        {
            var cart = await _cartRepo.GetCartAsync(userId, sessionId);

            if (cart == null)
                cart = await _cartRepo.CreateCartAsync(userId, sessionId);

            return cart;
        }

        public async Task<object> GetCartAsync(int? userId, string? sessionId)
        {
            var cart = await GetOrCreateCart(userId, sessionId);

            return new
            {
                id = cart.Id,
                items = cart.Items.Select(i => new
                {
                    itemId = i.Id,
                    productId = i.ProductId,
                    productName = i.Product.ProductName,
                    price = i.Price,
                    quantity = i.Quantity,
                    total = i.Price * i.Quantity
                }),
                totalAmount = cart.Items.Sum(i => i.Price * i.Quantity),
                coupon = cart.Coupon != null ? new
                {
                    cart.Coupon.Id,
                    cart.Coupon.Code,
                    cart.Coupon.DiscountType,
                    cart.Coupon.DiscountValue
                } : null
            };
        }

        public async Task<object> AddToCartAsync(int? userId, string? sessionId, AddCartItemDto dto)
        {
            var cart = await GetOrCreateCart(userId, sessionId);
            var product = await _productRepo.GetByIdAsync(dto.ProductId);
            var existing = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);

            if (existing != null)
                existing.Quantity += dto.Quantity;
            else
            {
                await _cartRepo.AddCartItemAsync(new CartItem
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    Price = product.Price
                });
            }

            await _cartRepo.SaveChangesAsync();
            return await GetCartAsync(userId, sessionId);
        }

        public async Task<object> UpdateItemAsync(int itemId, int quantity)
        {
            var item = await _cartRepo.GetCartItemAsync(itemId);
            if (item == null) return "Item not found";

            item.Quantity = quantity;
            await _cartRepo.SaveChangesAsync();
            return "Updated";
        }

        public async Task<object> RemoveItemAsync(int itemId)
        {
            var item = await _cartRepo.GetCartItemAsync(itemId);
            if (item == null) return "Item not found";

            _cartRepo.RemoveCartItem(item);
            await _cartRepo.SaveChangesAsync();
            return "Removed";
        }

        public async Task<object> ClearCartAsync(int? userId, string? sessionId)
        {
            var cart = await _cartRepo.GetCartAsync(userId, sessionId);
            if (cart == null) return "Cart empty";

            _cartRepo.RemoveCartItems(cart.Items);
            await _cartRepo.SaveChangesAsync();
            return "Cart cleared";
        }

        public async Task<object> MergeCartAsync(int userId, MergeCartDto dto)
        {
            var cart = await GetOrCreateCart(userId, null);

            foreach (var item in dto.Items)
            {
                var existing = cart.Items.FirstOrDefault(i => i.ProductId == item.ProductId);

                if (existing != null)
                    existing.Quantity += item.Quantity;
                else
                {
                    var product = await _productRepo.GetByIdAsync(item.ProductId);
                    await _cartRepo.AddCartItemAsync(new CartItem
                    {
                        CartId = cart.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = product.Price
                    });
                }
            }

            await _cartRepo.SaveChangesAsync();
            return await GetCartAsync(userId, null);
        }

        public async Task<object> ApplyCoupon(int? userId, string? sessionId, ApplyCouponDto dto)
        {
            var cart = await GetOrCreateCart(userId, sessionId);
            if (cart == null) return "Cart not found";

            var coupon = await _couponRepo.GetByCodeAsync(dto.CouponCode);
            //var coupon = await _couponRepo.GetByCodeAsync(dto.Code);
            if (coupon == null) return "Invalid coupon";

            var total = cart.Items.Sum(i => i.Price * i.Quantity);

            if (total < coupon.MinPurchaseAmount)
                cart.CouponId = coupon.Id;
            cart.Coupon = coupon;

            await _cartRepo.SaveChangesAsync();

          
            var discount = coupon.DiscountType.ToLower() == "percentage"
            ? total * coupon.DiscountValue / 100
           : coupon.DiscountValue;
            return new
            {
                cartId = cart.Id,
                total,
                discount,
                finalAmount = total - discount
            };
        }
        public async Task<object> RemoveCoupon(int? userId, string? sessionId)
        {
            var cart = await GetOrCreateCart(userId, sessionId);
            if (cart == null) return "Cart not found";

            cart.CouponId = null;
            cart.Coupon = null;

            await _cartRepo.SaveChangesAsync();

            var total = cart.Items.Sum(i => i.Price * i.Quantity);

            return new
            {
                cartId = cart.Id,
                total,
                discount = 0,
                finalAmount = total
            };
        }
    }
}