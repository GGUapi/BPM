using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SyscomBPM.NUPTempModels;

public partial class NUPTempDb : DbContext
{
    public NUPTempDb()
    {
    }

    public NUPTempDb(DbContextOptions<NUPTempDb> options)
        : base(options)
    {
    }

    public virtual DbSet<DeptInfo> DeptInfos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Initial Catalog=NUPTemp;Persist Security Info=False;User ID=sa;Password=123456;Encrypt=False;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DeptInfo>(entity =>
        {
            entity.HasKey(e => e.DeptId);

            entity.ToTable("DeptInfo");

            entity.Property(e => e.DeptId)
                .HasMaxLength(50)
                .HasColumnName("DeptID");
            entity.Property(e => e.DisplayName).HasMaxLength(128);
            entity.Property(e => e.HrCode).HasMaxLength(36);
            entity.Property(e => e.PartnerManager).HasMaxLength(50);
            entity.Property(e => e.Remark).HasMaxLength(500);
            entity.Property(e => e.WhenChanged).HasColumnType("datetime");
            entity.Property(e => e.WhoChanged).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
