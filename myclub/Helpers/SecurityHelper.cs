using System.Security.Cryptography;
using System.Text;
using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Dto.Response.Payment;

namespace myclub.Helpers
{
    public static class SecurityHelper
    {
        public static string EncodePasswordMd5(string pass)
        {
            Byte[] originalBytes;
            Byte[] encodedBytes;
            MD5 md5;
            md5 = new MD5CryptoServiceProvider();
            originalBytes = ASCIIEncoding.Default.GetBytes(pass);
            encodedBytes = md5.ComputeHash(originalBytes);
            string password = BitConverter.ToString(encodedBytes);
            char[] charArray = password.Replace("-", "").ToCharArray();
            Array.Reverse(charArray);
            password = new string(charArray);
            return password;
        }
        public static string GenCookie(HttpContext context)
        {
            var headers = context.Request.Headers;

            var userAgent = headers["User-Agent"].ToString();
            var acceptLanguage = headers["Accept-Language"].ToString();
            var acceptEncoding = headers["Accept-Encoding"].ToString();
            var connection = headers["Connection"].ToString();
            var secChUa = headers["Sec-CH-UA"].ToString();
            var upgradeInsecureRequests = headers["Upgrade-Insecure-Requests"].ToString();
            var rawFingerprint = $"{userAgent}|{acceptLanguage}|{acceptEncoding}|{connection}|{secChUa}|{upgradeInsecureRequests}";
            var hashedFingerprint = GenerateSha256Hash(rawFingerprint);
            return hashedFingerprint;
        }
        public static string GenerateSha256Hash(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
