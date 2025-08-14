using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Infrastructure.DataSource;

namespace HospitalPracticeAccounts.Infrastructure.Adapters
{
    public class GenericRepository<T>(DataContext context) : IGenericRepository<T> where T : DomainEntity
    {
        public IQueryable<T> Query() => context.Set<T>();

        public async Task AddAsync(T entity) => await context.Set<T>().AddAsync(entity);
    }
}
