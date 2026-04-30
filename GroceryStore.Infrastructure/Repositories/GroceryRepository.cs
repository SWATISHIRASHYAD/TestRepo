using GroceryStore.Domain.Entities;
using GroceryStore.Domain.Interfaces;
using GroceryStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GroceryStore.Infrastructure.Repositories;

public class GroceryRepository : GenericRepository<Grocery>, IGroceryRepository
{
    public GroceryRepository(GroceryStoreDbContext context) : base(context) { }

    public override async Task<IEnumerable<Grocery>> GetAllAsync()
    {
        return await _context.Groceries.Include(g => g.Category).ToListAsync();
    }

    public override async Task<Grocery?> GetByIdAsync(int id)
    {
        return await _context.Groceries.Include(g => g.Category).FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<IEnumerable<Grocery>> GetGroceriesByCategoryAsync(int categoryId)
    {
        return await _context.Groceries
            .Where(g => g.CategoryId == categoryId)
            .Include(g => g.Category)
            .ToListAsync();
    }
}
