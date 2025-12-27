using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblSession")]
    public class tblSession
    {
        [Key]
        public int SessionID { get; set; }
        public int CourseClassID { get; set; }
        [ForeignKey("CourseClassID")]
        public virtual tblCourseClass? CourseClass { get; set; }
        public DateTime? SessionDate { get; set; }
        public int SessionOrder { get; set; } 
        public string? Topic { get; set; } 
    }
}