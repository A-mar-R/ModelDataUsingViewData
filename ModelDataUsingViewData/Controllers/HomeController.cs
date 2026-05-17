using Microsoft.AspNetCore.Mvc;
using ModelDataUsingViewData.Models;
using System.Diagnostics;

namespace ModelDataUsingViewData.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            Employee emp = new Employee()
            {
                EmpId = 101,
                EmpName = "John Doe",
                Designation = "Software Engineer",
                Salary = 60000
            };

            var emp1 = new List<Employee>
            {
               new Employee { EmpId = 101, EmpName = "John Doe", Designation = "Software Engineer", Salary = 60000 },
                new Employee { EmpId = 102, EmpName = "Jane Smith", Designation = "Project Manager", Salary = 80000 },
                new Employee { EmpId = 103, EmpName = "Michael Johnson", Designation = "QA Engineer", Salary = 55000 },
            };

             ViewData["myEmployee"] = emp;
             ViewData["myEmployee1"] = emp1;
            //ViewBag.myEmployee = emp;
            //TempData["myEmployee"] = emp;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
