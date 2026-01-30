using Microsoft.AspNetCore.Mvc;
using EmployeePayroll.Data;
using EmployeePayroll.Models;

namespace EmployeePayroll.Controllers
{
    public class EmployeeController : Controller  // <-- classic Controller
    {
        private readonly EmployeeDbContext employee_db;

        public EmployeeController(EmployeeDbContext context)
        {
            employee_db = context;
        }

        public IActionResult Index()
        {
            return View(); // Returns Index.cshtml
        }
    }
}