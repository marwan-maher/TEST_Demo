using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEST_Demo
{
    public class Employee
    {
        public int EmpId { get; set; }




        public string? EmpName { get; set; }


        public decimal Salary { get; set; }

        public int Age { get; set; }



        public string Email { get; set; }



        public string? Password { get; set; }


        public string? PhoneNumber { get; set; }

        public string Username => Email.Split('@')[0];//computed column

        //Navigation Property [one]
        //ef core==> employee may manage one department [optional]
        [InverseProperty(nameof(Department.Manager))]
        public Department? MangedDepartment { get; set; }

        public Address EmpAddress { get; set; } = null!;
        [InverseProperty(nameof(Department.Employees))]
        public Department EmployeeDepartment { get; set; } = null!;
        
        [ForeignKey(nameof(EmployeeDepartment))]
        public int DepartmentId { get; set; }

    }
}
