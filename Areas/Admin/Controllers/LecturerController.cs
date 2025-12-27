using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using PagedList.Core;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LecturerController : Controller
    {
        private readonly DataContext _context;
        public LecturerController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 5;
            var lecturers = _context.Lecturers
                .Include(fc => fc.Faculty)
                .OrderByDescending(lt => lt.LecturerID);

            PagedList<tblLecturer> models = new(lecturers, page, pageSize);

            return View(models);
        }
        public IActionResult Create()
        {
            LoadSelectLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(tblLecturer lecturer)
        {
            if (ModelState.IsValid)
            {
                _context.Lecturers.Add(lecturer);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(lecturer);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var lt = _context.Lecturers.Find(id);
            if (lt == null)
                return NotFound();
            return View(lt);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var dellt = _context.Lecturers.Find(id);
            if (dellt == null)
                return NotFound();
            _context.Lecturers.Remove(dellt);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();
            var st = _context.Lecturers.Find(id);
            if (st == null)
                return NotFound();
            LoadSelectLists();
            return View(st);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(tblLecturer lt)
        {
            if (ModelState.IsValid)
            {
                _context.Lecturers.Update(lt);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadSelectLists();
            return View(lt);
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