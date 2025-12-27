
namespace QuanLySinhVien.ViewModels
{
    public class AttendanceViewModel
    {
        public int SessionID { get; set; }
        public string CourseClassName { get; set; }
        public int SessionOrder { get; set; }
        public DateTime? SessionDate { get; set; }
        public DateTime? StartDate { get; set; }
        public List<AttendanceRecord> Records { get; set; } = new List<AttendanceRecord>();
    }

    public class AttendanceRecord
    {
        public int EnrollmentID { get; set; } 
        public int TotalSessions { get; set; }
        public int StudentID { get; set; } 
        public string StudentCode { get; set; }
        public string FullName { get; set; }
        public string Status { get; set; }
        public int AttendanceID { get; set; } 
         public string Note { get; set; }
    }
}