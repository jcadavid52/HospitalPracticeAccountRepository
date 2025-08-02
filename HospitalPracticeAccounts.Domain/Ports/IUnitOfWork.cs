namespace HospitalPracticeAccounts.Domain.Ports
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync();
    }
}
