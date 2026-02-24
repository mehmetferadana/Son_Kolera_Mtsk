using System;
using System.Text;

namespace Kolera_Mtsk.DAL
{
    internal static class KullaniciAuth
    {
        internal static string EncodeBase64(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            byte[] bytes = Encoding.UTF8.GetBytes(text);
            return Convert.ToBase64String(bytes);
        }
    }
}
