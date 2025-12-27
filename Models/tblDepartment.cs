using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblDepartment")]
    public class tblDepartment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public int FacultyID { get; set; }
        [ForeignKey("FacultyID")]
        public virtual tblFaculty? Faculty { get; set; }
        public int LecturerID { get; set; }
        [ForeignKey("LecturerID")]
        public virtual tblLecturer? Lecturer { get; set; }
        public bool? IsActive { get; set; }
    }
}