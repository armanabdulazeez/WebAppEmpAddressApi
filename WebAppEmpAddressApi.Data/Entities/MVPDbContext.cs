using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebAppEmpAddressApi.Data.Entities;

public partial class MVPDbContext : DbContext
{
    public MVPDbContext()
    {
    }

    public MVPDbContext(DbContextOptions<MVPDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeesAddress> EmployeesAddresses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=AARMAN-LAPTOP\\SQLEXPRESS;Database=testdatabase ;uid=sa;pwd=Vofox@1234;Trust Server Certificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_Employees_UserId").IsUnique();

            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.Designation).HasMaxLength(50);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Salary).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.User).WithOne(p => p.Employee).HasForeignKey<Employee>(d => d.UserId);
        });

        modelBuilder.Entity<EmployeesAddress>(entity =>
        {
            entity.ToTable("EmployeesAddress");

            entity.HasIndex(e => e.EmployeeId, "IX_EmployeesAddress_EmployeeId");

            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.HouseName).HasMaxLength(50);
            entity.Property(e => e.HouseNo).HasMaxLength(20);
            entity.Property(e => e.Place).HasMaxLength(50);
            entity.Property(e => e.State).HasMaxLength(50);

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeesAddresses).HasForeignKey(d => d.EmployeeId);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.Username).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
