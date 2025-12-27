using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblLecturer")]
    public class tblLecturer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LecturerID { get; set; }
        public string? LecturerCode { get; set; }
        public string? FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? CitizenID { get; set; }
        public int FacultyID { get; set; }
        [ForeignKey("FacultyID")]
        public virtual tblFaculty? Faculty  { get; set; }
        public string? Degree { get; set; }
        public string? LecturerImg { get; set; }
        public string? Position { get; set; }
        public bool? Gender { get; set; }
        public bool? IsActive { get; set; }
    }
}