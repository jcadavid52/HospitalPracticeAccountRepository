using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;

namespace HospitalPracticeAccounts.Domain.Services
{
    [DomainService]
    public class AccountLoginService(IAccountRepository accountRepository)
    {
        public async Task<Account> ExecuteAsync(string username, string password)
        {
           var account = await accountRepository.LoginAsync(username, password) ?? throw new NoAuthorizeException("Clave o usuario inválido");
           return account;
        }
    }
}