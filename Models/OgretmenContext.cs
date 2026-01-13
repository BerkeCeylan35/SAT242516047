using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace OgretmenPerformansTakip.Models;

public partial class OgretmenContext : IdentityDbContext
{
    public OgretmenContext()
    {
    }

    public OgretmenContext(DbContextOptions<OgretmenContext> options)
        : base(options)
    {
    }

    public virtual DbSet<LogsTable> LogsTables { get; set; }
    public virtual DbSet<PerformanceCriterion> PerformanceCriteria { get; set; }
    public virtual DbSet<Teacher> Teachers { get; set; }
    public virtual DbSet<TeacherPerformance> TeacherPerformances { get; set; }
    public virtual DbSet<VwTeacherPerformanceSummary> VwTeacherPerformanceSummaries { get; set; }

    // --- BURAYI TEMİZLEDİK: Artık Program.cs'den gelen ayarı dinleyecek ---
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LogsTable>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__Logs_Tab__5E54864881C667ED");
            entity.ToTable("Logs_Table");
            entity.Property(e => e.ActionType).HasMaxLength(10);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.LogDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TableName).HasMaxLength(100);
        });

        modelBuilder.Entity<PerformanceCriterion>(entity =>
        {
            entity.HasKey(e => e.CriteriaId).HasName("PK__Performa__FE6ADBCDB31A45E6");
            entity.Property(e => e.CriteriaName).HasMaxLength(150);
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TeacherId).HasName("PK__Teachers__EDF25964760B780C");
            entity.ToTable(tb => tb.HasTrigger("trg_Teachers_Log"));
            entity.HasIndex(e => e.UserId, "IX_Teachers_UserId");
            entity.HasIndex(e => e.SicilNo, "UQ__Teachers__B736D3C284606620").IsUnique();
            entity.Property(e => e.Branch).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.SicilNo).HasMaxLength(50);
            entity.Property(e => e.UserId).HasMaxLength(450);
        });

        modelBuilder.Entity<TeacherPerformance>(entity =>
        {
            entity.HasKey(e => e.PerformanceId).HasName("PK__TeacherP__F9606E01248BDA32");
            entity.ToTable("TeacherPerformance");
            entity.HasIndex(e => e.TeacherId, "IX_TeacherPerformance_TeacherId");
            entity.HasOne(d => d.Criteria).WithMany(p => p.TeacherPerformances)
                .HasForeignKey(d => d.CriteriaId)
                .HasConstraintName("FK_TP_Criteria");
            entity.HasOne(d => d.Teacher).WithMany(p => p.TeacherPerformances)
                .HasForeignKey(d => d.TeacherId)
                .HasConstraintName("FK_TP_Teacher");
        });

        modelBuilder.Entity<VwTeacherPerformanceSummary>(entity =>
        {
            entity.HasNoKey().ToView("vw_TeacherPerformanceSummary");
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}