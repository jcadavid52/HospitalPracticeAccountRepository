using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class NoAuthorizeException : Exception
    {
        [ExcludeFromCodeCoverage]
        public NoAuthorizeException()
        {
        }

        public NoAuthorizeException(string msg) : base(msg)
        {
        }

        [ExcludeFromCodeCoverage]
        public NoAuthorizeException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}