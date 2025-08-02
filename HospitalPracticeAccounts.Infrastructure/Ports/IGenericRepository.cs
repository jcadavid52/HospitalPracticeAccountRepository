using HospitalPracticeAccounts.Domain.Common;
using System.Linq.Expressions;

namespace HospitalPracticeAccounts.Infrastructure.Ports
{
    public interface IGenericRepository<T> where T : DomainEntity
    {
        Task<IEnumerable<T>> GetAllAsync(
           Expression<Func<T, bool>>? filter = null,
           Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
           string? includeProperties = null,
           int? skip = null,
           int? take = null);

        Task<T?> GetByIdAsync(Guid id, string? includeProperties = null);

        Task<T?> GetByPropertyNameAsync(string propertyName, string exactValue);

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);
    }
}
