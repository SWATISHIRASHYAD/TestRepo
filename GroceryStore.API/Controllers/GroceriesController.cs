using GroceryStore.Application.DTOs;
using GroceryStore.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GroceryStore.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class GroceriesController : ControllerBase
{
    private readonly IGroceryService _groceryService;

    public GroceriesController(IGroceryService groceryService)
    {
        _groceryService = groceryService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GroceryDto>>> GetAll()
    {
        return Ok(await _groceryService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GroceryDto>> GetById(int id)
    {
        var grocery = await _groceryService.GetByIdAsync(id);
        if (grocery == null) return NotFound();
        return Ok(grocery);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<GroceryDto>> Create(CreateGroceryDto dto)
    {
        var result = await _groceryService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, UpdateGroceryDto dto)
    {
        if (id != dto.Id) return BadRequest();
        await _groceryService.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _groceryService.DeleteAsync(id);
        return NoContent();
    }
}
