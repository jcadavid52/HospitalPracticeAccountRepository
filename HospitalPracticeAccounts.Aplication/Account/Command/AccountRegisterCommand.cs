using HospitalPracticeAccounts.Domain.Dtos;
using MediatR;

namespace HospitalPracticeAccounts.Aplication.Account.Command
{
    public record AccountRegisterCommand(string FullName,string Email,string PhoneNumber,string Address,int Age,string Password,string ConfirmPassword):IRequest<AccountDto>;
}
