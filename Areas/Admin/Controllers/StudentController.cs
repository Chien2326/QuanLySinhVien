using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using PagedList.Core;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class StudentController : Controller
    {
        private readonly DataContext _context;
        public StudentController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 5; 
            var Students = _context.Students
                .Include(st => st.Major)  
                .Include(st => st.Class)  
                .OrderByDescending(fc => fc.StudentID);

            PagedList<tblStudent> models = new(Students, page, pageSize);

            return View(models);
        }

        public IActionResult Create()
        {
            LoadSelectLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(tblStudent student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(student);
        }
        
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var st = _context.Students.Find(id);
            if (st == null)
                return NotFound();
            return View(st);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delst = _context.Students.Find(id);
            if (delst == null)
                return NotFound();
            _context.Students.Remove(delst);
            _context.SaveChanges();
            return RedirectToAction("Index");        
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var st = _context.Students.Find(id);
            if (st == null)
                return NotFound();
            LoadSelectLists();
            return View(st);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(tblStudent st)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Update(st);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(st);
        }

        private void LoadSelectLists()
        {
            var mjList = _context.Majors
                .Select(m => new SelectListItem
                {
                    Text = m.MajorName,
                    Value = m.MajorID.ToString()
                })
                .ToList();

            mjList.Insert(0, new SelectListItem
            {
                Text = "--- Chọn ngành ---",
                Value = ""
            });

            ViewBag.mjList = mjList;

            var clList = _context.Classes
                .Select(m => new SelectListItem
                {
                    Text = m.ClassName,
                    Value = m.ClassID.ToString()
                })
                .ToList();

            clList.Insert(0, new SelectListItem
            {
                Text = "--- Chọn lớp ---",
                Value = ""
            });

            ViewBag.clList = clList;


            var gdList = new List<SelectListItem>
            {
                new SelectListItem { Text = "--- Chọn giới tính ---", Value = "" },
                new SelectListItem { Text = "Nam", Value = "true" },
                new SelectListItem { Text = "Nữ", Value = "false" },
                new SelectListItem { Text = "Khác", Value = "" }
            };
            ViewBag.gdList = gdList;
        }        


    }
}