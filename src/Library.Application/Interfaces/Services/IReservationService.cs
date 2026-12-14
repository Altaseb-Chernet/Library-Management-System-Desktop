using Library.Application.Common;
using Library.Application.DTOs;

namespace Library.Application.Interfaces.Services;

public interface IReservationService
{
    Task<IReadOnlyList<ReservationDto>> GetReservationsAsync(int? memberId = null, CancellationToken ct = default);
    Task<Result<ReservationDto>> CreateAsync(int memberId, int bookId, CancellationToken ct = default);
    Task<Result> CancelAsync(int reservationId, int? requestingMemberId, bool isStaff, CancellationToken ct = default);
}
