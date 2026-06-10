using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class MediaFile
{
    public int Id { get; set; }

    public string FileName { get; set; } = null!;

    public DateTime UploadedAt { get; set; }

    public int SortOrder { get; set; }

    public int RealEstateId { get; set; }

    public virtual RealEstate RealEstate { get; set; } = null!;
}
