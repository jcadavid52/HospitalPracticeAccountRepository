using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Entities;
using HospitalPracticeAccounts.Domain.Services;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Account.Command
{
    public class AccountRegisterCommandHandler : IRequestHandler<AccountRegisterCommand, AccountDto>
    {
        private readonly AccountRegisterService _accountRegisterService;
        public AccountRegisterCommandHandler(AccountRegisterService accountRegisterService)
        {
            _accountRegisterService = accountRegisterService;
        }
        public async Task<AccountDto> Handle(AccountRegisterCommand request, CancellationToken cancellationToken)
        {
            var account = new HospitalPracticeAccounts.Domain.Entities.Account()
            {
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                Age = request.Age,
                Password = request.Password,
                ConfirmPassword = request.ConfirmPassword,
            };

            var accountResult = await _accountRegisterService.ExecuteAsync(account);

            return new AccountDto(accountResult.Id,accountResult.FullName,accountResult.Email,accountResult.PhoneNumber,accountResult.Address,accountResult.Age);
        }
    }
}
