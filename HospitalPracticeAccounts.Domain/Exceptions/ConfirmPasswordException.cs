namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public sealed class ConfirmPasswordException:Exception
    {
        public ConfirmPasswordException(string message) : base(message)
        {
        }
    }
}