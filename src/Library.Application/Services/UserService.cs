using Library.Application.Common;
using Library.Application.DTOs;
using Library.Application.Interfaces.Infrastructure;
using Library.Application.Interfaces.Repositories;
using Library.Application.Interfaces.Services;
using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Services;

public class UserService(
    IUserRepository users,
    IMemberRepository members,
    ILibrarySettingRepository settingsRepo,
    IPasswordHasher hasher,
    IUnitOfWork uow) : IUserService
{
    public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken ct = default)
    {
        var all = await users.GetAllAsync(ct);
        var result = new List<UserDto>(all.Count);
        foreach (var u in all)
        {
            var member = await members.GetByUserIdAsync(u.Id, ct);
            result.Add(new UserDto(u.Id, u.Username, u.FullName, u.Role.ToString(), u.IsActive, member?.Id));
        }
        return result;
    }

    public async Task<Result<UserDto>> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var username = request.Username.Trim();
        if (await users.GetByUsernameAsync(username, ct) is not null)
            return new Result<UserDto>(false, "Username already exists.");

        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
            return new Result<UserDto>(false, "Invalid role. Use Administrator, Librarian, or Member.");

        var user = new AppUser
        {
            Username = username,
            PasswordHash = hasher.Hash(request.Password),
            FullName = request.FullName.Trim(),
            Role = role,
            IsActive = true
        };

        await users.AddAsync(user, ct);
        await uow.SaveChangesAsync(ct);
        return new Result<UserDto>(true, "User created.", new UserDto(user.Id, user.Username, user.FullName, user.Role.ToString(), user.IsActive, null));
    }

    public async Task<Result<UserDto>> UpdateRoleAsync(int id, UpdateUserRoleRequest request, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(id, ct);
        if (user is null) return new Result<UserDto>(false, "User not found.");

        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
            return new Result<UserDto>(false, "Invalid role.");

        user.Role = role;
        user.IsActive = request.IsActive;
        users.Update(user);
        await uow.SaveChangesAsync(ct);

        var member = await members.GetByUserIdAsync(user.Id, ct);
        return new Result<UserDto>(true, "User updated.", new UserDto(user.Id, user.Username, user.FullName, user.Role.ToString(), user.IsActive, member?.Id));
    }

    public async Task<LibrarySettingDto> GetSettingsAsync(CancellationToken ct = default)
    {
        var s = await settingsRepo.GetOrDefaultAsync(ct);
        return new LibrarySettingDto(s.LoanDays, s.MaxLoansPerMember, s.MaxRenewals, s.FinePerDay);
    }

    public async Task<Result<LibrarySettingDto>> UpdateSettingsAsync(LibrarySettingDto request, CancellationToken ct = default)
    {
        if (request.LoanDays <= 0 || request.MaxLoansPerMember <= 0 || request.FinePerDay < 0)
            return new Result<LibrarySettingDto>(false, "Invalid library settings values.");

        var s = await settingsRepo.GetOrDefaultAsync(ct);
        s.LoanDays = request.LoanDays;
        s.MaxLoansPerMember = request.MaxLoansPerMember;
        s.MaxRenewals = request.MaxRenewals;
        s.FinePerDay = request.FinePerDay;

        await settingsRepo.UpsertAsync(s, ct);
        await uow.SaveChangesAsync(ct);
        return new Result<LibrarySettingDto>(true, "Settings updated.", request);
    }
}
