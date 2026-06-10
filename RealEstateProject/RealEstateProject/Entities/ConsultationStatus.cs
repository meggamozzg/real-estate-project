using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class ConsultationStatus
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<ConsultationRequest> ConsultationRequests { get; set; } = new List<ConsultationRequest>();
}
