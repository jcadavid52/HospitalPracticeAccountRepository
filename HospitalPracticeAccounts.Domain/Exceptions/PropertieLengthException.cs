using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class PropertieLengthException(string message) : Exception(message)
    {
    }
}