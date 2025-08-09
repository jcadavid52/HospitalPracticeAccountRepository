using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;

namespace HospitalPracticeAccounts.Domain.ValueObjects.Account
{
    public sealed class FullName
    {
        public string Value { get; } = default!;

        public FullName(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(FullName)}' es requerida");

            if (value.Length > (int)AccountPropertiesConfig.FullNameMaxLength || value.Length < (int)AccountPropertiesConfig.FullNameMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(FullName)}' debe tener entre {(int)AccountPropertiesConfig.FullNameMinLength} y {(int)AccountPropertiesConfig.FullNameMaxLength} caracteres");

            Value = value;
        }

        public override bool Equals(object obj) => obj is FullName other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}
