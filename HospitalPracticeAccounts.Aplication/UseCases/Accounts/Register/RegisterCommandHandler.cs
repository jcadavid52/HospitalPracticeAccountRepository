using HospitalPracticeAccounts.Aplication.Services;
using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.Register
{
    public class RegisterCommandHandler(AccountService accountService, DocumentService documentTypeValidatorService, IAccountRepository accountRepository) : IRequestHandler<RegisterCommand, AccountDto>
    {
        public async Task<AccountDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            if(request.Password != request.ConfirmPassword)
                throw new ConfirmPasswordException("Las contraseñas no coinciden");

            var account = new Account()
            {
                FullName = new FullName(request.FullName),
                Email = new Email(request.Email),
                PhoneNumber = new PhoneNumber(request.PhoneNumber),
                Document = new Document(request.Document),
                DocumentType = DocumentType.From(request.DocumentType),
                Address = new Address(request.Address),
                Birthdate = new BirthDate(request.Birthdate),
                Age = new Age(new BirthDate(request.Birthdate).GetAge()),
                Password = new Password(request.Password)
            };

            documentTypeValidatorService.ValidateDocumentByTypeAndAge(account.DocumentType.Value, account.Age.Value);

            await accountService.ValidateDocumentDuplicate(account.Document.Value);

            var createResponse = await accountRepository.CreateAsync(account);

            if (!createResponse.Succeeded)
                throw new AccountRegisterException("No se pudo hacer el registro", createResponse.Errors);

            await accountService.AssignRoleAsync(account.Id.ToString(), "Usuario");

            return new AccountDto(account.Id, account.FullName.Value, account.Document.Value, account.Email.Value, account.PhoneNumber.Value, account.Address.Value, account.Age.Value,account.Birthdate.Value,account.DocumentType.Value);
        }
    }
}