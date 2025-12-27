using System.Security.Cryptography;
using System.Text;
namespace QuanLySinhVien.Utilities
{
    public class Functions
    {

        public static int _UserID = 0;
        public static string _UserName = string.Empty;
        public static string _Email = string.Empty;
        public static string _Role = string.Empty;          
        public static string _LinkedCode = string.Empty;   
        public static string _Message = string.Empty;
        public static string getCurrentDate()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
        public static string MD5Hash(string text)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));
            byte[] result = md5.Hash;
            StringBuilder strBuilder = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
                strBuilder.Append(result[i].ToString("x2"));
            return strBuilder.ToString();
        }
        public static string MD5Password(string? Text)
        {
            string str = MD5Hash(Text);
            for (int i = 0; i <= 5; i++)
                str = MD5Hash(str + str);
            return str;
        }
        public static bool IsLogin()
        {
            return _UserID > 0 && !string.IsNullOrEmpty(_UserName) && !string.IsNullOrEmpty(_Role);
        }
        public static void Logout()
        {
            _UserID = 0;
            _UserName = _Email = _Role = _LinkedCode = string.Empty;
        }
    }
}