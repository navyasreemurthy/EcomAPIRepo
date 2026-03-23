using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOS
{
    public class ProductDto
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public bool Availability { get; set; }
        public string? ImgUrl { get; set; }
        public string? Offer { get; set; }
        public string? Summary { get; set; }
        public int CategoryId { get; set; }
    }
}