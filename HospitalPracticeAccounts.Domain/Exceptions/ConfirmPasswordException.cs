namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class ConfirmPasswordException:Exception
    {
        public ConfirmPasswordException()
        {

        }
        public ConfirmPasswordException(string message) : base(message)
        {
        }

        public ConfirmPasswordException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
