using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using QuanLySinhVien.Utilities;

namespace QuanLySinhVien.Controllers
{
    public class RegisterController : Controller
    {
        private readonly DataContext _context;
        public RegisterController(DataContext context)
        {
            _context = context;
        }
         [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(tblAccount auser)
        {
            if (auser == null) return NotFound();

            var check = _context.Accounts.FirstOrDefault(u => (u.AccountName == auser.AccountName));
            if (check != null)
            {
                Functions._Message = "Tên tài khoản đã tồn tại!";
                return RedirectToAction("Index", "Register");
            }
            auser.Password = Functions.MD5Password(auser.Password);
            auser.IsActive = true;
            _context.Accounts.Add(auser);
            _context.SaveChanges();
            Functions._Message = "Đăng ký thành công, vui lòng đăng nhập.";
            Console.WriteLine("Saved hash: " + auser.Password);

            return RedirectToAction("Index", "Login");
        }
    }
}