using Library.Domain.Common;
using Library.Domain.Enums;

namespace Library.Domain.Entities;

public class Reservation : BaseEntity
{
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
}
