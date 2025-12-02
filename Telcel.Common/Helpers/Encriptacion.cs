using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Telcel.Common.Helpers
{
    public static class Encriptacion
    {
        public static string EncriptarPassword(string password)
        {
            using (SHA256 sHA256 = SHA256.Create())
            {
                byte[] bytes = sHA256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
