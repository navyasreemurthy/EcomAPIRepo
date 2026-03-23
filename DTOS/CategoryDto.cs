using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.DTOS
{

    public class CategoryDto
    {
        public string CategoryName { get; set; }
        public int? ParentId { get; set; }
    }
}