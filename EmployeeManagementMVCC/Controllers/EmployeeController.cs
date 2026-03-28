using EmployeeManagementMVCC.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EmployeeManagementMVCC.Controllers
{

    public class EmployeeController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["Username"] == null)
            {
                filterContext.Result = RedirectToAction("Login", "Account");
            }
        }
        // GET: Employee
        string cs = ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString;

        public ActionResult Dashboard()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            SqlConnection con = new SqlConnection(cs);

            con.Open();

            // Total Employees
            SqlCommand cmd1 = new SqlCommand("select count(*) from Employees", con);
            int totalEmployees = (int)cmd1.ExecuteScalar();

            // Total Departments
            SqlCommand cmd2 = new SqlCommand("select count(distinct Department) from Employees", con);
            int totalDepartments = (int)cmd2.ExecuteScalar();

            // Recent Employees (Last 5)
            List<Employees> recentList = new List<Employees>();

            SqlCommand cmd3 = new SqlCommand("select top 5 * from Employees order by EmployeeID desc", con);

            SqlDataReader dr = cmd3.ExecuteReader();

            while (dr.Read())
            {
                Employees emp = new Employees();

                emp.EmployeeID = Convert.ToInt32(dr["EmployeeID"]);
                emp.Name = dr["Name"].ToString();
                emp.Department = dr["Department"].ToString();

                recentList.Add(emp);
            }

            dr.Close();

            ViewBag.RecentEmployees = recentList;   

            ViewBag.TotalEmployees = totalEmployees;
            ViewBag.TotalDepartments = totalDepartments;
            ViewBag.Username = Session["Username"];

            con.Close();

            return View();
        }

        public ActionResult AddEmployee()
        {
            if (Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        public ActionResult AddEmployee(string Name, string Email, string Department, int Salary, HttpPostedFileBase PhotoFile)
        {
            if (Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            string filename = "";

            //if (PhotoFile != null)
            //{
            //    filename = System.IO.Path.GetFileName(PhotoFile.FileName);
            //    string path = Server.MapPath("~/Images/" + filename);
            //    PhotoFile.SaveAs(path);
            //}
            if (PhotoFile != null && PhotoFile.ContentLength > 0)
            {
                filename = System.IO.Path.GetFileName(PhotoFile.FileName);

                string folderPath = Server.MapPath("~/Images");

                string path = System.IO.Path.Combine(folderPath, filename);

                PhotoFile.SaveAs(path);
            }

            SqlConnection con = new SqlConnection(cs);

            string query = "insert into Employees(Name,Email,Department,Salary,Photo) values(@Name,@Email,@Department,@Salary,@Photo)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Name", Name);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Department", Department);
            cmd.Parameters.AddWithValue("@Salary", Salary);
            cmd.Parameters.AddWithValue("@Photo", filename);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("EmployeeList");
        }

        //public ActionResult EmployeeList(string search)
        //{
        //    List<Employees> list = new List<Employees>();

        //    SqlConnection con = new SqlConnection(cs);

        //    string query;

        //    if (!string.IsNullOrEmpty(search))
        //    {
        //        query = "select * from Employees where Name like '%'+@search+'%'";
        //    }
        //    else
        //    {
        //        query = "select * from Employees";
        //    }

        //    SqlCommand cmd = new SqlCommand(query, con);

        //    cmd.Parameters.AddWithValue("@search", search ?? "");

        //    con.Open();

        //    SqlDataReader dr = cmd.ExecuteReader();

        //    while (dr.Read())
        //    {
        //        Employees emp = new Employees();

        //        emp.EmployeeID = Convert.ToInt32(dr["EmployeeID"]);
        //        emp.Name = dr["Name"].ToString();
        //        emp.Email = dr["Email"].ToString();
        //        emp.Department = dr["Department"].ToString();
        //        emp.Salary = Convert.ToInt32(dr["Salary"]);
        //        emp.Photo = dr["Photo"].ToString();

        //        list.Add(emp);
        //    }

        //    con.Close();

        //    return View(list);
        //}
        public ActionResult EmployeeList(string search, string department)
        {
            List<Employees> list = new List<Employees>();

            SqlConnection con = new SqlConnection(cs);

            string query = "select * from Employees where 1=1";

            if (!string.IsNullOrEmpty(search))
            {
                query += " and Name like '%'+@search+'%'";
            }

            if (!string.IsNullOrEmpty(department))
            {
                query += " and Department=@department";
            }

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@search", search ?? "");
            cmd.Parameters.AddWithValue("@department", department ?? "");

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Employees emp = new Employees();

                emp.EmployeeID = Convert.ToInt32(dr["EmployeeID"]);
                emp.Name = dr["Name"].ToString();
                emp.Email = dr["Email"].ToString();
                emp.Department = dr["Department"].ToString();
                emp.Salary = Convert.ToInt32(dr["Salary"]);
                emp.Photo = dr["Photo"].ToString();

                list.Add(emp);
            }

            con.Close();

            return View(list);
        }
        public ActionResult EditEmployee(int id)
        {
            if (Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            Employees emp = new Employees();

            SqlConnection con = new SqlConnection(cs);

            string query = "select * from Employees where EmployeeID=@id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                emp.EmployeeID = Convert.ToInt32(dr["EmployeeID"]);
                emp.Name = dr["Name"].ToString();
                emp.Email = dr["Email"].ToString();
                emp.Department = dr["Department"].ToString();
                emp.Salary = Convert.ToInt32(dr["Salary"]);
            }

            con.Close();

            return View(emp);
        }

        [HttpPost]
        public ActionResult EditEmployee(Employees emp)
        {
            if (Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            SqlConnection con = new SqlConnection(cs);

            string query = "update Employees set Name=@Name,Email=@Email,Department=@Department,Salary=@Salary where EmployeeID=@id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Name", emp.Name);
            cmd.Parameters.AddWithValue("@Email", emp.Email);
            cmd.Parameters.AddWithValue("@Department", emp.Department);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            cmd.Parameters.AddWithValue("@id", emp.EmployeeID);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("EmployeeList");
        }

        public ActionResult DeleteEmployee(int id)
        {
            if (Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            SqlConnection con = new SqlConnection(cs);

            string query = "delete from Employees where EmployeeID=@id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("EmployeeList");
        }
        public ActionResult Details(int id)
        {
            Employees emp = new Employees();

            SqlConnection con = new SqlConnection(cs);

            string query = "select * from Employees where EmployeeID=@id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                emp.EmployeeID = Convert.ToInt32(dr["EmployeeID"]);
                emp.Name = dr["Name"].ToString();
                emp.Email = dr["Email"].ToString();
                emp.Department = dr["Department"].ToString();
                emp.Salary = Convert.ToInt32(dr["Salary"]);
                emp.Photo = dr["Photo"].ToString();
            }

            con.Close();

            return View(emp);
        }
        public ActionResult MyProfile()
        {
            string username = Session["Username"].ToString();

            Employees emp = new Employees();

            SqlConnection con = new SqlConnection(cs);

            string query = "select * from Employees where Name=@name";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", username);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                emp.EmployeeID = Convert.ToInt32(dr["EmployeeID"]);
                emp.Name = dr["Name"].ToString();
                emp.Email = dr["Email"].ToString();
                emp.Department = dr["Department"].ToString();
                emp.Salary = Convert.ToInt32(dr["Salary"]);
                emp.Photo = dr["Photo"].ToString();
            }

            con.Close();

            return View(emp);
        }
    }
}
    
