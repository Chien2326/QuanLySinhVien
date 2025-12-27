using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using PagedList.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QuanLySinhVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseController : Controller
    {
        private readonly DataContext _context;
        public CourseController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 5; 
            var course = _context.Courses
                .Include(fc => fc.Faculty)  
                .Include(dp => dp.Department)  
                .OrderByDescending(fc => fc.CourseID);
            PagedList<tblCourse> models = new(course, page, pageSize);
            return View(models);
        }

        public IActionResult Create()
        {
            LoadSelectLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(tblCourse Course)
        {
            if (ModelState.IsValid)
            {
                _context.Courses.Add(Course);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(Course);
        }
        
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var st = _context.Courses.Find(id);
            if (st == null)
                return NotFound();
            return View(st);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delcs = _context.Courses.Find(id);
            if (delcs == null)
                return NotFound();
            _context.Courses.Remove(delcs);
            _context.SaveChanges();
            return RedirectToAction("Index");        
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var st = _context.Courses.Find(id);
            if (st == null)
                return NotFound();
            LoadSelectLists();
            return View(st);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(tblCourse Course)
        {
            if (ModelState.IsValid)
            {
                _context.Courses.Update(Course);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(Course);
        }

        private void LoadSelectLists()
        {
            var dpList = _context.Departments
                .Select(m => new SelectListItem
                {
                    Text = m.DepartmentName,
                    Value = m.DepartmentID.ToString()
                })
                .ToList();
            dpList.Insert(0, new SelectListItem
            {
                Text = "--- Chọn giảng viên ---",
                Value = ""
            });
            ViewBag.dpList = dpList;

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
        }   
    }
}