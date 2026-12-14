using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public sealed class ReportApiService(LibraryApiClient api)
{
    public SummaryReport GetSummary() => api.GetOrDefault<SummaryReport>("api/reports/summary") ?? new();

    public List<MostBorrowedBook> GetMostBorrowed(int top = 10) =>
        api.GetOrDefault<List<MostBorrowedBook>>($"api/reports/most-borrowed?top={top}") ?? new();

    public List<MonthlyLoanStat> GetMonthlyLoans(int months = 6) =>
        api.GetOrDefault<List<MonthlyLoanStat>>($"api/reports/monthly-loans?months={months}") ?? new();
}
