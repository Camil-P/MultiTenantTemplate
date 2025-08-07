using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Tenderr.Application.Common.Interfaces.Persistence.Design;
using Tenderr.Domain.Common;

namespace Tenderr.Persistence.Common;

public abstract class RepositoryBase<T>(TenderrDbContext dbContext) : IRepositoryBase<T> where T : class, IBaseEntity
{
    public async Task<T?> FindByIdAsync(Guid id, Func<IQueryable<T>, IQueryable<T>>? includes = null)
    {
        IQueryable<T> query = dbContext.Set<T>();

        if (includes != null)
        {
            query = includes(query);
        }

        // Now type-safe, no magic strings.
        return await query.FirstOrDefaultAsync(e => e.Id == id);
    }

    public IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, Func<IQueryable<T>, IQueryable<T>>? includes = null)
    {
        var query = dbContext.Set<T>().Where(expression);

        if (includes != null)
        {
            query = includes(query);
        }

        return query.AsNoTracking();
    }

    public async Task<T?> FindFirstByCondition(
        Expression<Func<T, bool>> expression,
        Func<IQueryable<T>, IQueryable<T>>? includes = null)
    {
        var query = dbContext.Set<T>().Where(expression);
        if (includes != null)
        {
            query = includes(query);
        }
        return await query.FirstOrDefaultAsync();
    }

    public IQueryable<T> GetAll(Func<IQueryable<T>, IQueryable<T>>? includes = null)
    {
        var query = dbContext.Set<T>().AsQueryable<T>();

        if (includes != null)
        {
            query = includes(query);
        }

        return query.AsNoTracking();
    }

    public async Task AddAsync(T entity) => await dbContext.Set<T>().AddAsync(entity);

    public async Task AddRangeAsync(IEnumerable<T> entities) 
        => await dbContext.Set<T>().AddRangeAsync(entities);

    public void Update(T entity) => dbContext.Set<T>().Update(entity);
    
    public async Task<int> ExecuteUpdateAsync(
        Expression<Func<T, bool>> expression,
        Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> propertyCalls) =>
        await dbContext.Set<T>()
            .Where(expression)
            .ExecuteUpdateAsync(propertyCalls);

    public void Delete(T entity) => dbContext.Set<T>().Remove(entity);

    public IQueryable<T> FromRawSql(string sql, params object?[] parameters) 
        => dbContext.Set<T>().FromSqlRaw(sql, parameters);
}
