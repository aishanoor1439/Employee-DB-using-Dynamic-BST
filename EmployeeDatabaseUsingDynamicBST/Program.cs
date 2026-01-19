using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDatabaseUsingDynamicBST
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeBST bst = new EmployeeBST();

            bst.root = bst.Insert(bst.root, new Employee(50, "Ali", "IT"));
            bst.Insert(bst.root, new Employee(30, "Aisha", "HR"));
            bst.Insert(bst.root, new Employee(70, "Bilal", "Finance"));
            bst.Insert(bst.root, new Employee(20, "Sara", "Admin"));
            bst.Insert(bst.root, new Employee(40, "Hina", "Marketing"));
            bst.Insert(bst.root, new Employee(60, "Usman", "IT"));
            bst.Insert(bst.root, new Employee(80, "Zain", "Sales"));
            bst.Insert(bst.root, new Employee(10, "Noor", "HR"));
            bst.Insert(bst.root, new Employee(35, "Amna", "Admin"));
            bst.Insert(bst.root, new Employee(45, "Hamza", "Finance"));

            int searchID = 40;
            Employee found = bst.Search(bst.root, searchID);

            if(found != null)
            {
                Console.WriteLine("Employee found: " + found.Name);
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }

            Console.WriteLine("Employees in Ascending Order: ");
            bst.InOrder(bst.root);
        }
    }
}
