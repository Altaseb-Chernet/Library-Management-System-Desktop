using Library.Domain.Entities;

namespace Library.Application.Interfaces.Repositories;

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
