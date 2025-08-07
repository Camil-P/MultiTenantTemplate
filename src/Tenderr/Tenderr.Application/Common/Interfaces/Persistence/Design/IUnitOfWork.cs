namespace Tenderr.Application.Common.Interfaces.Persistence.Design;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    // IExecutionStrategy CreateExecutionStrategy(CancellationToken cancellationToken = default);
    // void TrackChanges<T>(T entry);
}
