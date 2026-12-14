using Library.Domain.Entities;

namespace Library.Application.Interfaces.Repositories;

public interface ILibrarySettingRepository
{
    Task<LibrarySetting> GetOrDefaultAsync(CancellationToken ct = default);
    Task UpsertAsync(LibrarySetting setting, CancellationToken ct = default);
}
