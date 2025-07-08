using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class NoAuthenticateException : Exception
    {
        [ExcludeFromCodeCoverage]
        public NoAuthenticateException()
        {
        }

        public NoAuthenticateException(string msg) : base(msg)
        {
        }

        [ExcludeFromCodeCoverage]
        public NoAuthenticateException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}