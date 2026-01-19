using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDatabaseUsingDynamicBST
{
    internal class TreeNode
    {
        public Employee employee;
        public TreeNode left, right;

        public TreeNode(Employee employee)
        {
            this.employee = employee;
            left = right = null;

        }
    }
}
