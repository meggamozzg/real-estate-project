using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class Field
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public bool IsRequired { get; set; }

    public bool IsArchived { get; set; }

    public int SortOrder { get; set; }

    public int FieldTypeId { get; set; }

    public int? DealTypeId { get; set; }

    public int SectionId { get; set; }

    public virtual DealType? DealType { get; set; }

    public virtual ICollection<FieldOption> FieldOptions { get; set; } = new List<FieldOption>();

    public virtual FieldType FieldType { get; set; } = null!;

    public virtual ICollection<RealEstateValue> RealEstateValues { get; set; } = new List<RealEstateValue>();

    public virtual Section Section { get; set; } = null!;
}
