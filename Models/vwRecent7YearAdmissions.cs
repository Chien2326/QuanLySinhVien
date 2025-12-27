using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Models
{
    [Table("vwRecent7YearAdmissions")]
    [Keyless]
    public class vwRecent7YearAdmissions
    {
        
        public int AdmissionYear { get; set; }
        public int StudentCount { get; set; }
    }
}