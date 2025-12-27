using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Utilities;

namespace QuanLySinhVien.Areas.Lecturer.Controllers
{
    [Area("Lecturer")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            
            if (!Functions.IsLogin() || Functions._Role != "Lecturer")
                return RedirectToAction("Index", "Login", new { area = "" });

            // Chỉ hiển thị dữ liệu của sinh viên hiện tại
            // ViewBag.LecturerID = Functions._LinkedCode;
            return View();
        
        }
         public IActionResult Profile()
        {
            if (!Functions.IsLogin() || Functions._Role != "Lecturer")
                return RedirectToAction("Index", "Login", new { area = "" });

            return View();
        }
    }
}