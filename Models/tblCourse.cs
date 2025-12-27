using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblCourse")]
    public class tblCourse
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CourseID { get; set; }
        public string? CourseCode { get; set; }
        public string? CourseName { get; set; }
        public int Credit { get; set; }
        public int FacultyID { get; set; }
        [ForeignKey("FacultyID")]
        public virtual tblFaculty? Faculty { get; set; }
        public int DepartmentID { get; set; }
        [ForeignKey("DepartmentID")]
        public virtual tblDepartment? Department { get; set; }
        public bool? IsActive { get; set; }
    }
}