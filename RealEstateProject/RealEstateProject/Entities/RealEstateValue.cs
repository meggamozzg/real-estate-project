using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class RealEstateValue
{
    public int Id { get; set; }

    public int RealEstateId { get; set; }

    public int FieldId { get; set; }

    public int? FieldOptionId { get; set; }

    public string? Value { get; set; }

    public virtual Field Field { get; set; } = null!;

    public virtual FieldOption? FieldOption { get; set; }

    public virtual RealEstate RealEstate { get; set; } = null!;
}
