using System;
using System.Collections.Generic;

namespace RealEstateProject.Entities;

public partial class User
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string? EmailName { get; set; }

    public string Phone { get; set; } = null!;

    public string LoginName { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public int UserRoleId { get; set; }

    public virtual ICollection<ConsultationRequest> ConsultationRequestConsultants { get; set; } = new List<ConsultationRequest>();

    public virtual ICollection<ConsultationRequest> ConsultationRequestUsers { get; set; } = new List<ConsultationRequest>();

    public virtual ICollection<RealEstate> RealEstateConsultants { get; set; } = new List<RealEstate>();

    public virtual ICollection<RealEstate> RealEstateUsers { get; set; } = new List<RealEstate>();

    public virtual UserRole UserRole { get; set; } = null!;
}
