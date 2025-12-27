using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Areas.Lecturer.Models;
using QuanLySinhVien.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Areas.Lecturer.Controllers
{
    [Area("Lecturer")]
    public class ScoreController : Controller
    {
        private readonly DataContext _context;
        public ScoreController(DataContext context)
        {
            _context = context;
        }
        // public IActionResult Index()
        // {
        //     var semesters = _context.CourseClasses
        //         .Select(x => new
        //         {
        //             x.AcademicYear,
        //             x.Semester
        //         })
        //         .Distinct()
        //         .OrderByDescending(x => x.AcademicYear)
        //         .ThenByDescending(x => x.Semester)
        //         .ToList();

        //     ViewBag.Semesters = semesters;
        //     return View();
        // }

        public IActionResult Index()
        {
            if (!QuanLySinhVien.Utilities.Functions.IsLogin() ||
                QuanLySinhVien.Utilities.Functions._Role != "Lecturer")
                return RedirectToAction("Index", "Login", new { area = "" });

            int lecturerId = GetCurrentLecturerId();

            var semesters = _context.CourseClasses
                .Where(cc => cc.LecturerID == lecturerId)
                .Select(cc => new
                {
                    cc.AcademicYear,
                    cc.Semester
                })
                .Distinct()
                .OrderByDescending(x => x.AcademicYear)
                .ThenByDescending(x => x.Semester)
                .ToList();

            ViewBag.Semesters = semesters;
            return View();
        }

        private int GetCurrentLecturerId()
        {
            var lecturerCode = QuanLySinhVien.Utilities.Functions._LinkedCode;

            return _context.Lecturers
                .Where(l => l.LecturerCode == lecturerCode)
                .Select(l => l.LecturerID)
                .FirstOrDefault();
        }

        [HttpGet]
        public IActionResult GetCourseClass(string academicYear, int semester)
        {
                // int lecturerId = GetCurrentLecturerId();

                // var classes = _context.CourseClasses
                //         .Where(cc =>
                //         cc.Semester == semester &&
                //         cc.AcademicYear == academicYear &&
                //         cc.LecturerID == lecturerId)
                //         .Select(cc => new
                //         {
                //         id = cc.CourseClassID,
                //         name = cc.CourseClassCode + " - " + cc.Course.CourseName
                //         })
                //         .ToList();

                // return Json(classes);

                int lecturerId = GetCurrentLecturerId();

                var classes = _context.CourseClasses
                    .Where(c =>
                        c.AcademicYear == academicYear &&
                        c.Semester == semester &&
                        c.LecturerID == lecturerId)

                    .Join(_context.Courses,
                        cc => cc.CourseID,
                        c => c.CourseID,
                        (cc, c) => new
                        {
                            cc.CourseClassID,
                            cc.CourseClassCode,
                            c.CourseName
                        })
                    .OrderBy(x => x.CourseClassCode)
                    .ToList();

                return Json(classes);
        }


        [HttpGet]
        public IActionResult GetClassData(int courseClassID)
        {
            int lecturerId = GetCurrentLecturerId();

            var courseClass = _context.CourseClasses
                .FirstOrDefault(cc =>
                    cc.CourseClassID == courseClassID &&
                    cc.LecturerID == lecturerId);

            if (courseClass == null)
                return Json(new { error = "Bạn không có quyền truy cập lớp học phần này" });
                    
            if (courseClassID <= 0)
            {
                return Json(null); 
            }

            var weights = _context.CourseClasses
                .Where(x => x.CourseClassID == courseClassID)
                .Select(x => new
                {
                    regularWeight = x.RegularWeight,
                    midtermWeight = x.MidtermWeight,
                    progressWeight = x.ProgressWeight,
                    finalWeight = x.FinalWeight
                })

                .FirstOrDefault();

            if (weights == null)
                return Json(null); 

            var students = _context.Enrollments
                .Where(e => e.CourseClassID == courseClassID)
                .Join(_context.Students,
                    e => e.StudentID,
                    s => s.StudentID,
                    (e, s) => new { e, s })
                .GroupJoin(_context.Scores,
                    es => es.e.EnrollmentID,
                    sc => sc.EnrollmentID,
                    (es, sc) => new { es, sc = sc.FirstOrDefault() })
                .Select(x => new
                {
                    x.es.e.EnrollmentID,
                    x.es.s.StudentCode,
                    x.es.s.FullName,

                    RegularScore = x.sc != null ? x.sc.RegularScore : 0,
                    MidtermScore = x.sc != null ? x.sc.MidtermScore : 0,
                    FinalScore = x.sc != null ? x.sc.FinalScore : 0,
                    ProcessScore = x.sc != null ? x.sc.ProcessScore : 0,
                    TotalScore = x.sc != null ? x.sc.TotalScore : 0
                })
                .OrderBy(x => x.StudentCode)
                .ToList();

            return Json(new { weights, students });
        }

        // [HttpPost]
        // public IActionResult SaveScores([FromBody] List<ScoreInput> scores)
        // {
        //     if (scores == null || !scores.Any())
        //         return Json(new { success = false, message = "Không có dữ liệu để lưu!" });

        //     foreach (var item in scores)
        //     {
        //         var existing = _context.Scores
        //             .FirstOrDefault(x => x.EnrollmentID == item.EnrollmentID);

        //         if (existing == null)
        //         {
        //             var newScore = new tblScore
        //             {
        //                 EnrollmentID = item.EnrollmentID,
        //                 RegularScore = item.RegularScore,
        //                 MidtermScore = item.MidtermScore,
        //                 FinalScore = item.FinalScore,
        //                 ProcessScore = item.ProcessScore,
        //                 TotalScore = item.TotalScore
        //             };
        //             _context.Scores.Add(newScore);
        //         }
        //         else
        //         {
        //             existing.RegularScore = item.RegularScore;
        //             existing.MidtermScore = item.MidtermScore;
        //             existing.FinalScore = item.FinalScore;
        //             existing.ProcessScore = item.ProcessScore;
        //             existing.TotalScore = item.TotalScore;

        //             _context.Scores.Update(existing);
        //         }
        //     }

        //     _context.SaveChanges();
        //     return Json(new { success = true, message = "Lưu điểm thành công!" });
        // }

        [HttpPost]
        public IActionResult SaveScores([FromBody] List<ScoreInput> scores)
        {
            if (scores == null || !scores.Any())
                return Json(new { success = false, message = "Không có dữ liệu!" });

            int lecturerId = GetCurrentLecturerId();

            // Lấy EnrollmentID đầu tiên → suy ra CourseClass
            var enrollmentId = scores.First().EnrollmentID;

            var courseClassId = _context.Enrollments
                .Where(e => e.EnrollmentID == enrollmentId)
                .Select(e => e.CourseClassID)
                .FirstOrDefault();

            var isOwner = _context.CourseClasses
                .Any(cc => cc.CourseClassID == courseClassId &&
                        cc.LecturerID == lecturerId);

            if (!isOwner)
                return Json(new { success = false, message = "Bạn không có quyền nhập điểm lớp này!" });

            // --- đủ quyền → lưu điểm ---
            foreach (var item in scores)
            {
                var existing = _context.Scores
                    .FirstOrDefault(x => x.EnrollmentID == item.EnrollmentID);

                if (existing == null)
                {
                    _context.Scores.Add(new tblScore
                    {
                        EnrollmentID = item.EnrollmentID,
                        RegularScore = item.RegularScore,
                        MidtermScore = item.MidtermScore,
                        FinalScore = item.FinalScore,
                        ProcessScore = item.ProcessScore,
                        TotalScore = item.TotalScore
                    });
                }
                else
                {
                    existing.RegularScore = item.RegularScore;
                    existing.MidtermScore = item.MidtermScore;
                    existing.FinalScore = item.FinalScore;
                    existing.ProcessScore = item.ProcessScore;
                    existing.TotalScore = item.TotalScore;
                }
            }

            _context.SaveChanges();
            return Json(new { success = true, message = "Lưu điểm thành công!" });
        }

    }
}
