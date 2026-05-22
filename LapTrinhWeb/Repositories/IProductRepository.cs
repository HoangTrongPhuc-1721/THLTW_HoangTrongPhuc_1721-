using System.Collections.Generic;
using LapTrinhWeb.Models;
namespace LapTrinhWeb.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
   

