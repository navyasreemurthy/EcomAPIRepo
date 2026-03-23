using EcommerceAPI.DTOS;
using EcommerceAPI.Services.Implementation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
       
           private readonly ProductService _service;

            public ProductController(ProductService service)
            {
                _service = service;
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
                => Ok(await _service.GetAll());

            [HttpGet("{id}")]
            public async Task<IActionResult> Get(int id)
                => Ok(await _service.GetById(id));

            [HttpPost]
            public async Task<IActionResult> Create(ProductDto dto)
            {
                await _service.Add(dto);
                return Ok("Product created");
            }
        }
    }

