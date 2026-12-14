using Library.Application.DTOs;

namespace Library.Application.Interfaces.Services;

public interface IReportService
{
    Task<SummaryReportDto> GetSummaryAsync(CancellationToken ct = default);
    Task<IReadOnlyList<MostBorrowedBookDto>> GetMostBorrowedAsync(int top = 10, CancellationToken ct = default);
    Task<IReadOnlyList<MonthlyLoanStatDto>> GetMonthlyLoansAsync(int months = 6, CancellationToken ct = default);
}
