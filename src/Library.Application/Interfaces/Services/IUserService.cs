using Library.Application.Common;
using Library.Application.DTOs;

namespace Library.Application.Interfaces.Services;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken ct = default);
    Task<Result<UserDto>> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<Result<UserDto>> UpdateRoleAsync(int id, UpdateUserRoleRequest request, CancellationToken ct = default);
    Task<LibrarySettingDto> GetSettingsAsync(CancellationToken ct = default);
    Task<Result<LibrarySettingDto>> UpdateSettingsAsync(LibrarySettingDto request, CancellationToken ct = default);
}
