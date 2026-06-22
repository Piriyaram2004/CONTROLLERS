using Microsoft.Data.SqlClient;
using SIMPLEWEBAPI.Models;

namespace SIMPLEWEBAPI.Repositories
{
    public class ProductRepository : IProductRepository

    {
        private readonly string _connectionstring;
        public ProductRepository(IConfiguration configuration)
        {
            _connectionstring = configuration.GetConnectionString("DefaultConnection");
        }
        
        public List<Product> _products = new List<Product>();

        public void Add(Product product) {
            using SqlConnection  conn = new SqlConnection(_connectionstring);
            conn.Open();
            string query = "Insert into Products (name , price ) values (@name , @price)";
            SqlCommand cmd = new SqlCommand(query,conn);
            cmd.Parameters.AddWithValue("@name",product.Name);
            cmd.Parameters.AddWithValue("@price",product.Price);
            cmd.ExecuteNonQuery(); 
            

            
         
        }

        public IEnumerable<Product> GetAll()
        {
            var products = new List<Product>();
            using SqlConnection conn = new SqlConnection(_connectionstring);
            conn.Open();
            var cmd = new SqlCommand("SELECT id, name, price FROM Products", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2)
                });
            }
            return products;
        }
    }
}
