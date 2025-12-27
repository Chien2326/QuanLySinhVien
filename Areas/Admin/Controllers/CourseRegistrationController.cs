using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using PagedList.Core;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseRegistrationController : Controller
    {
        private readonly DataContext _context;
        public CourseRegistrationController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index(int page = 1)
        {

            int pageSize = 5;

            var courseregistration = _context.CourseRegistrations
                .Include(st => st.Student)
                .Include(cscl => cscl.CourseClass)
                .OrderByDescending(csrg => csrg.CourseRegistrationID);

            PagedList<tblCourseRegistration> models = new(courseregistration, page, pageSize);

            return View(models);
        }

        public IActionResult Create()
        {
            LoadSelectLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(tblCourseRegistration csrg)
        {

            if (ModelState.IsValid)
            {
                _context.CourseRegistrations.Add(csrg);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            LoadSelectLists();
            return View(csrg);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var cl = _context.CourseRegistrations.Find(id);
            if (cl == null)
                return NotFound();
            return View(cl);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delcsrg = _context.CourseRegistrations.Find(id);
            if (delcsrg == null)
                return NotFound();
            _context.CourseRegistrations.Remove(delcsrg);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var cl = _context.CourseRegistrations.Find(id);
            if (cl == null)
                return NotFound();

            LoadSelectLists();

            return View(cl);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(tblCourseRegistration csrg)
        {
            if (ModelState.IsValid)
            {
                _context.CourseRegistrations.Update(csrg);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(csrg);
        }
        private void LoadSelectLists()
        {
            var stList = _context.Students
                .Select(m => new SelectListItem
                {
                    Text = m.StudentCode,
                    Value = m.StudentID.ToString()
                })
                .ToList();

            stList.Insert(0, new SelectListItem
            {
                Text = "--- Chọn sinh viên ---",
                Value = ""
            });

            ViewBag.stList = stList;

            var csclList = _context.CourseClasses
                .Select(m => new SelectListItem
                {
                    Text = m.CourseClassCode,
                    Value = m.CourseClassID.ToString()
                })
                .ToList();

            csclList.Insert(0, new SelectListItem
            {
                Text = "--- Chọn lớp học phần ---",
                Value = ""
            });

            ViewBag.csclList = csclList;
        }
    }
}