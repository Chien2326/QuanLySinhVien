using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblCourseRegistration")]
    public class tblCourseRegistration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CourseRegistrationID { get; set; }
        public int StudentID { get; set; }
        [ForeignKey("StudentID")]
        public virtual tblStudent? Student { get; set; }
        public int CourseClassID { get; set; }
        [ForeignKey("CourseClassID")]
        public virtual tblCourseClass? CourseClass { get; set; }
        public bool? IsActive { get; set; }

    }
}