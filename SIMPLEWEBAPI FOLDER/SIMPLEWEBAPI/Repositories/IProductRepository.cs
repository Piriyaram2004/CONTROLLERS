using SIMPLEWEBAPI.Models;

namespace SIMPLEWEBAPI.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        void Add(Product product);
    }
}
