namespace Library.Application.DTOs;

public record ReservationDto(
    int Id,
    int BookId,
    string BookTitle,
    int MemberId,
    string MemberName,
    DateTime ReservedAt,
    DateTime? ExpiresAt,
    string Status);

public record CreateReservationRequest(int BookId, int? MemberId);
