using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class RealEstate
{
    public int Id { get; set; }

    public string? AddressName { get; set; }

    public string? Description { get; set; }

    public string? ModerationComment { get; set; }

    public decimal? Price { get; set; }

    public decimal? ServiceFee { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? PublishedAt { get; set; }

    public DateTime? DealCompletedAt { get; set; }

    public int UserId { get; set; }

    public int? ConsultantId { get; set; }

    public int? RealEstateTypeId { get; set; }

    public int? DealTypeId { get; set; }

    public int RealEstateStatusId { get; set; }

    public virtual User? Consultant { get; set; }

    public virtual ICollection<ConsultationRequest> ConsultationRequests { get; set; } = new List<ConsultationRequest>();

    public virtual DealType? DealType { get; set; }

    public virtual ICollection<MediaFile> MediaFiles { get; set; } = new List<MediaFile>();

    public virtual ICollection<PriceHistory> PriceHistories { get; set; } = new List<PriceHistory>();

    public virtual RealEstateStatus RealEstateStatus { get; set; } = null!;

    public virtual RealEstateType? RealEstateType { get; set; }

    public virtual ICollection<RealEstateValue> RealEstateValues { get; set; } = new List<RealEstateValue>();

    public virtual User User { get; set; } = null!;
}
