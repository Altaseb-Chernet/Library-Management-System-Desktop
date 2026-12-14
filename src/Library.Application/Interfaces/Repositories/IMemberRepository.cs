using Library.Domain.Entities;

namespace Library.Application.Interfaces.Repositories;

public interface IMemberRepository
{
    Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Member?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<Member?> GetByUserIdAsync(int appUserId, CancellationToken ct = default);
    Task<IReadOnlyList<Member>> SearchAsync(string? text, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
    Task AddAsync(Member member, CancellationToken ct = default);
    void Update(Member member);
    void Remove(Member member);
}
