using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Areas.Admin.Models
{
    [Table("viewAttendanceDetail")]
    public class viewAttendanceDetail
    {
        [Key]
        public int AttendanceID { get; set; }
        public int EnrollmentID { get; set; }
        public int StudentID { get; set; }
        public string? StudentCode { get; set; }
        public string? FullName { get; set; }
        public int CourseClassID { get; set; }
        public string? CourseClassCode { get; set; }
        public int Semester { get; set; }
        public string? AcademicYear { get; set; }
        public DateTime? AttendanceDate { get; set; }
        public string? AttendanceStatus { get; set; } // CM / M / CP / KP
        public string? Note { get; set; }
    }
}