using Library.Domain.Entities;

namespace Library.Application.Interfaces.Infrastructure;

public interface IJwtTokenService
{
    string GenerateToken(AppUser user, int? memberId);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public interface IEmailNotificationService
{
    Task SendAsync(string toEmail, string subject, string body, CancellationToken ct = default);
}
