namespace HospitalPracticeAccounts.Domain.Exceptions
{
    public sealed class NoAuthorizeException(string message) : Exception(message)
    {
    }
}