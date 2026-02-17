using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_MethodsExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            child Emp=new child();
            Emp.EmpCompany();
            Emp.EmpDesignation();
            Emp.EmpSalary();

            //Another Way to Call a methods of Interface by using Interface Reference Variable
            InterfaceEmp Emp1 = new child();
            Emp1.EmpCompany();
            Emp1.EmpDesignation();
            Emp1.EmpSalary();
        }
    }
}
