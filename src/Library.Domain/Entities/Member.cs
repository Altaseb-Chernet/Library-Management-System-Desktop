using Library.Domain.Common;

namespace Library.Domain.Entities;

public class Member : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime JoinDate { get; set; } = DateTime.Today;
    public bool IsActive { get; set; } = true;

    public int? AppUserId { get; set; }
    public AppUser? AppUser { get; set; }

    public string Code => $"M-{Id:000}";

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
