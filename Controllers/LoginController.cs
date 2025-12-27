using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using QuanLySinhVien.Utilities;

namespace QuanLySinhVien.Controllers
{
    public class LoginController : Controller
    {
        private readonly DataContext _context;
        public LoginController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(tblAccount user)
        {
            if (user == null) return NotFound();

            string pw = Functions.MD5Password(user.Password);

            var check = _context.Accounts.Where(u => (u.AccountName == user.AccountName) && (u.Password == pw))
                .FirstOrDefault();

            if (check == null)
            {
                TempData["ErrorMessage"] = "Sai tên đăng nhập hoặc mật khẩu!";
                return RedirectToAction("Index", "Login");
            }
            TempData["ErrorMessage"] = null;

            Functions._UserID = check.AccountID;
            Functions._UserName = check.AccountName ?? "";
            Functions._Email = check.Email ?? "";
            Functions._Role = check.Role ?? "";
            Functions._LinkedCode = check.LinkedCode ?? "";
            Functions._Message = string.Empty;

            switch (check.Role)
            {
                case "Admin":
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                case "Lecturer":
                    return RedirectToAction("Index", "Home", new { area = "Lecturer" });
                case "Student":
                    return RedirectToAction("Index", "Home", new { area = "Student" });
                default:
                    return RedirectToAction("Index", "Login");
            }
        }
    }
}