using System;
using System.Collections.Generic;

namespace CafeAvalonia.Data;

public partial class Cart
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int DishId { get; set; }

    public int Quantity { get; set; }

    public DateTime? AddedAt { get; set; }

    public virtual Dish Dish { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
