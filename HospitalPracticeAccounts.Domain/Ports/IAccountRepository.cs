using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;

namespace HospitalPracticeAccounts.Domain.Ports
{
    public interface IAccountRepository
    {
        Task<Account> GetByIdAsync(string id);
        Task<Account> LoginAsync(string username,string password);
        Task<Account> AddAsync(Account account);
    }
}