using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;

namespace HospitalPracticeAccounts.Domain.ValueObjects.Account
{
    public sealed class Age
    {
        public int Value { get; }

        public Age(int value)
        {
            if (value > (int)AccountPropertiesConfig.AgeMaximum || value < (int)AccountPropertiesConfig.AgeMinimum)
                throw new PropertieLengthException($"La propiedad '{nameof(Age)}' debe tener entre {(int)AccountPropertiesConfig.AgeMinimum} y {(int)AccountPropertiesConfig.AgeMaximum}");

            Value = value;
        }

        public override bool Equals(object obj) => obj is Age other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value.ToString();
    }
}
