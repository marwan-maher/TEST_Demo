using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEST_Demo
{
    internal class DepartmentConfigrations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> D)
        {
            D.ToTable("DepartmentTable", "Sales");
            D.HasKey(D => D.DeptId);
            D.Property(D => D.DeptId).UseIdentityColumn(10, 10);
            D.Property(D => D.DeptName).HasColumnName("DepartmentName")
            .HasColumnType("varchar").HasMaxLength(50).IsRequired(false).HasDefaultValue("Nigga");
            D.Property(D => D.DateOfCreation).HasAnnotation("DataType", "DateTime")
            .HasDefaultValueSql("GETDATE()");
            D.Ignore(D => D.Serial);
        }

    }
}
