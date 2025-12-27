using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.Models
{
    [Table("tblAccount")]
    public class tblAccount
    {
        [Key]
        public int AccountID { get; set; }
        public string? AccountName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public bool? IsActive { get; set; }
        public string? Role { get; set; }
        public string? LinkedCode { get; set; }
    }
}