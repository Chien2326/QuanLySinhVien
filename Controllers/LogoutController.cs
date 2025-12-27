using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Models;
using QuanLySinhVien.Utilities;

namespace QuanLySinhVien.Controllers
{
    public class LogoutController : Controller
    {
        private readonly DataContext _context;
        public LogoutController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Logout()
        {
            Functions.Logout();
            TempData.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}