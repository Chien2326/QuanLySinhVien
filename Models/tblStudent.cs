using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.VisualBasic;

namespace QuanLySinhVien.Models
{
    [Table("tblStudent")]
    public class tblStudent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StudentID { get; set; }
        public string? StudentCode { get; set; }
        public string? FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool? Gender { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? CitizenID { get; set; }
        public int MajorID { get; set; }
        [ForeignKey("MajorID")]
        public tblMajor? Major { get; set; }
        public int ClassID { get; set; }
        [ForeignKey("ClassID")]
        public tblClass? Class { get; set; }

    }
}