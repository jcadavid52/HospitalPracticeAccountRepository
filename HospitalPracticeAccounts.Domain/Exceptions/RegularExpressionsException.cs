using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class RegularExpressionsException:Exception
    {
        [ExcludeFromCodeCoverage]
        public RegularExpressionsException()
        {

        }
        public RegularExpressionsException(string message) : base(message)
        {
        }
        [ExcludeFromCodeCoverage]
        public RegularExpressionsException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}