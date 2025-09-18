using System.Security.Cryptography;
using System.Text;

namespace EventTicketingWebApp.Helpers
{
    public static class HashHelper
    {
        public static string ComputeMD5Hash(string input)
        {
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = md5.ComputeHash(inputBytes);
            return Convert.ToHexString(hashBytes);
        }

        public static string ComputeMD5HashUpperCase(string input)
        {
            return ComputeMD5Hash(input).ToUpper();
        }
    }
}
