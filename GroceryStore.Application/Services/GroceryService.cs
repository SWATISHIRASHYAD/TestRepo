using AutoMapper;
using GroceryStore.Application.DTOs;
using GroceryStore.Application.Interfaces;
using GroceryStore.Domain.Entities;
using GroceryStore.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryStore.Application.Services;

public class GroceryService : IGroceryService
{
    private readonly IGroceryRepository _repository;
    private readonly IMapper _mapper;

    public GroceryService(IGroceryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<GroceryDto>> GetAllAsync()
    {
        var groceries = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<GroceryDto>>(groceries);
    }

    public async Task<GroceryDto?> GetByIdAsync(int id)
    {
        var grocery = await _repository.GetByIdAsync(id);
        return _mapper.Map<GroceryDto>(grocery);
    }

    public async Task<GroceryDto> CreateAsync(CreateGroceryDto dto)
    {
        var grocery = _mapper.Map<Grocery>(dto);
        await _repository.AddAsync(grocery);
        return _mapper.Map<GroceryDto>(grocery);
    }

    public async Task UpdateAsync(UpdateGroceryDto dto)
    {
        var grocery = await _repository.GetByIdAsync(dto.Id);
        if (grocery == null) throw new KeyNotFoundException("Grocery not found");

        _mapper.Map(dto, grocery);
        await _repository.UpdateAsync(grocery);
    }

    public async Task DeleteAsync(int id)
    {
        var grocery = await _repository.GetByIdAsync(id);
        if (grocery != null)
        {
            await _repository.DeleteAsync(grocery);
        }
    }
}
