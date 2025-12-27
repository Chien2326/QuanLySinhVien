using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblClass")]
    public class tblClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClassID { get; set; }
        public string? ClassName { get; set; }
        public int FacultyID { get; set; }
        [ForeignKey("FacultyID")]
        public virtual tblFaculty? Faculty { get; set; }
        public int LecturerID { get; set; }
        [ForeignKey("LecturerID")]
        public virtual tblLecturer? Lecturer { get; set; }
        public bool? IsActive { get; set; }
        
    }
}