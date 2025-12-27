namespace QuanLySinhVien.Areas.Student.Models
{
    public class ViewScore
    {
        public string StudentCode { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string FullName { get; set; }
        public string MajorName { get; set; }
        public int Credit { get; set; }

        public decimal? RegularScore { get; set; }
        public decimal? MidtermScore { get; set; }
        public decimal? FinalScore { get; set; }
        public decimal? ProcessScore { get; set; }
        public decimal? TotalScore { get; set; }
    }
}