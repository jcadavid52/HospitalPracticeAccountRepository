using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace HospitalPracticeAccounts.Domain.ValueObjects.Account
{
    public sealed class PhoneNumber
    {
        public string Value { get; } = default!;

        public PhoneNumber(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(PhoneNumber)}' es requerida");

            if (value.Length > (int)AccountPropertiesConfig.PhoneNumberMaxLength || value.Length < (int)AccountPropertiesConfig.PhoneNumberMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(PhoneNumber)}' debe tener entre {(int)AccountPropertiesConfig.PhoneNumberMinLength} y {(int)AccountPropertiesConfig.PhoneNumberMaxLength} caracteres");

            if (!IsValidPhoneNumber(value))
                throw new RegularExpressionsException("teléfono inválido");

            Value = value;
        }

        private static bool IsValidPhoneNumber(string phoneNumber) => Regex.IsMatch(phoneNumber, AccountRegularExpressions.PhoneNumber);

        public override bool Equals(object obj) => obj is PhoneNumber other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}