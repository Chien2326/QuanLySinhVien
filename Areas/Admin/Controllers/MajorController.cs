using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using PagedList.Core;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MajorController : Controller
    {
        private readonly DataContext _context;
        public MajorController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Index(int page = 1)
        {
            int pageSize = 5; 
            var Majors = _context.Majors
                .Include(fc => fc.Faculty)  
                .OrderByDescending(fc => fc.MajorID);
            PagedList<tblMajor> models = new(Majors, page, pageSize);
            return View(models);
        }

        public IActionResult Create()
        {
            LoadSelectLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(tblMajor major)
        {
            if (ModelState.IsValid)
            {
                _context.Majors.Add(major);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(major);
        }
        
        
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var mj = _context.Majors.Find(id);
            if (mj == null)
                return NotFound();
            return View(mj);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delmj = _context.Majors.Find(id);
            if (delmj == null)
                return NotFound();
            _context.Majors.Remove(delmj);
            _context.SaveChanges();
           return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var mj = _context.Majors.Find(id);
            if (mj == null)
                return NotFound();
            LoadSelectLists();
            return View(mj);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(tblMajor mj)
        {
            if (ModelState.IsValid)
            {
                _context.Majors.Update(mj);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(mj);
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
        }
    }
}