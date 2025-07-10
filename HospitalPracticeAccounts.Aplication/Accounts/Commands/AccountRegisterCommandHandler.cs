using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Services;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Accounts.Commands
{
    public class AccountRegisterCommandHandler(AccountRegisterService accountRegisterService) : IRequestHandler<AccountRegisterCommand, AccountDto>
    {
        public async Task<AccountDto> Handle(AccountRegisterCommand request, CancellationToken cancellationToken)
        {
            var account = new Account()
            {
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                Age = request.Age,
                Password = request.Password,
                ConfirmPassword = request.ConfirmPassword,
            };

            var accountResult = await accountRegisterService.ExecuteAsync(account);
            return new AccountDto(accountResult.Id,accountResult.FullName,accountResult.Email,accountResult.PhoneNumber,accountResult.Address,accountResult.Age);
        }
    }
}