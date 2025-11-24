using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEST_Demo
{
    internal class CarEmployee 
    {
        public int CarId { get; set; }
        public Car Car { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}
