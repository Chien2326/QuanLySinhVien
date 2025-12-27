using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using PagedList.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QuanLySinhVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DepartmentController : Controller
    {
        private readonly DataContext _context;
        public DepartmentController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 5; 
            var Department = _context.Departments
                .Include(fc => fc.Faculty)  
                .Include(lt => lt.Lecturer)  
                .OrderByDescending(fc => fc.DepartmentID);

            PagedList<tblDepartment> models = new(Department, page, pageSize);

            return View(models);
        }

        public IActionResult Create()
        {
            LoadSelectLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(tblDepartment department)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Add(department);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            LoadSelectLists();
            return View(department);
        }
        
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var st = _context.Departments.Find(id);
            if (st == null)
                return NotFound();
            return View(st);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var deldp = _context.Departments.Find(id);
            if (deldp == null)
                return NotFound();
            _context.Departments.Remove(deldp);
            _context.SaveChanges();
            return RedirectToAction("Index");        
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var st = _context.Departments.Find(id);
            if (st == null)
                return NotFound();

            LoadSelectLists();

            return View(st);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(tblDepartment department)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Update(department);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            LoadSelectLists();
            return View(department);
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