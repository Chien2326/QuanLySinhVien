using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Areas.Lecturer.Models;
using QuanLySinhVien.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using QuanLySinhVien.ViewModels;

namespace QuanLySinhVien.Areas.Lecturer.Controllers
{
        [Area("Lecturer")]
        public class AttendanceController : Controller
        {
                private readonly DataContext _context;
                public AttendanceController(DataContext context)
                {
                        _context = context;
                }
                
                public IActionResult Index()
                {
                if (!QuanLySinhVien.Utilities.Functions.IsLogin() ||
                        QuanLySinhVien.Utilities.Functions._Role != "Lecturer")
                        return RedirectToAction("Index", "Login", new { area = "" });

                int lecturerId = GetCurrentLecturerId();

                var semesterYears = _context.CourseClasses
                        .Where(cc => cc.LecturerID == lecturerId)
                        .Select(cc => new { cc.Semester, cc.AcademicYear })
                        .Distinct()
                        .OrderByDescending(x => x.AcademicYear)
                        .ThenByDescending(x => x.Semester)
                        .ToList();

                ViewBag.SemesterYears = semesterYears.Select(x =>
                        new SelectListItem
                        {
                        Text = $"{x.AcademicYear} - Học kỳ {x.Semester}",
                        Value = $"{x.Semester}|{x.AcademicYear}"
                        }).ToList();

                return View();
                }

                private int GetCurrentLecturerId()
                {
                var lecturerCode = QuanLySinhVien.Utilities.Functions._LinkedCode;

                        var lecturerId = _context.Lecturers
                                .Where(l => l.LecturerCode == lecturerCode)
                                .Select(l => l.LecturerID)
                                .FirstOrDefault();

                        return lecturerId;
                }
                [HttpGet]
                public IActionResult GetCourseClasses(int semester, string academicYear)
                {
                        int lecturerId = GetCurrentLecturerId();

                        var classes = _context.CourseClasses
                                .Where(cc =>
                                cc.Semester == semester &&
                                cc.AcademicYear == academicYear &&
                                cc.LecturerID == lecturerId)
                                .Select(cc => new
                                {
                                id = cc.CourseClassID,
                                name = cc.CourseClassCode + " - " + cc.Course.CourseName
                                })
                                .ToList();

                        return Json(classes);
                }

                [HttpGet]
                public IActionResult GetSessionsByCourseClass(int courseClassId)
                {
                        var sessions = _context.Sessions
                                .Where(s => s.CourseClassID == courseClassId)
                                .OrderBy(s => s.SessionOrder)
                                .Select(s => new
                                {
                                        id = s.SessionID,
                                        name = $"Buổi {s.SessionOrder}",
                                        date = s.SessionDate.Value.ToString("dd/MM/yyyy")
                                })
                                .ToList();
                        return Json(sessions);
                }

                [HttpPost]
                [ValidateAntiForgeryToken]
                public IActionResult SaveAttendance(AttendanceViewModel model)
                {
                        if (model.Records == null || !model.Records.Any())
                        {
                                TempData["ErrorMessage"] = "Không có bản ghi nào để lưu.";
                                return RedirectToAction("Index");
                        }

                        foreach (var record in model.Records)
                        {
                                var attendanceEntry = _context.Attendances.FirstOrDefault(a => a.AttendanceID == record.AttendanceID);

                                if (attendanceEntry != null)
                                {

                                        attendanceEntry.AttendanceStatus = record.Status;

                                        _context.Attendances.Update(attendanceEntry);
                                }
                                else if (record.EnrollmentID > 0)
                                {

                                        var newAttendance = new tblAttendance
                                        {
                                                EnrollmentID = record.EnrollmentID,
                                                SessionID = model.SessionID,
                                                AttendanceStatus = record.Status,
                                                Note = record.Note
                                        };
                                        _context.Attendances.Add(newAttendance);
                                }
                        }

                        _context.SaveChanges();
                        TempData["SuccessMessage"] = $"Đã lưu điểm danh cho Buổi {model.SessionOrder} thành công!";
                        return RedirectToAction("Index");
                }

                [HttpGet]
                public IActionResult GetAttendanceForm(int sessionId)
                {
                       try
                        {
                                int lecturerId = GetCurrentLecturerId();

                                var session = _context.Sessions
                                .Include(s => s.CourseClass)
                                .FirstOrDefault(s => s.SessionID == sessionId);

                                
                                if (session == null ||
                                session.CourseClass == null ||
                                session.CourseClass.LecturerID != lecturerId)
                                {
                                return Content("Bạn không có quyền điểm danh lớp học phần này.", "text/html");
                                }

                                var viewModel = CreateAttendanceViewModel(sessionId);

                                if (viewModel == null)
                                {
                                return Content("Không tìm thấy thông tin Buổi học/Lớp học phần.", "text/html"); 
                                }

                                return PartialView("_AttendanceFormPartial", viewModel);

                                

                        }
                        catch (Exception ex)
                        {
                                return Content($"LỖI SERVER TẢI FORM: {ex.Message} - Stack: {ex.StackTrace}", "text/html");
                        }
                }

                private AttendanceViewModel CreateAttendanceViewModel(int sessionId)
                {
                        var session = _context.Sessions
                                .Include(s => s.CourseClass)
                                .FirstOrDefault(s => s.SessionID == sessionId);

                        if (session == null || session.CourseClass == null) return null;

                        var enrollments = _context.Enrollments
                                .Include(e => e.Student)
                                .Where(e => e.CourseClassID == session.CourseClassID)
                                .ToList();

                        var currentAttendances = _context.Attendances
                                .Where(a => a.SessionID == sessionId)
                                .ToDictionary(a => a.EnrollmentID, a => a);

                        var viewModel = new AttendanceViewModel
                        {
                                SessionID = sessionId,
                                SessionOrder = session.SessionOrder,
                                SessionDate = session.SessionDate.Value,
                                CourseClassName = session.CourseClass.CourseClassCode,
                                Records = enrollments.Select(e => new AttendanceRecord
                                {
                                        EnrollmentID = e.EnrollmentID,
                                        StudentID = e.StudentID,
                                        StudentCode = e.Student?.StudentCode ?? "N/A",
                                        FullName = e.Student?.FullName ?? "N/A",
                                        Status = currentAttendances.ContainsKey(e.EnrollmentID) ?
                                        currentAttendances[e.EnrollmentID].AttendanceStatus :
                                        "CM",
                                        Note = currentAttendances.ContainsKey(e.EnrollmentID) ?
                                        currentAttendances[e.EnrollmentID].Note : "",
                                        AttendanceID = currentAttendances.ContainsKey(e.EnrollmentID) ?
                                                currentAttendances[e.EnrollmentID].AttendanceID : 0
                                }).OrderBy(r => r.StudentCode).ToList()
                        };

                        return viewModel;
                }

                [HttpGet]
                public IActionResult DeleteAllAttendance(int sessionId)
                {
                        var attendancesToDelete = _context.Attendances
                                .Where(a => a.SessionID == sessionId)
                                .ToList();

                        if (attendancesToDelete.Any())
                        {
                                var session = _context.Sessions.FirstOrDefault(s => s.SessionID == sessionId);
                                var sessionOrder = session?.SessionOrder.ToString() ?? "N/A";

                                _context.Attendances.RemoveRange(attendancesToDelete);
                                _context.SaveChanges();

                                TempData["SuccessMessage"] = $"Đã hủy (xóa) tất cả điểm danh cho Buổi {sessionOrder} thành công!";
                        }
                        else
                        {
                                TempData["ErrorMessage"] = "Không tìm thấy bản ghi điểm danh nào để hủy.";
                        }

                        return RedirectToAction("Index");
                }
        }
}