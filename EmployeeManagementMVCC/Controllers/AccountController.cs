using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EmployeeManagementMVCC.Controllers
{
    public class AccountController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString;
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string Username, string Password)
        {
            SqlConnection con = new SqlConnection(cs);

            string query = "select * from Users where Username=@u and Password=@p";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@u", Username);
            cmd.Parameters.AddWithValue("@p", Password);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                string role = dr["Role"].ToString();

                Session["Username"] = Username;
                Session["Role"] = role;

                if (role == "Admin")
                {
                    return RedirectToAction("Dashboard", "Employee");
                }
                else
                {
                    return RedirectToAction("MyProfile", "Employee");
                }
            }
            else
            {
                ViewBag.Message = "Invalid Login";
                return View();
            }

        }
        public ActionResult Register()
        {
            return View();
        }

        //[HttpPost]
        //public ActionResult Register(string Username, string Password, string Role)
        //{
        //    SqlConnection con = new SqlConnection(cs);

        //    string query = "insert into Users (Username,Password,Role) values (@u,@p,@r)";

        //    SqlCommand cmd = new SqlCommand(query, con);

        //    cmd.Parameters.AddWithValue("@u", Username);
        //    cmd.Parameters.AddWithValue("@p", Password);
        //    cmd.Parameters.AddWithValue("@r", Role);

        //    con.Open();
        //    cmd.ExecuteNonQuery();
        //    con.Close();

        //    return RedirectToAction("Login");
        //}
        //        [HttpPost]
        //        public ActionResult Register(string Username, string Password, string Role)
        //        {
        //            SqlConnection con = new SqlConnection(cs);

        //            con.Open();

        //            // 1. Insert into Users
        //            string query1 = "insert into Users (Username,Password,Role) values (@u,@p,@r)";
        //            SqlCommand cmd1 = new SqlCommand(query1, con);

        //            cmd1.Parameters.AddWithValue("@u", Username);
        //            cmd1.Parameters.AddWithValue("@p", Password);
        //            cmd1.Parameters.AddWithValue("@r", Role);

        //            cmd1.ExecuteNonQuery();

        //            // 2. Insert into Employees (for Employee only)
        //            if (Role == "Employee")
        //            {
        //                string query2 = "insert into Employees (Name,Email,Department,Salary,Photo) values (@n,'','','0','')";
        //                SqlCommand cmd2 = new SqlCommand(query2, con);

        //                cmd2.Parameters.AddWithValue("@n", Username);

        //                cmd2.ExecuteNonQuery();
        //            }

        //            con.Close();

        //            return RedirectToAction("Login");
        //        }
        //    }
        //}

        [HttpPost]
        public ActionResult Register(string Username, string Email, string Password, string Role, string Department, HttpPostedFileBase PhotoFile)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            // 1. Save image
            string fileName = "default.png";

            if (PhotoFile != null && PhotoFile.ContentLength > 0)
            {
                //fileName = System.IO.Path.GetFileName(PhotoFile.FileName);
                fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(PhotoFile.FileName);


                string path = Server.MapPath("~/Images/" + fileName);

                PhotoFile.SaveAs(path);
            } 

            // Insert into Users
            string query1 = "insert into Users (Username,Password,Role) values (@u,@p,@r)";
            SqlCommand cmd1 = new SqlCommand(query1, con);

            cmd1.Parameters.AddWithValue("@u", Username);
            cmd1.Parameters.AddWithValue("@p", Password);
            cmd1.Parameters.AddWithValue("@r", Role);

            cmd1.ExecuteNonQuery();

            // Insert into Employees
            if (Role == "Employee")
            {
                string query2 = @"insert into Employees 
        (Name,Email,Department,Salary,Photo) 
        values (@n,@e,@d,@s,@p)";

                SqlCommand cmd2 = new SqlCommand(query2, con);

                cmd2.Parameters.AddWithValue("@n", Username);
                cmd2.Parameters.AddWithValue("@e", Email);
                //cmd2.Parameters.AddWithValue("@d", "Not Assigned");
                cmd2.Parameters.AddWithValue("@d", Department);
                cmd2.Parameters.AddWithValue("@s", 10000);
                cmd2.Parameters.AddWithValue("@p", fileName);

                cmd2.ExecuteNonQuery();
            }

            con.Close();

            return RedirectToAction("Login");
        }
        public ActionResult Logout()
        {
            Session.Clear();   // sab session data remove
            Session.Abandon(); // session destroy

            return RedirectToAction("Login");
        }
    }
}