namespace HospitalPracticeAccounts.Domain.Dtos
{
    public record AccountDto(Guid Id,string FullName,string Document,string Email, string PhoneNumber, string Address, int Age, DateOnly BirthDate,string DocumentType);
}