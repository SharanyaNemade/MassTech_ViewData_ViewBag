using Microsoft.AspNetCore.Mvc;
using ViewData_Bag.Models;


namespace ViewData_Bag.Controllers
{
    public class EmpController : Controller
    {
        public IActionResult Index()
        {
            var e = new Employee()
            {
                Id = 1,
                Name = "Sharanya",
                Salary = 40000
            };

            return View(e);
        }

        public IActionResult Details()
        {

            var e = new List<Employee>()

            {
                new Employee { Id = 101, Name = "Sharanya", Salary = 40000 },
                new Employee { Id = 102, Name = "Shaurya", Salary = 55000 }
            };

            ViewData["data"] = e;
            ViewData["msg"] = "This message is from ViewData";

            return View(e);
        }


        public IActionResult Home()
        {
            ViewBag.msg = "The msg is from ViewBag";

            var e = new List<Employee>()

            {
                new Employee { Id = 101, Name = "Sharanya", Salary = 40000 },
                new Employee { Id = 102, Name = "Shaurya", Salary = 55000 }
            };

            ViewBag.data = e;
            return View();
        }
    }
}
