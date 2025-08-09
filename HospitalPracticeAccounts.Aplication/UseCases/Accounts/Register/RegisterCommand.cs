using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.Register
{
    public record RegisterCommand(string FullName,string Email,string PhoneNumber,string Document,string DocumentType,DateOnly Birthdate, string Address,string Password,string ConfirmPassword):IRequest<AccountDto>;
}
