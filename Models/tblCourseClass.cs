using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblCourseClass")]
    public class tblCourseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CourseClassID { get; set; }
        public string? CourseClassCode { get; set; }
        public int CourseID { get; set; }
        [ForeignKey("CourseID")]
        public virtual tblCourse? Course { get; set; }
        public int LecturerID { get; set; }
        [ForeignKey("LecturerID")]
        public virtual tblLecturer? Lecturer { get; set; }
        public int Semester { get; set; }
        public int TotalSessions { get; set; }
        public string? AcademicYear { get; set; }
        public string? Room { get; set; }
        public string? Schedule { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal RegularWeight { get; set; }
        public decimal MidtermWeight { get; set; }
        public decimal ProgressWeight { get; set; }
        public decimal FinalWeight { get; set; }
    }
}