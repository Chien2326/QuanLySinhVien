using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Controllers
{
    [Area("Admin")]
    public class StatisticController : Controller
    {
        private readonly DataContext _context;
        public StatisticController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetTop5Majors()
        {
            var data = _context.vwTop5MajorByStudentCounts
                .Select(x => new vwTop5MajorByStudentCount
                {
                    MajorName = x.MajorName,
                    StudentCount = x.StudentCount
                }).ToList();

            return Json(data);
        }

        public IActionResult GetAdmissionsRecent7Years()
        {
            var data = _context.vwRecent7YearAdmissionses
                .OrderBy(x => x.AdmissionYear)
                .ToList();

            return Json(data);
        }
    }
}