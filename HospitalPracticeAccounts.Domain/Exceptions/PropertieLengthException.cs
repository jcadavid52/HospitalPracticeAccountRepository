using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class PropertieLengthException:Exception
    {
        [ExcludeFromCodeCoverage]
        public PropertieLengthException()
        {

        }
        public PropertieLengthException(string message) : base(message)
        {
        }

        [ExcludeFromCodeCoverage]
        public PropertieLengthException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}