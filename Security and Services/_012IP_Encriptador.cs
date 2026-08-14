using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Security_and_Services
{
    public class _012IP_Encriptador
    {
        public static string _012IP_GetHash256(string input)
        {
            var hash256 = SHA256.Create();
            var ascci = new ASCIIEncoding();
            byte[] bytes = ascci.GetBytes(input);
            string nv = "FYGVUJKL";
            byte[] bytes2 = ascci.GetBytes(nv);

            byte[] hash = hash256.ComputeHash(bytes.Concat(bytes2).ToArray());

            var sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("x2"));
            }
            return sb.ToString();
        }
    }
}
