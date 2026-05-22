using System.Collections.Generic;
using System.Linq;
using LapTrinhWeb.Models;

namespace LapTrinhWeb.Repositories
{
    public class MockProductRepository : IProductRepository
    {
        private readonly List<Product> _products;
        public MockProductRepository()
        {
            // Tạo một số dữ liệu mẫu
            _products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Chanh",
                Price = 1000,
                Description = "A trai chanh",
                ImageUrl = "/images/chanh.png"
            },

            new Product
            {
                Id = 2,
                Name = "Dưa",
                Price = 50,
                Description = "Fresh watermelon",
                ImageUrl = "/images/dứa.png"
            },

            new Product
            {
                Id = 3,
                Name = "Nem chua",
                Price = 30,
                Description = "Vietnamese fermented pork",
                ImageUrl = "/images/nem chua.jpg"
            },

            new Product
            {
                Id = 4,
                Name = "Rau má",
                Price = 10,
                Description = "Healthy herb drink",
                ImageUrl = "/images/rau ma.jpg"
            },

            new Product
            {
                Id = 5,
                Name = "Rau muống",
                Price = 15,
                Description = "Stir-fried morning glory",
                ImageUrl = "/images/rau muong.jpg"
            },

            new Product
            {
                Id = 6,
                Name = "Tao",
                Price = 10,
                Description = "a táo",
                ImageUrl = "/images/táo.jpg"
            }
        };
        }
        public IEnumerable<Product> GetAll()
        {
            return _products;
        }
        public Product GetById(int id)
        {
              return _products.FirstOrDefault(p => p.Id == id) ?? throw new Exception("null roi");
        }
        public void Add(Product product)
        {
            product.Id = _products.Max(p => p.Id) + 1;
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var index = _products.FindIndex(p => p.Id == product.Id);
            if (index != -1)
            {
                _products[index] = product;
            }
        }
        public void Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }
    }
}




