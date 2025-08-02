namespace HospitalPracticeAccounts.Domain.Common
{
    public enum AccountPropertiesConfig
    {
        FullNameMaxLength = 50,
        FullNameMinLength = 2,
        EmailMaxLength = 50,
        EmailMinLength = 5,
        PhoneNumberMaxLength = 10,
        PhoneNumberMinLength = 7,
        DocumentMaxLength = 15,
        DocumentMinLength = 4,
        AddressMaxLength = 80,
        AddressMinLength = 4,
        AgeMaximum = 110,
        AgeMinimum = 1,
        PasswordMinLength = 8,
        PasswordMaxLength = 150
    }
}