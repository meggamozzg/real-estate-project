using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.EntityFrameworkCore;

namespace RealEstateProject.Entities;

public partial class RealEstateDiplomContext : DbContext
{
    public RealEstateDiplomContext()
    {
    }

    public RealEstateDiplomContext(DbContextOptions<RealEstateDiplomContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ConsultationRequest> ConsultationRequests { get; set; }

    public virtual DbSet<ConsultationStatus> ConsultationStatuses { get; set; }

    public virtual DbSet<DealType> DealTypes { get; set; }

    public virtual DbSet<Field> Fields { get; set; }

    public virtual DbSet<FieldOption> FieldOptions { get; set; }

    public virtual DbSet<FieldType> FieldTypes { get; set; }

    public virtual DbSet<MediaFile> MediaFiles { get; set; }

    public virtual DbSet<PriceHistory> PriceHistories { get; set; }

    public virtual DbSet<RealEstate> RealEstates { get; set; }

    public virtual DbSet<RealEstateStatus> RealEstateStatuses { get; set; }

    public virtual DbSet<RealEstateType> RealEstateTypes { get; set; }

    public virtual DbSet<RealEstateValue> RealEstateValues { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["DefaultString"].ConnectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsultationRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Consulta__3214EC072B6BFE6E");

            entity.Property(e => e.ClientPhone).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.EndingAt).HasColumnType("datetime");
            entity.Property(e => e.Feedback).HasMaxLength(500);
            entity.Property(e => e.StartingAt).HasColumnType("datetime");

            entity.HasOne(d => d.Consultant).WithMany(p => p.ConsultationRequestConsultants)
                .HasForeignKey(d => d.ConsultantId)
                .HasConstraintName("FK__Consultat__Consu__59063A47");

            entity.HasOne(d => d.ConsultationStatus).WithMany(p => p.ConsultationRequests)
                .HasForeignKey(d => d.ConsultationStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Consultat__Consu__59FA5E80");

            entity.HasOne(d => d.RealEstate).WithMany(p => p.ConsultationRequests)
                .HasForeignKey(d => d.RealEstateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Consultat__RealE__571DF1D5");

            entity.HasOne(d => d.User).WithMany(p => p.ConsultationRequestUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Consultat__UserI__5812160E");
        });

        modelBuilder.Entity<ConsultationStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Consulta__3214EC074FFBC458");

            entity.HasIndex(e => e.Title, "UQ__Consulta__2CB664DC493E0238").IsUnique();

            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<DealType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DealType__3214EC078AB098DB");

            entity.HasIndex(e => e.Title, "UQ__DealType__2CB664DC35F1D0AA").IsUnique();

            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<Field>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Fields__3214EC07C3E30AB9");

            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.DealType).WithMany(p => p.Fields)
                .HasForeignKey(d => d.DealTypeId)
                .HasConstraintName("FK__Fields__DealType__6477ECF3");

            entity.HasOne(d => d.FieldType).WithMany(p => p.Fields)
                .HasForeignKey(d => d.FieldTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Fields__FieldTyp__6383C8BA");

            entity.HasOne(d => d.Section).WithMany(p => p.Fields)
                .HasForeignKey(d => d.SectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Fields__SectionI__656C112C");
        });

        modelBuilder.Entity<FieldOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FieldOpt__3214EC07B8038928");

            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.Field).WithMany(p => p.FieldOptions)
                .HasForeignKey(d => d.FieldId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__FieldOpti__Field__68487DD7");
        });

        modelBuilder.Entity<FieldType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FieldTyp__3214EC072AE8A245");

            entity.HasIndex(e => e.Title, "UQ__FieldTyp__2CB664DC84873D5F").IsUnique();

            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<MediaFile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MediaFil__3214EC078CEF9EB6");

            entity.Property(e => e.FileName).HasMaxLength(256);
            entity.Property(e => e.UploadedAt).HasColumnType("datetime");

            entity.HasOne(d => d.RealEstate).WithMany(p => p.MediaFiles)
                .HasForeignKey(d => d.RealEstateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MediaFile__RealE__4D94879B");
        });

        modelBuilder.Entity<PriceHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PriceHis__3214EC075F22951E");

            entity.Property(e => e.ChangedAt).HasColumnType("datetime");
            entity.Property(e => e.Price).HasColumnType("money");

            entity.HasOne(d => d.RealEstate).WithMany(p => p.PriceHistories)
                .HasForeignKey(d => d.RealEstateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PriceHist__RealE__5070F446");

            entity.HasOne(d => d.RealEstateStatus).WithMany(p => p.PriceHistories)
                .HasForeignKey(d => d.RealEstateStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PriceHist__RealE__5165187F");
        });

        modelBuilder.Entity<RealEstate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RealEsta__3214EC07B1D91AFF");

            entity.Property(e => e.AddressName).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DealCompletedAt).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ModerationComment).HasMaxLength(500);
            entity.Property(e => e.Price).HasColumnType("money");
            entity.Property(e => e.PublishedAt).HasColumnType("datetime");
            entity.Property(e => e.ServiceFee).HasColumnType("money");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Consultant).WithMany(p => p.RealEstateConsultants)
                .HasForeignKey(d => d.ConsultantId)
                .HasConstraintName("FK__RealEstat__Consu__47DBAE45");

            entity.HasOne(d => d.DealType).WithMany(p => p.RealEstates)
                .HasForeignKey(d => d.DealTypeId)
                .HasConstraintName("FK__RealEstat__DealT__49C3F6B7");

            entity.HasOne(d => d.RealEstateStatus).WithMany(p => p.RealEstates)
                .HasForeignKey(d => d.RealEstateStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RealEstat__RealE__4AB81AF0");

            entity.HasOne(d => d.RealEstateType).WithMany(p => p.RealEstates)
                .HasForeignKey(d => d.RealEstateTypeId)
                .HasConstraintName("FK__RealEstat__RealE__48CFD27E");

            entity.HasOne(d => d.User).WithMany(p => p.RealEstateUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RealEstat__UserI__46E78A0C");
        });

        modelBuilder.Entity<RealEstateStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RealEsta__3214EC0707E8DB4F");

            entity.HasIndex(e => e.Title, "UQ__RealEsta__2CB664DC0BE8ED7A").IsUnique();

            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<RealEstateType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RealEsta__3214EC076F4E71AE");

            entity.HasIndex(e => e.Title, "UQ__RealEsta__2CB664DC10438741").IsUnique();

            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<RealEstateValue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RealEsta__3214EC071949A565");

            entity.Property(e => e.Value).HasMaxLength(100);

            entity.HasOne(d => d.Field).WithMany(p => p.RealEstateValues)
                .HasForeignKey(d => d.FieldId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RealEstat__Field__6C190EBB");

            entity.HasOne(d => d.FieldOption).WithMany(p => p.RealEstateValues)
                .HasForeignKey(d => d.FieldOptionId)
                .HasConstraintName("FK__RealEstat__Field__6D0D32F4");

            entity.HasOne(d => d.RealEstate).WithMany(p => p.RealEstateValues)
                .HasForeignKey(d => d.RealEstateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RealEstat__RealE__6B24EA82");
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sections__3214EC07A68C8FDD");

            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.RealEstateType).WithMany(p => p.Sections)
                .HasForeignKey(d => d.RealEstateTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sections__RealEs__5DCAEF64");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC075F1E680E");

            entity.HasIndex(e => e.LoginName, "UQ__Users__DB8464FF60731B8E").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.EmailName).HasMaxLength(256);
            entity.Property(e => e.LoginName).HasMaxLength(32);
            entity.Property(e => e.PasswordHash).HasMaxLength(128);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.UserName).HasMaxLength(100);

            entity.HasOne(d => d.UserRole).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Users__UserRoleI__3B75D760");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserRole__3214EC0781F97FAE");

            entity.HasIndex(e => e.Title, "UQ__UserRole__2CB664DC4DCCB902").IsUnique();

            entity.Property(e => e.Title).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
