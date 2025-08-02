using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Accounts.Commands
{
    public record AccountRegisterCommand(string FullName,string Email,string PhoneNumber,string Document,string Address,int Age,string Password,string ConfirmPassword):IRequest<AccountDto>;
}
