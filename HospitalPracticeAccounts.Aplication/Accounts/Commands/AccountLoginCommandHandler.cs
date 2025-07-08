using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Accounts.Commands
{
    public class AccountLoginCommandHandler(AccountLoginService accountLoginService, IJwtProvider jwtProvider) : IRequestHandler<AccountLoginCommand, LoginResponseDto>
    {
        public async Task<LoginResponseDto> Handle(AccountLoginCommand request, CancellationToken cancellationToken)
        {
            var account = await accountLoginService.ExecuteAsync(request.User,request.Password);
            var token = jwtProvider.GenerateToken(account);
            var accountDto = new AccountDto(account.Id, account.FullName, account.Email, account.PhoneNumber, account.Address, account.Age);

            return new LoginResponseDto(token, accountDto);
        }
    }
}