namespace EcommerceAPI.DTOS
{
    public class CartDto
    {
    }
}
public class AddCartItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateCartItemDto
{
    public int Quantity { get; set; }
}

public class ApplyCouponDto
{
    public string CouponCode { get; set; }
}

public class MergeCartDto
{
    public List<AddCartItemDto> Items { get; set; }
}
