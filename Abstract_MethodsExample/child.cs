using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_MethodsExample
{
    internal class child : InterfaceEmp
    {
        public void EmpCompany()
        {
            Console.WriteLine("Company Name: Microsoft");   
        }

        public void EmpDesignation()
        {
            Console.WriteLine("Designation: Hyderabad");

        }

        public void EmpSalary()
        {
            Console.WriteLine("Salary: 100000");
        }
    }
}
