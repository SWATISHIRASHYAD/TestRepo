using GroceryStore.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryStore.Application.Interfaces;

public interface IGroceryService
{
    Task<IEnumerable<GroceryDto>> GetAllAsync();
    Task<GroceryDto?> GetByIdAsync(int id);
    Task<GroceryDto> CreateAsync(CreateGroceryDto dto);
    Task UpdateAsync(UpdateGroceryDto dto);
    Task DeleteAsync(int id);
}
