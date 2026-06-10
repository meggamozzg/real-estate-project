using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class Section
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int SortOrder { get; set; }

    public int RealEstateTypeId { get; set; }

    public virtual ICollection<Field> Fields { get; set; } = new List<Field>();

    public virtual RealEstateType RealEstateType { get; set; } = null!;
}
