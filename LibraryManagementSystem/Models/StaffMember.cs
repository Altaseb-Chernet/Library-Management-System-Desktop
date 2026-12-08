namespace LibraryManagementSystem.Models;

public sealed class StaffMember
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class Reservation
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = "";
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public DateTime ReservedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string Status { get; set; } = "";
}

public sealed class SummaryReport
{
    public int TotalBooks { get; set; }
    public int TotalMembers { get; set; }
    public int ActiveLoans { get; set; }
    public int OverdueLoans { get; set; }
    public decimal TotalUnpaidFines { get; set; }
    public int PendingReservations { get; set; }
}

public sealed class MostBorrowedBook
{
    public int BookId { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int BorrowCount { get; set; }
}

public sealed class MonthlyLoanStat
{
    public string Month { get; set; } = "";
    public int LoanCount { get; set; }
}

public sealed class LibrarySetting
{
    public int LoanDays { get; set; } = 14;
    public int MaxLoansPerMember { get; set; } = 3;
    public int MaxRenewals { get; set; } = 1;
    public decimal FinePerDay { get; set; } = 2m;
}

public sealed record Result(bool Ok, string Message);
