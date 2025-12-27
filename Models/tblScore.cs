using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblScore")]
    public class tblScore
    {
        [Key]
        public int ScoreID { get; set; }

        [Required]
        public int EnrollmentID { get; set; }
        [ForeignKey("EnrollmentID")]

        [Range(0, 10)]
        public decimal? RegularScore { get; set; }

        [Range(0, 10)]
        public decimal? MidtermScore { get; set; }

        [Range(0, 10)]
        public decimal? FinalScore { get; set; }

        [Range(0, 10)]
        public decimal? ProcessScore { get; set; }

        [Range(0, 10)]
        public decimal? TotalScore { get; set; }

        public virtual tblEnrollment? Enrollment { get; set; }
    }
}
