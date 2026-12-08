namespace Library.Application.DTOs;

public record SummaryReportDto(
    int TotalBooks,
    int TotalMembers,
    int ActiveLoans,
    int OverdueLoans,
    decimal TotalUnpaidFines,
    int PendingReservations);

public record MostBorrowedBookDto(int BookId, string Title, string Author, int BorrowCount);

public record MonthlyLoanStatDto(string Month, int LoanCount);

public record UserDto(int Id, string Username, string FullName, string Role, bool IsActive, int? MemberId);

public record CreateUserRequest(string Username, string Password, string FullName, string Role);

public record UpdateUserRoleRequest(string Role, bool IsActive);

public record LibrarySettingDto(int LoanDays, int MaxLoansPerMember, int MaxRenewals, decimal FinePerDay);
