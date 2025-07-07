using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Account.Command
{
    public class AccountLoginCommandHandler : IRequestHandler<AccountLoginCommand, LoginResponseDto>
    {
        private readonly AccountLoginService _accountLoginService;
        private readonly IJwtProvider _jwtProvider;
        public AccountLoginCommandHandler(AccountLoginService accountLoginService, IJwtProvider jwtProvider)
        {
            _accountLoginService = accountLoginService;
            _jwtProvider = jwtProvider;
        }
        public async Task<LoginResponseDto> Handle(AccountLoginCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountLoginService.ExecuteAsync(request.User,request.Password);
            var token = _jwtProvider.GenerateToken(account);
            var accountDto = new AccountDto(account.Id, account.FullName, account.Email, account.PhoneNumber, account.Address, account.Age);

            return new LoginResponseDto(token, accountDto);
        }
    }
}
