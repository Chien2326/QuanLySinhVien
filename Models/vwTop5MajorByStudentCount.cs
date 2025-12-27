using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("vwTop5MajorByStudentCount")]
    public class vwTop5MajorByStudentCount
    {
        [Key]
        public int MajorID { get; set; }
        public string? MajorName { get; set; }
        public int StudentCount { get; set; }
    }
}