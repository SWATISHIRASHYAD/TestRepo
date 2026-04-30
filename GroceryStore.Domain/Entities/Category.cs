using System.Collections.Generic;

namespace GroceryStore.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public virtual ICollection<Grocery> Groceries { get; set; } = new List<Grocery>();
}
