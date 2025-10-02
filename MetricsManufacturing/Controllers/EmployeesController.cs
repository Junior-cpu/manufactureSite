
using MetricsManufacturing_Base.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MetricsManufacturing.Controllers
{
    public class EmployeesController : Controller
    {
        // GET: Employees
        public ActionResult Index()
        {
            //var employees = new List<Employee>
            //{
            //    new Employee { Id = 1,Name ="Sr Operation Manager",ManagerId = 1},
            //    new Employee { Id = 1,Name ="Production Manager",ManagerId = 2},
            //    new Employee { Id = 1,Name ="Production Manager",ManagerId = 3},
            //    new Employee { Id = 1,Name ="Production Manager",ManagerId = 4},
            //    new Employee { Id = 1,Name ="Production Manager",ManagerId = 5},
            //    new Employee { Id = 1,Name ="Production Manager",ManagerId = 6},
            //    new Employee { Id = 1,Name ="Production Support Analyst",ManagerId = 7}
            //};
            return View();
        }
    }
}