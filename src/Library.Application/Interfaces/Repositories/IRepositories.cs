using Library.Domain.Entities;

namespace Library.Application.Interfaces.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default);
    Task<IReadOnlyList<Book>> SearchAsync(string? text, string? category, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
    Task AddAsync(Book book, CancellationToken ct = default);
    void Update(Book book);
    void Remove(Book book);
}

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

public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Loan>> GetAllWithDetailsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Loan>> GetByMemberIdAsync(int memberId, CancellationToken ct = default);
    Task<int> CountActiveByMemberAsync(int memberId, CancellationToken ct = default);
    Task<bool> HasActiveLoansForBookAsync(int bookId, CancellationToken ct = default);
    Task<bool> HasActiveOrUnpaidForMemberAsync(int memberId, CancellationToken ct = default);
    Task AddAsync(Loan loan, CancellationToken ct = default);
    void Update(Loan loan);
}

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Reservation>> GetAllWithDetailsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Reservation>> GetByMemberIdAsync(int memberId, CancellationToken ct = default);
    Task<Reservation?> GetNextPendingForBookAsync(int bookId, CancellationToken ct = default);
    Task<bool> ExistsPendingAsync(int memberId, int bookId, CancellationToken ct = default);
    Task AddAsync(Reservation reservation, CancellationToken ct = default);
    void Update(Reservation reservation);
}

public interface IUserRepository
{
    Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<AppUser?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<IReadOnlyList<AppUser>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(AppUser user, CancellationToken ct = default);
    void Update(AppUser user);
}

public interface ILibrarySettingRepository
{
    Task<LibrarySetting> GetOrDefaultAsync(CancellationToken ct = default);
    Task UpsertAsync(LibrarySetting setting, CancellationToken ct = default);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
