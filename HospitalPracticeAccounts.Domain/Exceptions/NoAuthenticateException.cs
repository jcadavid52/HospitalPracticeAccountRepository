namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class NoAuthenticateException : Exception
    {
        public NoAuthenticateException()
        {
        }

        public NoAuthenticateException(string msg) : base(msg)
        {
        }

        public NoAuthenticateException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
