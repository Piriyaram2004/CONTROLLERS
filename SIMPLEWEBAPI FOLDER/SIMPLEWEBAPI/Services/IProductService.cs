using SIMPLEWEBAPI.DTOs;
using SIMPLEWEBAPI.Models;

namespace SIMPLEWEBAPI.Services
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts();
        void CreateProduct(ProductDto productDto);
    }
}
