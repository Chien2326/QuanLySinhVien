using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using PagedList.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QuanLySinhVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseClassController : Controller
    {
        private readonly DataContext _context;
        public CourseClassController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 5; 
            var courseclass = _context.CourseClasses
                .Include(cs => cs.Course)  
                .Include(lt => lt.Lecturer)  
                .OrderByDescending(fc => fc.CourseClassID);
            PagedList<tblCourseClass> models = new(courseclass, page, pageSize);
            return View(models);
        }

        public IActionResult Create()
        {
            LoadSelectLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(tblCourseClass CourseClass)
        {
            if (ModelState.IsValid)
            {
                _context.CourseClasses.Add(CourseClass);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(CourseClass);
        }
        
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var cscl = _context.CourseClasses.Find(id);
            if (cscl == null)
                return NotFound();
            return View(cscl);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delcscl = _context.CourseClasses.Find(id);
            if (delcscl == null)
                return NotFound();
            _context.CourseClasses.Remove(delcscl);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var cscl = _context.CourseClasses.Find(id);
            if (cscl == null)
                return NotFound();
            LoadSelectLists();
            return View(cscl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(tblCourseClass courseClass)
        {
            if (ModelState.IsValid)
            {
                _context.CourseClasses.Update(courseClass);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(courseClass);
        }

        private void LoadSelectLists()
        {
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

            var csList = _context.Courses
                .Select(m => new SelectListItem
                {
                    Text = m.CourseName,
                    Value = m.CourseID.ToString()
                })
                .ToList();
            csList.Insert(0, new SelectListItem
            {
                Text = "--- Chọn học phần ---",
                Value = ""
            });

            ViewBag.csList = csList;
        }   
    }
}