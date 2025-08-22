using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.Register
{
    public record RegisterCommand(string FullName,string Email,string Document,string DocumentType,string Password,string ConfirmPassword):IRequest<AccountDto>;
}
