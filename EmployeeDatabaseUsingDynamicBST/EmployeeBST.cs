using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDatabaseUsingDynamicBST
{
    internal class EmployeeBST
    {
        public TreeNode root;

        public TreeNode Insert(TreeNode node, Employee employee)
        {
            if(node == null)
            {
                return new TreeNode(employee);
            }
            if(employee.ID < node.employee.ID)
            {
                node.left = Insert(node.left, employee);
            }
            else if(employee.ID > node.employee.ID)
            {
                node.right = Insert(node.right, employee);
            }
            return node;
        }

        public Employee Search(TreeNode node, int id)
        {
            if(node == null)
            {
                return null;
            }
            if(node.employee.ID == id)
            {
                return node.employee;
            }
            if(id < node.employee.ID)
            {
                return Search(node.left, id);
            }
            else
            {
                return Search(node.right, id);
            }
        }

        public void InOrder(TreeNode node)
        {
            if(node != null)
            {
                InOrder(node.left);
                Console.WriteLine(
    "ID: " + node.employee.ID +
    ", Name: " + node.employee.Name +
    ", Department: " + node.employee.Department
);

                InOrder(node.right);
            }
        }
    }
}
