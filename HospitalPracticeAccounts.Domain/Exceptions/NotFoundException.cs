using System.Diagnostics.CodeAnalysis;

namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public class NotFoundException(string message) : Exception(message)
    {
    }
}
