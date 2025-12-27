using Azure;
using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using PagedList.Core;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FacultyController : Controller
    {
        private readonly DataContext _context;
        public FacultyController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 5; 
            var Faculty = _context.Faculties
                .OrderByDescending(fc => fc.FacultyID);
            PagedList<tblFaculty> models = new(Faculty, page, pageSize);
            return View(models);
        }
        public IActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(tblFaculty faculty)
        {
            if (ModelState.IsValid)
            {
                _context.Faculties.Add(faculty);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(faculty);
        }
       
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var fc = _context.Faculties.Find(id);
            if (fc == null)
                return NotFound();
            return View(fc);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var delFC = _context.Faculties.Find(id);
            if (delFC == null)
                return NotFound();
            _context.Faculties.Remove(delFC);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var fc = _context.Faculties.Find(id);
            if (fc == null)
                return NotFound();
            return View(fc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(tblFaculty fc)
        {
            if (ModelState.IsValid)
            {
                _context.Faculties.Update(fc);
                _context.SaveChanges();
            return RedirectToAction("Index");
            }
            return View(fc);
        }

    }
}