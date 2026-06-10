using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class FieldOption
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public bool IsArchived { get; set; }

    public int SortOrder { get; set; }

    public int FieldId { get; set; }

    public virtual Field Field { get; set; } = null!;

    public virtual ICollection<RealEstateValue> RealEstateValues { get; set; } = new List<RealEstateValue>();
}
