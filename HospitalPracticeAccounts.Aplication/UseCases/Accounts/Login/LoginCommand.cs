using MediatR;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.Login
{
    public record LoginCommand(string User,string Password):IRequest<LoginResponse>;
}
