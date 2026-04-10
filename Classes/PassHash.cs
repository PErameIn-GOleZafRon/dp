using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace intfc.Classes
{
    internal class PassHash
    {
        public static string FPassHash(string text, string salt)
        {
            string textWithSalt = text + salt;
            using (SHA512 sha512 = SHA512.Create())
            {
                byte[] byteArray = Encoding.UTF8.GetBytes(textWithSalt);
                byte[] hashBytes = sha512.ComputeHash(byteArray);
                StringBuilder hexString = new StringBuilder(hashBytes.Length * 2);
                foreach (byte b in hashBytes)
                {
                    hexString.AppendFormat("{0:x2}", b);
                }
                return hexString.ToString();
            }
        }
    }
}
