using HospitalPracticeAccounts.Domain.Entities;

namespace HospitalPracticeAccounts.Domain.Ports
{
    public interface IAccountRepository
    {
        Task<Account> LoginAsync(string username,string password);
        Task<Account> AddAsync(Account account);
    }
}
