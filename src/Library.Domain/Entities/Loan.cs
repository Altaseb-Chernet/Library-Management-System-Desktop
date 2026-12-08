using Library.Domain.Common;

namespace Library.Domain.Entities;

public class Loan : BaseEntity
{
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public DateTime IssueDate { get; set; } = DateTime.Today;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int Renewals { get; set; }
    public decimal Fine { get; set; }
    public bool FinePaid { get; set; }
}
