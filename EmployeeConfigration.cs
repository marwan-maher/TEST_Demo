using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEST_Demo
{
    internal class EmployeeConfigration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> modelBuilder) 
        {
            modelBuilder.ToTable("EmployeeTable");
            modelBuilder.HasKey(E => E.EmpId);
            modelBuilder.Property(E => E.EmpId).UseIdentityColumn(10, 10);
            modelBuilder.Property(E => E.EmpName).HasColumnName("EmployeeName")
                .HasColumnType("varchar").HasMaxLength(50);
            modelBuilder.Property(E => E.Salary).HasPrecision(18, 2);
            modelBuilder.ToTable(T => T.HasCheckConstraint("CK_Employee_Range", "[Age] between 20 and 50"));
            modelBuilder.Property(E => E.Email).IsRequired();
            modelBuilder.Ignore(E => E.Username);


        }
    }
}
