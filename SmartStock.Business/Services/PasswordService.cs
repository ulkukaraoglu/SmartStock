
using System;
using BCryptNet = BCrypt.Net.BCrypt;

namespace SmartStock.Business.Services
{
    public static class PasswordService
    {
        // Parolayı güvenli şekilde hash'ler
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Parola boş olamaz.");

            return BCryptNet.HashPassword(password, workFactor: 12);
        }

        // Girilen parolayı kayıtlı hash ile karşılaştırır
        public static bool VerifyPassword(
            string password,
            string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(passwordHash))
            {
                return false;
            }

            try
            {
                return BCryptNet.Verify(password, passwordHash);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
