using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace TEST_Demo.DatabaseContext
{
    public class CompanyDdContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=CompanyTest;Trusted_Connection=true;TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //modelBuilder.ApplyConfiguration(new EmployeeConfigration());
            //modelBuilder.ApplyConfiguration(new DepartmentConfigrations());
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CompanyDdContext).Assembly);
            //automatic aplly fluent api configration in same assembly
            //Implement interface IEntityTypeConfiguration<T>


            modelBuilder.Entity<Employee>().HasOne(E => E.MangedDepartment).WithOne(D => D.Manager)
    .HasForeignKey<Department>(D => D.DeptManagerId).OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<Address>().ToTable("EmployeeTable").HasKey(A=>A.EmpId);

            //modelBuilder.Entity<Employee>().HasOne(E => E.EmpAddress).WithOne(A => A.Employee)

            //modelBuilder.Entity<Employee>().ToTable("EmployeeTable").HasKey(A=>A.EmpId);

            //modelBuilder.Entity<Employee>().HasOne(E=>E.EmpAddress).WithOne(A => A.Employee)
            //    .HasForeignKey<Address>(A => A.EmpId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Employee>().OwnsOne(E => E.EmpAddress);

        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }


    }
}
//   "Server=.;Database=CompanyTest;Trusted_Connection=true;TrustServerCertificate=true"

