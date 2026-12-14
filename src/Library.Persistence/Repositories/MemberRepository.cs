using Library.Application.Interfaces.Repositories;
using Library.Domain.Entities;
using Library.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Persistence.Repositories;

public class MemberRepository(LibraryDbContext db) : IMemberRepository
{
    public Task<Member?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Members.FirstOrDefaultAsync(m => m.Id == id, ct);

    public Task<Member?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        db.Members.FirstOrDefaultAsync(m => m.Email == email, ct);

    public Task<Member?> GetByUserIdAsync(int appUserId, CancellationToken ct = default) =>
        db.Members.FirstOrDefaultAsync(m => m.AppUserId == appUserId, ct);

    public async Task<IReadOnlyList<Member>> SearchAsync(string? text, CancellationToken ct = default)
    {
        var list = await db.Members.AsNoTracking().OrderBy(m => m.Name).ToListAsync(ct);
        if (string.IsNullOrWhiteSpace(text)) return list;

        var term = text.Trim();
        return list.Where(m =>
            m.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            m.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            m.Phone.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            m.Code.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public Task<int> CountAsync(CancellationToken ct = default) => db.Members.CountAsync(ct);
    public async Task AddAsync(Member member, CancellationToken ct = default) => await db.Members.AddAsync(member, ct);
    public void Update(Member member) => db.Members.Update(member);
    public void Remove(Member member) => db.Members.Remove(member);
}
