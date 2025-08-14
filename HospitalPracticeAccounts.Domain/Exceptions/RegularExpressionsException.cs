using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class RegularExpressionsException:Exception
    {
        public RegularExpressionsException(string message) : base(message)
        {
        }
    }
}