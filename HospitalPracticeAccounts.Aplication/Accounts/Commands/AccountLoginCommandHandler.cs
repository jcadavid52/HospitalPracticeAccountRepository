using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Domain.Services;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Accounts.Commands
{
    public class AccountLoginCommandHandler(AccountLoginService accountLoginService,RefreshTokenGenerateService refreshTokenGenerateService,IJwtProvider jwtProvider, IUnitOfWork unitOfWork) : IRequestHandler<AccountLoginCommand, LoginResponseDto>
    {
        public async Task<LoginResponseDto> Handle(AccountLoginCommand request, CancellationToken cancellationToken)
        {
            var account = await accountLoginService.ExecuteAsync(request.User,request.Password);
            var token = jwtProvider.GenerateToken(account);
            var accountDto = new AccountDto(account.Id, account.FullName.Value,account.Document.Value, account.Email.Value, account.PhoneNumber.Value, account.Address.Value, account.Age.Value);

            var refreshToken = await refreshTokenGenerateService.ExecuteAsync(account.Id.ToString());

            await unitOfWork.SaveChangesAsync();

            return new LoginResponseDto(token,refreshToken,accountDto);
        }
    }
}