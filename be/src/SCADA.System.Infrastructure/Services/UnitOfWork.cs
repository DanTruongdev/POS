using SCADA.System.Domain.Interfaces;
using SCADA.System.Infrastructure.Persistence;

namespace SCADA.System.Infrastructure.Services;

public class UnitOfWork : IUnitOfWork
{
    private readonly SCADAContext _context;

    public UnitOfWork(SCADAContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
