using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDatabaseUsingDynamicBST
{
    internal class Employee
    {
        public int ID;
        public string Name;
        public string Department;

        public Employee(int id, string name, string department)
        {
            ID = id;
            Name = name;
            Department = department;
        }
    }
}
