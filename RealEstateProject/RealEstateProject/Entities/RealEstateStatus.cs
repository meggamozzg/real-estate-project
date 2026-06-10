using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class RealEstateStatus
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<PriceHistory> PriceHistories { get; set; } = new List<PriceHistory>();

    public virtual ICollection<RealEstate> RealEstates { get; set; } = new List<RealEstate>();
}
