using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace q5.Models;

public partial class Q5Context : DbContext
{
    public Q5Context()
    {
    }

    public Q5Context(DbContextOptions<Q5Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<MobileInfo> MobileInfos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=q5;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.ManufacturerId).HasName("PK__Manufact__357E5CC14F0ADB5F");

            entity.ToTable("Manufacturer");

            entity.Property(e => e.ManufacturerName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MobileInfo>(entity =>
        {
            entity.HasKey(e => e.MobileId).HasName("PK__MobileIn__D6D732D4F81BA223");

            entity.ToTable("MobileInfo");

            entity.Property(e => e.MobileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Manufacturer).WithMany(p => p.MobileInfos)
                .HasForeignKey(d => d.ManufacturerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MobileInf__Manuf__4CA06362");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
