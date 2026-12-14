using Library.Application.Interfaces.Repositories;
using Library.Persistence.Data;

namespace Library.Persistence.Repositories;

public class UnitOfWork(LibraryDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
