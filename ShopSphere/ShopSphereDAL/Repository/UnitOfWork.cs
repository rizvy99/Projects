using ShopSphereDAL.Data;

namespace ShopSphereDAL.Repository;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);

        await ExecuteInTransactionAsync(
            async token =>
            {
                await operation(token);
                return true;
            },
            cancellationToken);
    }

    public async Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);

        var executionStrategy = _context.Database.CreateExecutionStrategy();
        var attempt = 0;

        return await executionStrategy.ExecuteAsync(
            _context,
            async (context, _, token) =>
            {
                if (attempt > 0)
                {
                    context.ChangeTracker.Clear();
                }

                attempt++;
                await using var transaction = await context.Database.BeginTransactionAsync(token);
                var result = await operation(token);
                await transaction.CommitAsync(token);
                return result;
            },
            verifySucceeded: null,
            cancellationToken);
    }
}
