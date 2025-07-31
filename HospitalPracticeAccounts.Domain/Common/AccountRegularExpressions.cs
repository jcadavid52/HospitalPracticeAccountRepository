namespace HospitalPracticeAccounts.Domain.Common
{
    public static class AccountRegularExpressions
    {
        public const string Password = @"^(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?])(?!.*\s).{8,}$";
        public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        public const string PhoneNumber = @"^\d{7,10}$";
        public const string Document = @"^\d{4,15}$";
    }
}