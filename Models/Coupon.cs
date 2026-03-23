namespace EcommerceAPI.Models
{
    public class Coupon
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; } = true;
        public string DiscountType { get; set; } // Percentage / Fixed
        public decimal DiscountValue { get; set; }

        public DateTime ExpiryDate { get; set; }
        public decimal MinPurchaseAmount { get; set; }
    }
}