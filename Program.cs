using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TEST_Demo;
using TEST_Demo.DatabaseContext;
using Microsoft.EntityFrameworkCore;


namespace Test_S2;
    class Program
    {
        static void Main(string[] args)
        {

        using CompanyDdContext context = new CompanyDdContext();

        //var emp01 = context.Employees.FirstOrDefault();
        //emp01 = context.Employees.SingleOrDefault();
        //Console.WriteLine(emp01?.EmpName);

        //Employee employee = new Employee()
        //{
        //    EmpName = "Bosy",
        //    Age = 23,
        //    Email = "Boay@gmail.com",
        //    Password = "Bosy@123",
        //    Phonenumber = "9876543210",
        //    Salary = 15000
        //};
        #region ADD
        //var empstate = context.Entry<Employee>(employee).State;
        //Console.WriteLine(empstate);

        //context.Employees.Add(employee);
        //empstate = context.Entry<Employee>(employee).State;
        //Console.WriteLine(empstate);//added
        //context.SaveChanges();
        //Console.WriteLine("after save change");
        //empstate = context.Entry<Employee>(employee).State;
        //Console.WriteLine(empstate);//added  
        #endregion

        #region Retrive data
        //var emp01 = context.Set<Employee>().AsNoTracking().FirstOrDefault(E => E.EmpName == "Bosy");
        //if (emp01 is not null)
        //{
        //    Console.WriteLine(context.Entry(emp01).State);
        //    Console.WriteLine($"{emp01.EmpName}, {emp01.Salary}");
        //} 
        #endregion

        //var emp01= dbcontext.Employees.FirstOrDefault(E => E.EmpId==10);
        #region modify
        //         if (emp01 is not null)
        //         {
        //	Console.WriteLine($"Employee state = {context.Entry(emp01).State}");
        //             Console.WriteLine($"{emp01.EmpName}");
        //             emp01.EmpName = "ahmed";
        //             Console.WriteLine("after change");
        //	Console.WriteLine($"Employee state = {context.Entry(emp01).State}");
        //	Console.WriteLine($"{emp01.EmpName}");
        //	dbcontext.SaveChanges();
        //	Console.WriteLine($"Employee state = {context.Entry(emp01).State}");
        //	Console.WriteLine($"{emp01.EmpName}");
        //} 
        #endregion

        #region delete

        //        if (emp01 is not null)
        //        {
        //Console.WriteLine($"Employee state = {context.Entry(emp01).State}");
        //          Console.WriteLine($"{emp01.EmpName}");

        //            dbcontext.Employees.Remove(emp01);
        //Console.WriteLine("after remove");
        //Console.WriteLine($"Employee state = {context.Entry(emp01).State}");
        //Console.WriteLine($"{emp01.EmpName}");

        //            dbcontext.SaveChanges();
        //Console.WriteLine($"Employee state = {context.Entry(emp01).State}");
        //Console.WriteLine($"{emp01.EmpName}"); 
        #endregion
        //--------------------------------------S3--------------------------
        #region onetone
        //var emp01 = dbcontext.Employees.FirstOrDefault(E => E.EmpId == 12);
        //if (emp01 is not null)
        //{
        //    Console.WriteLine(emp01.EmpName);
        //    Console.WriteLine(emp01.EmpAddress?.Country);

        //}
        //var empadd = dbcontext.Set<Address>().FirstOrDefault(A => A.EmpId == 12);
        //if (empadd is not null)
        //{
        //    Console.WriteLine(empadd.Country);
        //} 
        #endregion





    }
}