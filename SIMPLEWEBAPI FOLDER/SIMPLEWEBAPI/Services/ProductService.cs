using SIMPLEWEBAPI.DTOs;
using SIMPLEWEBAPI.Models;
using SIMPLEWEBAPI.Repositories;

namespace SIMPLEWEBAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }
        public void CreateProduct(ProductDto productDto)
        {
            var Product = new Product
            {
                Id = new Random().Next(1,100),
                Name = productDto.Name,
                Price = productDto.Price,

            };
            _repo.Add(Product);
        }

        public IEnumerable<Product> GetAllProducts()
        {
           return _repo.GetAll();
         
        }
        
    }
}
