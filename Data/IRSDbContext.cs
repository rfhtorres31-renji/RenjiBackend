using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using renjibackend.Models;

namespace renjibackend.Data;

public partial class IrsdbContext : DbContext
{
    public IrsdbContext()
    {
    }

    public IrsdbContext(DbContextOptions<IrsdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccidentSubType> AccidentSubTypes { get; set; }

    public virtual DbSet<AccidentType> AccidentTypes { get; set; }

    public virtual DbSet<ActionPlan> ActionPlans { get; set; }

    public virtual DbSet<Airesult> Airesults { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<IncidentReport> IncidentReports { get; set; }

    public virtual DbSet<ReferencePlan> ReferencePlans { get; set; }

    public virtual DbSet<ReferencePlanEmbedding> ReferencePlanEmbeddings { get; set; }

    public virtual DbSet<ReferencePlanStep> ReferencePlanSteps { get; set; }

    public virtual DbSet<Resource> Resources { get; set; }

    public virtual DbSet<Severity> Severities { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-GQUH81I\\SQLEXPRESS;Database=IRSDB;Trusted_Connection=True;Encrypt=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccidentSubType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Accident__3214EC07924432A9");

            entity.ToTable("AccidentSubType");

            entity.HasIndex(e => e.AccidentTypeId, "IX_AccidentSubType_AccidentTypeId");

            entity.HasIndex(e => new { e.Id, e.Name }, "UQ_AccidentSubtype").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.AccidentType).WithMany(p => p.AccidentSubTypes)
                .HasForeignKey(d => d.AccidentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AccidentSubType_Accident");
        });

        modelBuilder.Entity<AccidentType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Accident__3214EC07D65820FA");

            entity.ToTable("AccidentType");

            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<ActionPlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ActionPl__3214EC0740BC8101");

            entity.ToTable("ActionPlan");

            entity.HasIndex(e => e.TeamInChargeId, "IX_ActionPlan_MaintenanceStaffId");

            entity.HasIndex(e => e.ReferencePlanId, "IX_ActionPlan_ReferencePlanId");

            entity.Property(e => e.ActionDetail).HasMaxLength(500);
            entity.Property(e => e.CompletedDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.IsOverDueNotified).HasDefaultValue(false);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.ReferencePlan).WithMany(p => p.ActionPlans)
                .HasForeignKey(d => d.ReferencePlanId)
                .HasConstraintName("FK_ActionPlan_RefPlans");

            entity.HasOne(d => d.TeamInCharge).WithMany(p => p.ActionPlans)
                .HasForeignKey(d => d.TeamInChargeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ActionPlan_TeamInCharge");
        });

        modelBuilder.Entity<Airesult>(entity =>
        {
            entity.ToTable("AIResult");

            entity.HasIndex(e => e.IncidentReportId, "IX_AIResult_IncidentReportId");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.LastUpdated).HasColumnType("datetime");
            entity.Property(e => e.Location)
                .HasMaxLength(255)
                .HasDefaultValue("Unknown");

            entity.HasOne(d => d.IncidentReport).WithMany(p => p.Airesults)
                .HasForeignKey(d => d.IncidentReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIResult_IncidentReport");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3214EC07CF48B4E0");

            entity.ToTable("Department");

            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<IncidentReport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Incident__3214EC077C1EC1D4");

            entity.ToTable("IncidentReport");

            entity.HasIndex(e => e.AccidentId, "IX_IncidentReport_AccidentId");

            entity.HasIndex(e => e.ActionPlanId, "IX_IncidentReport_ActionPlanId");

            entity.HasIndex(e => e.DepartmentId, "IX_IncidentReport_DepartmentId");

            entity.HasIndex(e => e.ReportedBy, "IX_IncidentReport_ReportedBy");

            entity.HasIndex(e => e.SeverityId, "IX_IncidentReport_SeverityId");

            entity.Property(e => e.AttachmentPath).HasMaxLength(255);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.ReportedDate).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.Accident).WithMany(p => p.IncidentReports)
                .HasForeignKey(d => d.AccidentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncidentReport_Accident");

            entity.HasOne(d => d.AccidentSubtype).WithMany(p => p.IncidentReports)
                .HasForeignKey(d => d.AccidentSubtypeId)
                .HasConstraintName("FK_Incidents_AccidentSubtype");

            entity.HasOne(d => d.ActionPlan).WithMany(p => p.IncidentReports)
                .HasForeignKey(d => d.ActionPlanId)
                .HasConstraintName("FK_IncidentReport_ActionPlan");

            entity.HasOne(d => d.Department).WithMany(p => p.IncidentReports)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncidentReport_Department");

            entity.HasOne(d => d.ReportedByNavigation).WithMany(p => p.IncidentReports)
                .HasForeignKey(d => d.ReportedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IncidentReport_User");

            entity.HasOne(d => d.Severity).WithMany(p => p.IncidentReports).HasForeignKey(d => d.SeverityId);
        });

        modelBuilder.Entity<ReferencePlan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Referenc__3214EC072D201C2D");

            entity.HasIndex(e => e.AccidentSubtypeId, "IX_ReferencePlans_AccidentSubtypeId");

            entity.HasIndex(e => e.AccidentTypeId, "IX_ReferencePlans_AccidentTypeId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Hazards).HasMaxLength(500);
            entity.Property(e => e.Source)
                .HasMaxLength(50)
                .HasDefaultValue("SOP");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Version).HasDefaultValue(1);

            entity.HasOne(d => d.AccidentSubtype).WithMany(p => p.ReferencePlans)
                .HasForeignKey(d => d.AccidentSubtypeId)
                .HasConstraintName("FK_RefPlans_Subtype");

            entity.HasOne(d => d.AccidentType).WithMany(p => p.ReferencePlans)
                .HasForeignKey(d => d.AccidentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RefPlans_Type");
        });

        modelBuilder.Entity<ReferencePlanEmbedding>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Referenc__3214EC07D8D83DBA");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ModelName).HasMaxLength(100);

            entity.HasOne(d => d.ReferencePlan).WithMany(p => p.ReferencePlanEmbeddings)
                .HasForeignKey(d => d.ReferencePlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReferencePlanEmbeddings_ReferencePlans");
        });

        modelBuilder.Entity<ReferencePlanStep>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Referenc__3214EC07FDA8FAC8");

            entity.HasIndex(e => new { e.ReferencePlanId, e.StepNo }, "UQ_RefSteps").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(1000);

            entity.HasOne(d => d.ReferencePlan).WithMany(p => p.ReferencePlanSteps)
                .HasForeignKey(d => d.ReferencePlanId)
                .HasConstraintName("FK_RefSteps_Plan");
        });

        modelBuilder.Entity<Resource>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Maintena__3214EC075034D761");

            entity.Property(e => e.ContactNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Severity>(entity =>
        {
            entity.ToTable("Severity");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User__3214EC07FB7BFF73");

            entity.ToTable("User");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
