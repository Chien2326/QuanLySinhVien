using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Utilities;

namespace QuanLySinhVien.Areas.Student.Controllers
{
    [Area("Student")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            
            if (!Functions.IsLogin() || Functions._Role != "Student")
                return RedirectToAction("Index", "Login", new { area = "" });

            
            return View();
        }

        public IActionResult Profile()
        {
            if (!Functions.IsLogin() || Functions._Role != "Student")
                return RedirectToAction("Index", "Login", new { area = "" });

            return View();
        }
    }
}