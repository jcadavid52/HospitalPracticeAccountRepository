namespace HospitalPracticeAccounts.Domain.Dtos
{
    public record LoginResponseDto(string Token,string RefreshToken,AccountDto Account);
}