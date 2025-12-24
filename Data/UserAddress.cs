using System;
using System.Collections.Generic;

namespace CafeAvalonia.Data;

public partial class UserAddress
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? Title { get; set; }

    public string Street { get; set; } = null!;

    public string? City { get; set; }

    public string? PostalCode { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public bool? IsDefault { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
