using Library.Application.Interfaces.Repositories;
using Library.Domain.Entities;
using Library.Domain.Enums;
using Library.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Persistence.Repositories;

public class BookRepository(LibraryDbContext db) : IBookRepository
{
    public Task<Book?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Books.FirstOrDefaultAsync(b => b.Id == id, ct);

    public Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default) =>
        db.Books.FirstOrDefaultAsync(b => b.Isbn == isbn, ct);

    public async Task<IReadOnlyList<Book>> SearchAsync(string? text, string? category, CancellationToken ct = default)
    {
        var query = db.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(b => b.Category == category);

        if (!string.IsNullOrWhiteSpace(text))
        {
            var term = text.Trim();
            query = query.Where(b =>
                b.Title.Contains(term) ||
                b.Author.Contains(term) ||
                b.Isbn.Contains(term));
        }

        return await query.OrderBy(b => b.Title).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default) =>
        await db.Books.AsNoTracking()
            .Select(b => b.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(ct);

    public Task<int> CountAsync(CancellationToken ct = default) => db.Books.CountAsync(ct);

    public async Task AddAsync(Book book, CancellationToken ct = default) => await db.Books.AddAsync(book, ct);
    public void Update(Book book) => db.Books.Update(book);
    public void Remove(Book book) => db.Books.Remove(book);
}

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

public class ReservationRepository(LibraryDbContext db) : IReservationRepository
{
    public Task<Reservation?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Reservations.Include(r => r.Book).Include(r => r.Member).FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<Reservation>> GetAllWithDetailsAsync(CancellationToken ct = default) =>
        await db.Reservations.AsNoTracking()
            .Include(r => r.Book)
            .Include(r => r.Member)
            .OrderByDescending(r => r.ReservedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Reservation>> GetByMemberIdAsync(int memberId, CancellationToken ct = default) =>
        await db.Reservations.AsNoTracking()
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.MemberId == memberId)
            .OrderByDescending(r => r.ReservedAt)
            .ToListAsync(ct);

    public Task<Reservation?> GetNextPendingForBookAsync(int bookId, CancellationToken ct = default) =>
        db.Reservations.Include(r => r.Member)
            .Where(r => r.BookId == bookId && r.Status == ReservationStatus.Pending)
            .OrderBy(r => r.ReservedAt)
            .FirstOrDefaultAsync(ct);

    public Task<bool> ExistsPendingAsync(int memberId, int bookId, CancellationToken ct = default) =>
        db.Reservations.AnyAsync(r => r.MemberId == memberId && r.BookId == bookId && r.Status == ReservationStatus.Pending, ct);

    public async Task AddAsync(Reservation reservation, CancellationToken ct = default) => await db.Reservations.AddAsync(reservation, ct);
    public void Update(Reservation reservation) => db.Reservations.Update(reservation);
}

public class UserRepository(LibraryDbContext db) : IUserRepository
{
    public Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<AppUser?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);

    public async Task<IReadOnlyList<AppUser>> GetAllAsync(CancellationToken ct = default) =>
        await db.Users.AsNoTracking().OrderBy(u => u.Username).ToListAsync(ct);

    public async Task AddAsync(AppUser user, CancellationToken ct = default) => await db.Users.AddAsync(user, ct);
    public void Update(AppUser user) => db.Users.Update(user);
}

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

public class UnitOfWork(LibraryDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
