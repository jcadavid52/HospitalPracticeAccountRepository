using HospitalPracticeAccounts.Domain.Dtos;

namespace HospitalPracticeAccounts.Aplication.UseCases.Accounts.Login
{
    public sealed record LoginResponse(string Token, string RefreshToken, AccountDto Account);
}
