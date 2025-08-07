using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace Tenderr.Application.Common.Interfaces.Persistence.Design;
public interface IRepositoryBase<T>
{
    Task<T?> FindByIdAsync(Guid id, Func<IQueryable<T>, IQueryable<T>>? includes = null);

    IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, Func<IQueryable<T>, IQueryable<T>>? includes = null);

    Task<T?> FindFirstByCondition(Expression<Func<T, bool>> expression, Func<IQueryable<T>, IQueryable<T>>? includes = null);

    IQueryable<T> GetAll(Func<IQueryable<T>, IQueryable<T>>? includes = null);

    Task AddAsync(T entity);

    Task AddRangeAsync(IEnumerable<T> entities);

    void Update(T entity);

    Task<int> ExecuteUpdateAsync(Expression<Func<T, bool>> expression, Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> propertyCalls);

    void Delete(T entity);

    IQueryable<T> FromRawSql(string sql, params object?[] parameters);
}

