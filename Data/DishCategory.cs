using System;
using System.Collections.Generic;

namespace CafeAvalonia.Data;

public partial class DishCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Dish> Dishes { get; set; } = new List<Dish>();
}
