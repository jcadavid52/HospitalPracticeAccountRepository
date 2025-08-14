using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace HospitalPracticeAccounts.Domain.ValueObjects.Account
{
    public sealed class Password
    {
        public string Value { get;}

        public Password(string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(Password)}' es requerida");

            if (value.Length > (int)AccountPropertiesConfig.PasswordMaxLength || value.Length < (int)AccountPropertiesConfig.PasswordMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(Password)}' debe tener entre {(int)AccountPropertiesConfig.PasswordMinLength} y {(int)AccountPropertiesConfig.PasswordMaxLength} caracteres");

            if (!IsValidPassword(value))
                throw new RegularExpressionsException("contraseña inválida");

            Value = value;
        }

        private static bool IsValidPassword(string password) => Regex.IsMatch(password, AccountRegularExpressions.Password);

        public override bool Equals(object obj) => obj is Password other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}
