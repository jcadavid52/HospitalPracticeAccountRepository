using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Services;
using HospitalPracticeAccounts.Domain.ValueObjects;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Accounts.Commands
{
    public class AccountRegisterCommandHandler(AccountRegisterService accountRegisterService) : IRequestHandler<AccountRegisterCommand, AccountDto>
    {
        public async Task<AccountDto> Handle(AccountRegisterCommand request, CancellationToken cancellationToken)
        {
            if(request.Password != request.ConfirmPassword)
                throw new ConfirmPasswordException("Las contraseñas no coinciden");

            var account = new Account()
            {
                FullName = new FullName(request.FullName),
                Email = new Email(request.Email),
                PhoneNumber = new PhoneNumber(request.PhoneNumber),
                Document = new Document(request.Document),
                Address = new Address(request.Address),
                Age = new Age(request.Age),
                Password = new Password(request.Password)
            };

            var accountResult = await accountRegisterService.ExecuteAsync(account);
            return new AccountDto(accountResult.Id,accountResult.FullName.Value,accountResult.Document.Value,accountResult.Email.Value,accountResult.PhoneNumber.Value,accountResult.Address.Value,accountResult.Age.Value);
        }
    }
}