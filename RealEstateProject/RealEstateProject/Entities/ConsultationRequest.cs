using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class ConsultationRequest
{
    public int Id { get; set; }

    public string? ClientPhone { get; set; }

    public string? Feedback { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool HasPlannedViewing { get; set; }

    public DateTime? StartingAt { get; set; }

    public DateTime? EndingAt { get; set; }

    public int RealEstateId { get; set; }

    public int? UserId { get; set; }

    public int? ConsultantId { get; set; }

    public int ConsultationStatusId { get; set; }

    public virtual User? Consultant { get; set; }

    public virtual ConsultationStatus ConsultationStatus { get; set; } = null!;

    public virtual RealEstate RealEstate { get; set; } = null!;

    public virtual User? User { get; set; }
}
