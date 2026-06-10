using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class RealEstateType
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<RealEstate> RealEstates { get; set; } = new List<RealEstate>();

    public virtual ICollection<Section> Sections { get; set; } = new List<Section>();
}
