namespace QuanLySinhVien.Areas.Lecturer.Models
{
    public class ScoreInput
    {
        public int EnrollmentID { get; set; }

        public decimal RegularScore { get; set; }   // TX
        public decimal MidtermScore { get; set; }   // GK
        public decimal FinalScore { get; set; }     // CK
        public decimal ProcessScore { get; set; }   // QT
        public decimal TotalScore { get; set; }     // Tổng
    }
}
