using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class DealType
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<Field> Fields { get; set; } = new List<Field>();

    public virtual ICollection<RealEstate> RealEstates { get; set; } = new List<RealEstate>();
}
