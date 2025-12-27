using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Areas.Student.Models;
using QuanLySinhVien.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;


namespace QuanLySinhVien.Areas.Student.Controllers
{
    [Area("Student")]
    public class ViewScoreController : Controller
    {
        private readonly DataContext _context;
        public ViewScoreController(DataContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            int? accountId = HttpContext.Session.GetInt32("AccountID");
            if (accountId == null)
                return RedirectToAction("Login", "Account");

            var account = _context.Accounts
                .FirstOrDefault(a => a.AccountID == accountId && a.Role == "Student");

            if (account == null)
                return Unauthorized();

            var student = _context.Students
                .FirstOrDefault(s => s.StudentCode == account.LinkedCode);

            if (student == null)
                return NotFound("Không tìm thấy sinh viên");

            int studentId = student.StudentID;

            var scores = _context.Scores
                .Include(s => s.Enrollment)
                    .ThenInclude(e => e.CourseClass)
                        .ThenInclude(cc => cc.Course)
                .Where(s => s.Enrollment.StudentID == studentId)
                .Select(s => new ViewScore
                {
                    CourseCode = s.Enrollment.CourseClass.Course.CourseCode,
                    CourseName = s.Enrollment.CourseClass.Course.CourseName,
                    Credit = s.Enrollment.CourseClass.Course.Credit,

                    RegularScore = s.RegularScore,
                    MidtermScore = s.MidtermScore,
                    FinalScore = s.FinalScore,
                    ProcessScore = s.ProcessScore,
                    TotalScore = s.TotalScore
                })
                .ToList();

            return View(scores);
        }
    }
}