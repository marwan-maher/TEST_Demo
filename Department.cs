using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEST_Demo
{
    public class Department
    {
        public int DeptId { get; set; }

        public string DeptName { get; set; }

        public DateTime DateOfCreation { get; set; }

        public int Serial { get; set; }
        //fk
        //by conviention [Emplyeeid,Mangerid ]

        [ForeignKey("Manager")]
        public int? DeptManagerId { get; set; }

        // Navigation Property [one]
        //ef core==> department has one employee to manage [Mandtory]
        [InverseProperty(nameof(Employee.MangedDepartment))]
        public Employee Manager { get; set; }
       
        [InverseProperty(nameof(Employee.EmployeeDepartment))]
        public ICollection<Employee> Employees { get; set; }=new HashSet<Employee>();

    }

}
