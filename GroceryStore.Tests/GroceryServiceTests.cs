using AutoMapper;
using GroceryStore.Application.DTOs;
using GroceryStore.Application.Mappings;
using GroceryStore.Application.Services;
using GroceryStore.Domain.Entities;
using GroceryStore.Domain.Interfaces;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace GroceryStore.Tests;

public class GroceryServiceTests
{
    private readonly Mock<IGroceryRepository> _repoMock;
    private readonly IMapper _mapper;
    private readonly GroceryService _service;

    public GroceryServiceTests()
    {
        _repoMock = new Mock<IGroceryRepository>();
        
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
        
        _service = new GroceryService(_repoMock.Object, _mapper);
    }

    [Fact]
    public async Task GetById_ShouldReturnGrocery_WhenExists()
    {
        // Arrange
        var groceryId = 1;
        var grocery = new Grocery { Id = groceryId, Name = "Test Apple", Price = 1.0m, CategoryId = 1, Category = new Category { Name = "Fruit" } };
        _repoMock.Setup(r => r.GetByIdAsync(groceryId)).ReturnsAsync(grocery);

        // Act
        var result = await _service.GetByIdAsync(groceryId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Apple", result.Name);
        Assert.Equal("Fruit", result.CategoryName);
    }

    [Fact]
    public async Task GetById_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Grocery?)null);

        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }
}
