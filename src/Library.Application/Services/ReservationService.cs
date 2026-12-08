using Library.Application.Common;
using Library.Application.DTOs;
using Library.Application.Interfaces.Repositories;
using Library.Application.Interfaces.Services;
using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Services;

public class ReservationService(
    IReservationRepository reservations,
    IBookRepository books,
    IMemberRepository members,
    IUnitOfWork uow) : IReservationService
{
    public async Task<IReadOnlyList<ReservationDto>> GetReservationsAsync(int? memberId = null, CancellationToken ct = default)
    {
        var list = memberId.HasValue
            ? await reservations.GetByMemberIdAsync(memberId.Value, ct)
            : await reservations.GetAllWithDetailsAsync(ct);

        return list.Select(r => new ReservationDto(
            r.Id,
            r.BookId,
            r.Book?.Title ?? string.Empty,
            r.MemberId,
            r.Member?.Name ?? string.Empty,
            r.ReservedAt,
            r.ExpiresAt,
            r.Status.ToString())).ToList();
    }

    public async Task<Result<ReservationDto>> CreateAsync(int memberId, int bookId, CancellationToken ct = default)
    {
        var member = await members.GetByIdAsync(memberId, ct);
        if (member is null || !member.IsActive)
            return new Result<ReservationDto>(false, "Active member account not found.");

        var book = await books.GetByIdAsync(bookId, ct);
        if (book is null)
            return new Result<ReservationDto>(false, "Book not found.");

        if (book.AvailableCopies > 0)
            return new Result<ReservationDto>(false, "Copies are currently available; no reservation needed.");

        if (await reservations.ExistsPendingAsync(memberId, bookId, ct))
            return new Result<ReservationDto>(false, "You already have a pending reservation for this book.");

        var reservation = new Reservation
        {
            BookId = bookId,
            MemberId = memberId,
            ReservedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(3),
            Status = ReservationStatus.Pending
        };

        await reservations.AddAsync(reservation, ct);
        await uow.SaveChangesAsync(ct);

        return new Result<ReservationDto>(
            true,
            $"Reserved '{book.Title}'.",
            new ReservationDto(
                reservation.Id,
                book.Id,
                book.Title,
                member.Id,
                member.Name,
                reservation.ReservedAt,
                reservation.ExpiresAt,
                reservation.Status.ToString()));
    }

    public async Task<Result> CancelAsync(int reservationId, int? requestingMemberId, bool isStaff, CancellationToken ct = default)
    {
        var reservation = await reservations.GetByIdAsync(reservationId, ct);
        if (reservation is null) return new Result(false, "Reservation not found.");

        if (!isStaff && reservation.MemberId != requestingMemberId)
            return new Result(false, "You can only cancel your own reservations.");

        if (reservation.Status != ReservationStatus.Pending)
            return new Result(false, "Only pending reservations can be cancelled.");

        reservation.Status = ReservationStatus.Cancelled;
        reservations.Update(reservation);
        await uow.SaveChangesAsync(ct);
        return new Result(true, "Reservation cancelled.");
    }
}
