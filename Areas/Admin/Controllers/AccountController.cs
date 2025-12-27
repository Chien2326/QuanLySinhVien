using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PagedList.Core;
using QuanLySinhVien.Models;
using QuanLySinhVien.Utilities;

namespace QuanLySinhVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly DataContext _context;
        public AccountController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Index(int page = 1)
        {
            int pageSize = 5;
            var account = _context.Accounts
                .OrderByDescending(ac => ac.AccountID);
            PagedList<tblAccount> models = new(account, page, pageSize);
            return View(models);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(tblAccount account)
        {
            if (ModelState.IsValid)
            {
                // Mã hóa trước khi lưu
                account.Password = Functions.MD5Password(account.Password);
                account.IsActive = true;
                _context.Accounts.Add(account);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(account);
        }
        public IActionResult Delete(int? id)
        {
            if (id==null || id==0)
                return NotFound();
            var ac = _context.Accounts.Find(id);
            if (ac==null)
                return NotFound();
            return View(ac);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delAC = _context.Accounts.Find(id);
            if(delAC==null)
                return NotFound();
            _context.Accounts.Remove(delAC);
            _context.SaveChanges();
            return RedirectToAction ("Index");
        }
        public IActionResult Edit(int? id)
        {
            if(id==null || id==0)
                return NotFound();
            var edAC = _context.Accounts.Find(id);
            if(edAC==null)
                return NotFound();
            return View(edAC);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(tblAccount account)
        {
            if (!ModelState.IsValid)
                return View(account);
            var oldAcc = _context.Accounts.AsNoTracking().FirstOrDefault(a => a.AccountID == account.AccountID);
            if (oldAcc == null)
                return NotFound();
            if (string.IsNullOrEmpty(account.Password))
            {
                account.Password = oldAcc.Password;
            }
            else
            {
                account.Password = Functions.MD5Password(account.Password);
            }
            _context.Accounts.Update(account);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}