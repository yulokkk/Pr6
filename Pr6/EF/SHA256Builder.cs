using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Pr6.EF
{
    internal class SHA256Builder
    {
        public static string ConvertToHash(string text)
        {
            SHA256 sHA256 = SHA256.Create();
            byte[] bytes = Encoding.ASCII.GetBytes(text);
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
                sb.Append(b.ToString("X2"));
            return sb.ToString();
        }
    }
}
