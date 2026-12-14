using Library.Application.Interfaces.Repositories;
using Library.Domain.Entities;
using Library.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Persistence.Repositories;

public class LibrarySettingRepository(LibraryDbContext db) : ILibrarySettingRepository
{
    public async Task<LibrarySetting> GetOrDefaultAsync(CancellationToken ct = default) =>
        await db.Settings.FirstOrDefaultAsync(ct) ?? new LibrarySetting();

    public async Task UpsertAsync(LibrarySetting setting, CancellationToken ct = default)
    {
        if (setting.Id == 0)
            await db.Settings.AddAsync(setting, ct);
        else
            db.Settings.Update(setting);
    }
}
