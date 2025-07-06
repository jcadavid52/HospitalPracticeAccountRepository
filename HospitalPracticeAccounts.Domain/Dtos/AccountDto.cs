namespace HospitalPracticeAccounts.Domain.Dtos
{
    public record AccountDto(Guid Id,string FullName, string Email, string PhoneNumber, string Address, int Age);
}
