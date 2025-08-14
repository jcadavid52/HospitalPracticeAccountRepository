using HospitalPracticeAccounts.Aplication.Services;
using HospitalPracticeAccounts.Domain.Dtos;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.Login
{
    public class LoginCommandHandler(IAccountRepository accountRepository, RefreshTokenService refreshTokenService,IJwtProvider jwtProvider, IUnitOfWork unitOfWork) : IRequestHandler<LoginCommand, LoginResponse>
    {
        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var account = await accountRepository.LoginAsync(request.User,request.Password) ?? throw new NoAuthorizeException("Clave o usuario inválido");
            var roles = accountRepository.GetRolesByUserAsync(account.Id.ToString());
            var token = jwtProvider.GenerateToken(account,roles);
            var accountDto = new AccountDto(account.Id, account.FullName.Value, account.Document.Value, account.Email.Value, account.PhoneNumber.Value, account.Address.Value, account.Age.Value, account.Birthdate.Value, account.DocumentType.Value);

            var refreshToken = await refreshTokenService.GenerateAsync(account.Id.ToString());

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return new LoginResponse(token,refreshToken,accountDto);
        }
    }
}