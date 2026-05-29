using LapTrinhWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace LapTrinhWeb.Repositories 
{
    public class EFCategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public EFCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        async Task<IEnumerable<Category>> ICategoryRepository.GetAllAsync()
        {
            return await _context.Categories
            .Include(p => p.Products)
            .ToListAsync();
        }
        async Task<Category> ICategoryRepository.GetByIdAsync(int id)
        {
            return await _context.Categories.Include(p => p.Products).FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task AddAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
