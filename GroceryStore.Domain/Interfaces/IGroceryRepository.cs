using GroceryStore.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryStore.Domain.Interfaces;

public interface IGroceryRepository : IGenericRepository<Grocery>
{
    Task<IEnumerable<Grocery>> GetGroceriesByCategoryAsync(int categoryId);
}
