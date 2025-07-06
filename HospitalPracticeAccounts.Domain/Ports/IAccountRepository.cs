using HospitalPracticeAccounts.Domain.Entities;

namespace HospitalPracticeAccounts.Domain.Ports
{
    public interface IAccountRepository
    {
        Task<Account> AddAsync(Account account);
    }
}
