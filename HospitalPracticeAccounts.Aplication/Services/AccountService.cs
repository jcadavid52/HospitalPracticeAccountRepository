using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;

namespace HospitalPracticeAccounts.Aplication.Services
{
    [ApplicationService]
    public class AccountService(IAccountRepository accountRepository)
    {
        public async Task ValidateDocumentDuplicate(string document)
        {
            var documentResult = await accountRepository.GetDocumentAsync(document);

            if (documentResult != null)
                throw new ExistenceDocumentException($"el documento '{document}' ya se encuentra registrado");
        }

        public async Task AssignRoleAsync(string accountId, string roleName)
        {
            var roleExists = await accountRepository.RoleExistsAsync(roleName);
            if (!roleExists)
            {
                var createRoleResponse = await accountRepository.CreateRoleAsync(roleName);
                if (!createRoleResponse.Succeeded)
                    throw new RoleException("No se pudo crear el rol", createRoleResponse.Errors);
            }

            var assignResult = await accountRepository.AssignRoleAsync(accountId,roleName);

            if (!assignResult.Succeeded)
            {
                var error = assignResult.Errors.FirstOrDefault();

                if (error != null && error.Code == "NotFound")
                    throw new NotFoundException("No se encontró la cuenta para asignar el rol");
                else
                    throw new RoleException("No se pudo asignar el rol", assignResult.Errors);
            }
        }
    }
}
