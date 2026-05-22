using LapTrinhWeb.Models;

namespace LapTrinhWeb.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAllCategories();
    }
}
    
