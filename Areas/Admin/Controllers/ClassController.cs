using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using PagedList.Core;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ClassController : Controller
    {
        private readonly DataContext _context;
        public ClassController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Index(int page = 1)
        {
            int pageSize = 5; 
            var classes = _context.Classes
                .Include(fc => fc.Faculty)  
                .Include(fc => fc.Lecturer)
                .OrderByDescending(fc => fc.ClassID);
            PagedList<tblClass> models = new(classes, page, pageSize);
            return View(models);
        }
        public IActionResult Create()
        {
            LoadSelectLists();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(tblClass classes)
        {
            if (ModelState.IsValid)
            {
                _context.Classes.Add(classes);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(classes);
        }
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var cl = _context.Classes.Find(id);
            if (cl == null)
                return NotFound();
            return View(cl);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delcl = _context.Classes.Find(id);
            if (delcl == null)
                return NotFound();
            _context.Classes.Remove(delcl);
            _context.SaveChanges();
           return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var cl = _context.Classes.Find(id);
            if (cl == null)
                return NotFound();
            LoadSelectLists();
            return View(cl);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(tblClass cl)
        {
            if (ModelState.IsValid)
            {
                _context.Classes.Update(cl);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(cl);
        }
        private void LoadSelectLists()
        {
            var fcList = _context.Faculties
                .Select(m => new SelectListItem
                {
                    Text = m.FacultyName,
                    Value = m.FacultyID.ToString()
                })
                .ToList();
            fcList.Insert(0, new SelectListItem
            {
                Text = "--- Chọn khoa ---",
                Value = ""
            });
            ViewBag.fcList = fcList;
            
            var ltList = _context.Lecturers
                .Select(m => new SelectListItem
                {
                    Text = m.FullName,
                    Value = m.LecturerID.ToString()
                })
                .ToList();
            ltList.Insert(0, new SelectListItem
            {
                Text = "--- Chọn giảng viên ---",
                Value = ""
            });
            ViewBag.ltList = ltList;
        }

    }
}