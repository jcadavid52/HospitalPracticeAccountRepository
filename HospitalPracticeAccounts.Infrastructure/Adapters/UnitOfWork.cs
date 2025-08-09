using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Ports;
using HospitalPracticeAccounts.Infrastructure.DataSource;
using Microsoft.EntityFrameworkCore;

namespace HospitalPracticeAccounts.Infrastructure.Adapters
{
    public class UnitOfWork(DataContext dataContext): IUnitOfWork
    {
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await dataContext.SaveChangesAsync(cancellationToken);

                return result;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new ConcurrencyException("La excepcion por concurrencia se disparo", ex);
            }
        }
    }
}