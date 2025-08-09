using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;

namespace HospitalPracticeAccounts.Domain.ValueObjects.Account
{
    public sealed class Address
    {
        public string Value { get; } = default!;

        public Address(string value)
        {
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
                throw new PropertieRequiredException($"La propiedad '{nameof(Address)}' es requerida");

            if (value.Length > (int)AccountPropertiesConfig.AddressMaxLength || value.Length < (int)AccountPropertiesConfig.AddressMinLength)
                throw new PropertieLengthException($"La propiedad '{nameof(Address)}' debe tener entre {(int)AccountPropertiesConfig.AddressMinLength} y {(int)AccountPropertiesConfig.AddressMaxLength} caracteres");

            Value = value;
        }

        public override bool Equals(object obj) => obj is Address other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value;
    }
}
