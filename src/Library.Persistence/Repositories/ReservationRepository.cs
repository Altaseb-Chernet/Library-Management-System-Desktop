using Library.Application.Interfaces.Repositories;
using Library.Domain.Entities;
using Library.Domain.Enums;
using Library.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Persistence.Repositories;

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
