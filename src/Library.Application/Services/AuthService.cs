using Library.Application.Common;
using Library.Application.DTOs;
using Library.Application.Interfaces.Infrastructure;
using Library.Application.Interfaces.Repositories;
using Library.Application.Interfaces.Services;
using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Services;

public class AuthService(
    IUserRepository users,
    IMemberRepository members,
    IPasswordHasher hasher,
    IJwtTokenService jwt,
    IUnitOfWork uow) : IAuthService
{
    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var username = request.Username.Trim();
        var user = await users.GetByUsernameAsync(username, ct);
        if (user is null || !user.IsActive || !hasher.Verify(request.Password, user.PasswordHash))
            return new Result<AuthResponse>(false, "Wrong username or password.");

        var member = await members.GetByUserIdAsync(user.Id, ct);
        var token = jwt.GenerateToken(user, member?.Id);
        return new Result<AuthResponse>(
            true,
            $"Welcome, {user.FullName}.",
            new AuthResponse(token, user.Username, user.FullName, user.Role.ToString(), member?.Id));
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(request.Password))
            return new Result<AuthResponse>(false, "Username and password are required.");

        if (await users.GetByUsernameAsync(username, ct) is not null)
            return new Result<AuthResponse>(false, "Username is already taken.");

        if (await members.GetByEmailAsync(email, ct) is not null)
            return new Result<AuthResponse>(false, "A member with this email already exists.");

        var user = new AppUser
        {
            Username = username,
            PasswordHash = hasher.Hash(request.Password),
            FullName = request.FullName.Trim(),
            Role = UserRole.Member,
            IsActive = true
        };
        await users.AddAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        var member = new Member
        {
            Name = request.FullName.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            JoinDate = DateTime.Today,
            IsActive = true,
            AppUserId = user.Id
        };
        await members.AddAsync(member, ct);
        await uow.SaveChangesAsync(ct);

        var token = jwt.GenerateToken(user, member.Id);
        return new Result<AuthResponse>(
            true,
            "Account registered successfully.",
            new AuthResponse(token, user.Username, user.FullName, user.Role.ToString(), member.Id));
    }
}
