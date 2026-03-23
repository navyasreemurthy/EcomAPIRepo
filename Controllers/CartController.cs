using EcommerceAPI.Services.Interfaces;
using EcommerceAPI.DTOS;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _service;

        public CartController(ICartService service)
        {
            _service = service;
        }

        private int? GetUserId() => null;

        private string? GetSessionId()
            => HttpContext.Request.Headers["session-id"].FirstOrDefault();

        [HttpGet]
        public async Task<IActionResult> GetCart()
            => Ok(await _service.GetCartAsync(GetUserId(), GetSessionId()));

        [HttpPost("items")]
        public async Task<IActionResult> Add(AddCartItemDto dto)
            => Ok(await _service.AddToCartAsync(GetUserId(), GetSessionId(), dto));

        [HttpPut("items/{id}")]
        public async Task<IActionResult> Update(int id, UpdateCartItemDto dto)
            => Ok(await _service.UpdateItemAsync(id, dto.Quantity));

        [HttpDelete("items/{id}")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _service.RemoveItemAsync(id));

        [HttpPost("clear")]
        public async Task<IActionResult> Clear()
            => Ok(await _service.ClearCartAsync(GetUserId(), GetSessionId()));

        [HttpPost("merge")]
        public async Task<IActionResult> Merge(MergeCartDto dto)
            => Ok(await _service.MergeCartAsync(1, dto));
        [HttpPost("apply-coupon")]
        public async Task<IActionResult> ApplyCoupon([FromBody] ApplyCouponDto dto)
        {
            return Ok(await _service.ApplyCoupon(GetUserId(), GetSessionId(), dto));
        }

        [HttpPost("remove-coupon")]
        public async Task<IActionResult> RemoveCoupon()
        {
            return Ok(await _service.RemoveCoupon(GetUserId(), GetSessionId()));
        }
    }
}