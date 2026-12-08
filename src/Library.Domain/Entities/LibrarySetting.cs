using Library.Domain.Common;

namespace Library.Domain.Entities;

public class LibrarySetting : BaseEntity
{
    public int LoanDays { get; set; } = 14;
    public int MaxLoansPerMember { get; set; } = 3;
    public int MaxRenewals { get; set; } = 1;
    public decimal FinePerDay { get; set; } = 2m;
}
