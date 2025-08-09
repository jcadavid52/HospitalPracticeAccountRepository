using HospitalPracticeAccounts.Domain.Entities;

namespace HospitalPracticeAccounts.Domain.Ports
{
    public interface IJwtProvider
    {
        string GenerateToken(Account account, IEnumerable<string> roles);
    }
}