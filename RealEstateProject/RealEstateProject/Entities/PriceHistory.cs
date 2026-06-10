using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class PriceHistory
{
    public int Id { get; set; }

    public decimal Price { get; set; }

    public DateTime ChangedAt { get; set; }

    public int RealEstateId { get; set; }

    public int RealEstateStatusId { get; set; }

    public virtual RealEstate RealEstate { get; set; } = null!;

    public virtual RealEstateStatus RealEstateStatus { get; set; } = null!;
}
