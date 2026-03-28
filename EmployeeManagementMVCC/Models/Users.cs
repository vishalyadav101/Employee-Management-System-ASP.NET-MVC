using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeManagementMVCC.Models
{
    public class Users
    {

        public int UserID { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }

    }
}