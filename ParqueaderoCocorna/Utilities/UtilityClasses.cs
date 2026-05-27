using System;
using System.Text.RegularExpressions;

namespace ParqueaderoCocorna.Utilities
{
    // Utilidad para encriptar contraseñas
    public static class PasswordEncryptor
    {
        private const string SALT = "ParkingCocorna_2024";

        public static string Encrypt(string password)
        {
            if (string.IsNullOrEmpty(password))
                return null;

            var hash = System.Security.Cryptography.SHA256.Create();
            var hashBytes = hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password + SALT));
            return Convert.ToBase64String(hashBytes);
        }

        public static bool Verify(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            var encryptedInput = Encrypt(password);
            return encryptedInput == storedHash;
        }
    }

    // Utilidad para validaciones
    public static class Validator
    {
        public static bool ValidatePlate(string plate)
        {
            // Acepta: ABC123 (3 letras + 3 números) O ABC12A (3 letras + 2 números + 1 letra)
            if (string.IsNullOrWhiteSpace(plate))
                return false;

            plate = plate.ToUpper();

            // Patrón 1: ABC123 (3 letras + 3 números)
            if (Regex.IsMatch(plate, "^[A-Z]{3}[0-9]{3}$"))
                return true;

            // Patrón 2: ABC12A (3 letras + 2 números + 1 letra)
            if (Regex.IsMatch(plate, "^[A-Z]{3}[0-9]{2}[A-Z]$"))
                return true;

            return false;
        }

        public static bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static bool ValidatePositiveValue(decimal value)
        {
            return value > 0;
        }

        public static bool ValidateNotEmpty(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }
    }

    // Utilidad para cálculos de tiempo
    public static class TimeCalculator
    {
        public static long CalculateMinutes(DateTime entryTime, DateTime exitTime)
        {
            var difference = exitTime - entryTime;
            return (long)difference.TotalMinutes;
        }

        public static string FormatTime(long minutes)
        {
            long hours = minutes / 60;
            long mins = minutes % 60;

            if (hours == 0)
                return $"{mins} minutos";
            else if (mins == 0)
                return $"{hours} horas";
            else
                return $"{hours} horas {mins} minutos";
        }
    }
}