using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeManagementMVCC.Models
{
    public class Employees
    {
        public int EmployeeID { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Department { get; set; }

        public int Salary { get; set; }

        public string Photo { get; set; }
    }
}