using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblEnrollment")]
    public class tblEnrollment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EnrollmentID { get; set; }
        public int StudentID { get; set; }
        [ForeignKey("StudentID")]
        public virtual tblStudent? Student { get; set; }
        public int CourseClassID { get; set; }
        [ForeignKey("CourseClassID")]
        public virtual tblCourseClass? CourseClass { get; set; }
        public DateTime? EnrollmentDate { get; set; }
        public virtual tblScore? Score { get; set; } // Dùng Score (số ít)
    }
}