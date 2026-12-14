using Library.Domain.Entities;

namespace Library.Application.Interfaces.Repositories;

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
