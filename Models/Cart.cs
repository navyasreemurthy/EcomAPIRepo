using EcommerceAPI.Models;
using static Azure.Core.HttpHeader;

namespace EcommerceAPI.Models
{

    public class Cart
    {
        public int Id { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        public string? SessionId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<CartItem> Items { get; set; } = new();
        public int? CouponId { get; set; }
        public Coupon? Coupon { get; set; }
    }
}