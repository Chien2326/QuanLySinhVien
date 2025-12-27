namespace QuanLySinhVien.Areas.Admin.Models
{
    public class ScoreInput
    {
        public int EnrollmentID { get; set; }

        public decimal RegularScore { get; set; }   
        public decimal MidtermScore { get; set; }   
        public decimal FinalScore { get; set; }     
        public decimal ProcessScore { get; set; }   
        public decimal TotalScore { get; set; }     
    }
}
