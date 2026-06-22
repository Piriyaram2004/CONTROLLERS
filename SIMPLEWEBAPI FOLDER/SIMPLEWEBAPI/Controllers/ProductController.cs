using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIMPLEWEBAPI.DTOs;
using SIMPLEWEBAPI.Models;
using SIMPLEWEBAPI.Services;

namespace SIMPLEWEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_productService.GetAllProducts());
            
        }
        [HttpPost]
        public IActionResult Post(ProductDto productDto)
        {
            if(productDto.Price < 0)
            {
                return BadRequest("INVALID PRICES");
            }
            _productService.CreateProduct(productDto);
            return Ok("SUCCESSFULLY ADDED");
        }

     } 
}
   
