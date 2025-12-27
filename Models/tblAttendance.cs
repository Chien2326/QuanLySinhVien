using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblAttendance")]
    public class tblAttendance
    {
        [Key]
        public int AttendanceID { get; set; }
        public int EnrollmentID { get; set; }
        public int SessionID { get; set; }
        public string? AttendanceStatus { get; set; } // CM / M / CP / KP
        public string? Note { get; set; }
        
    }
}