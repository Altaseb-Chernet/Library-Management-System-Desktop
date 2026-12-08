using Library.Application.Common;
using Library.Application.DTOs;

namespace Library.Application.Interfaces.Services;

public interface IAuthService
{
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
}

public interface IBookService
{
    Task<IReadOnlyList<BookDto>> SearchAsync(string? text, string? category, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default);
    Task<BookDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<BookDto>> CreateAsync(CreateBookRequest request, CancellationToken ct = default);
    Task<Result<BookDto>> UpdateAsync(int id, UpdateBookRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

public interface IMemberService
{
    Task<IReadOnlyList<MemberDto>> SearchAsync(string? text, CancellationToken ct = default);
    Task<MemberDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<MemberDto>> CreateAsync(CreateMemberRequest request, CancellationToken ct = default);
    Task<Result<MemberDto>> UpdateAsync(int id, UpdateMemberRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

public interface ILoanService
{
    Task<IReadOnlyList<LoanDto>> GetLoansAsync(string? filter, int? memberId = null, CancellationToken ct = default);
    Task<Result<LoanDto>> IssueAsync(IssueLoanRequest request, CancellationToken ct = default);
    Task<Result<LoanDto>> ReturnAsync(int loanId, CancellationToken ct = default);
    Task<Result<LoanDto>> RenewAsync(int loanId, CancellationToken ct = default);
    Task<Result> PayFineAsync(int loanId, CancellationToken ct = default);
}

public interface IReservationService
{
    Task<IReadOnlyList<ReservationDto>> GetReservationsAsync(int? memberId = null, CancellationToken ct = default);
    Task<Result<ReservationDto>> CreateAsync(int memberId, int bookId, CancellationToken ct = default);
    Task<Result> CancelAsync(int reservationId, int? requestingMemberId, bool isStaff, CancellationToken ct = default);
}

public interface IReportService
{
    Task<SummaryReportDto> GetSummaryAsync(CancellationToken ct = default);
    Task<IReadOnlyList<MostBorrowedBookDto>> GetMostBorrowedAsync(int top = 10, CancellationToken ct = default);
    Task<IReadOnlyList<MonthlyLoanStatDto>> GetMonthlyLoansAsync(int months = 6, CancellationToken ct = default);
}

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken ct = default);
    Task<Result<UserDto>> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<Result<UserDto>> UpdateRoleAsync(int id, UpdateUserRoleRequest request, CancellationToken ct = default);
    Task<LibrarySettingDto> GetSettingsAsync(CancellationToken ct = default);
    Task<Result<LibrarySettingDto>> UpdateSettingsAsync(LibrarySettingDto request, CancellationToken ct = default);
}
