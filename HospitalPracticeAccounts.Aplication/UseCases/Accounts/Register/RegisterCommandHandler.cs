using HospitalPracticeAccounts.Aplication.Services;
using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.Register
{
    public class RegisterCommandHandler(AccountService accountService, IAccountRepository accountRepository) : IRequestHandler<RegisterCommand, AccountDto>
    {
        public async Task<AccountDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            if(request.Password != request.ConfirmPassword)
                throw new ConfirmPasswordException("Las contraseñas no coinciden");

            var account = new Account()
            {
                FullName = new FullName(request.FullName),
                Email = new Email(request.Email),
                Password = new Password(request.Password)
            };

            if(request.Role == AccountRoles.Patient)
            {
                var document = new Document(request.Document);
                var documentType = DocumentType.From(request.DocumentType);

                //hacer implenetacion cuando exista el micro de pacientes
            }

            var createAccount = await accountRepository.CreateAsync(account);

            if (!createAccount.Succeeded)
                throw new AccountRegisterException("No se pudo hacer el registro", createAccount.Errors);

            await accountService.AssignRoleAsync(account.Id.ToString(), request.Role);

            return new AccountDto(account.Id, account.FullName.Value, account.Email.Value);
        }
    }
}