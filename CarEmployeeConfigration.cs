using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEST_Demo
{
    internal class CarEmployeeConfigration : IEntityTypeConfiguration<CarEmployee>
    {
        public void Configure(EntityTypeBuilder<CarEmployee> builder)
        {
            builder.HasOne(C=>C.Car).WithOne().HasForeignKey<CarEmployee>(CE=>CE.CarId);
            builder.HasOne(E=>E.Employee).WithOne().HasForeignKey<CarEmployee>(CE=>CE.EmployeeId);
            builder.HasKey(E => E.EmployeeId);
        }
    }
}
