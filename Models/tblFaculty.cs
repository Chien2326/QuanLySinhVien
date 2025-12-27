using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblFaculty")]
    public class tblFaculty
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FacultyID { get; set; }
        public string? FacultyName { get; set; }
        public bool? IsActive { get; set; }
        public string? Link { get; set; }
        public DateTime EstYear { get; set; }
        
    }
}