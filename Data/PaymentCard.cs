using System;
using System.Collections.Generic;

namespace CafeAvalonia.Data;

public partial class PaymentCard
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string CardNumberHash { get; set; } = null!;

    public string CardholderName { get; set; } = null!;

    public int? ExpiryMonth { get; set; }

    public int? ExpiryYear { get; set; }

    public bool? IsDefault { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual User User { get; set; } = null!;
}
