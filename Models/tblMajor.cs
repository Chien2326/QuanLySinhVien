using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblMajor")]
    public class tblMajor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MajorID { get; set; }
        public string? MajorName { get; set; }
        public string? MajorImg { get; set; }
        public string? MajorDescription { get; set; }
        public int FacultyID { get; set; }
        [ForeignKey("FacultyID")]
        public virtual tblFaculty? Faculty { get; set; }
        public bool? IsActive { get; set; }
    }
}