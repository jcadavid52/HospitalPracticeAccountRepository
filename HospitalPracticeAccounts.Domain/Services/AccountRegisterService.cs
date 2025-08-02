using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;

namespace HospitalPracticeAccounts.Domain.Services
{
    [DomainService]
    public class AccountRegisterService(IAccountRepository accountRepository)
    {
        public async Task<Account> ExecuteAsync(Account account)
        {
            var documentResult = await accountRepository.GetDocumentAsync(account.Document.Value);
            Account.ValidateExistenceByDocument(documentResult);

            var createResponse = await accountRepository.CreateAsync(account);

            if (!createResponse.Succeeded)
                throw new AccountRegisterException("No se pudo hacer el registro",createResponse.Errors);
            
            return account;
        }
    }
}