using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Infrastructure.DataSource;

namespace HospitalPracticeAccounts.Infrastructure.Adapters
{
    public class UnitOfWork(DataContext dataContext): IUnitOfWork
    {
        public async Task SaveChangesAsync()
        {
            await dataContext.SaveChangesAsync();
        }
    }
}