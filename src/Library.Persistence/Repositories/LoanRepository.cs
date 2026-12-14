using Library.Application.Interfaces.Repositories;
using Library.Domain.Entities;
using Library.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Persistence.Repositories;

public class LoanRepository(LibraryDbContext db) : ILoanRepository
{
    public Task<Loan?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Loans.Include(l => l.Book).Include(l => l.Member).FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<IReadOnlyList<Loan>> GetAllWithDetailsAsync(CancellationToken ct = default) =>
        await db.Loans.AsNoTracking()
            .Include(l => l.Book)
            .Include(l => l.Member)
            .OrderByDescending(l => l.IssueDate)
            .ThenByDescending(l => l.Id)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Loan>> GetByMemberIdAsync(int memberId, CancellationToken ct = default) =>
        await db.Loans.AsNoTracking()
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Where(l => l.MemberId == memberId)
            .OrderByDescending(l => l.IssueDate)
            .ThenByDescending(l => l.Id)
            .ToListAsync(ct);

    public Task<int> CountActiveByMemberAsync(int memberId, CancellationToken ct = default) =>
        db.Loans.CountAsync(l => l.MemberId == memberId && l.ReturnDate == null, ct);

    public Task<bool> HasActiveLoansForBookAsync(int bookId, CancellationToken ct = default) =>
        db.Loans.AnyAsync(l => l.BookId == bookId && l.ReturnDate == null, ct);

    public Task<bool> HasActiveOrUnpaidForMemberAsync(int memberId, CancellationToken ct = default) =>
        db.Loans.AnyAsync(l => l.MemberId == memberId && (l.ReturnDate == null || (l.Fine > 0 && !l.FinePaid)), ct);

    public async Task AddAsync(Loan loan, CancellationToken ct = default) => await db.Loans.AddAsync(loan, ct);
    public void Update(Loan loan) => db.Loans.Update(loan);
}
