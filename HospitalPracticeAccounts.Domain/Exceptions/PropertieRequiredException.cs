using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class PropertieRequiredException(string message) : Exception(message)
    {
    }
}