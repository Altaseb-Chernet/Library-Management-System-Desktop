using Library.Application.DTOs;
using Library.Application.Interfaces.Repositories;
using Library.Application.Interfaces.Services;
using Library.Domain.Enums;

namespace Library.Application.Services;

public class ReportService(
    IBookRepository books,
    IMemberRepository members,
    ILoanRepository loans,
    IReservationRepository reservations,
    ILibrarySettingRepository settingsRepo) : IReportService
{
    public async Task<SummaryReportDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var settings = await settingsRepo.GetOrDefaultAsync(ct);
        var allLoans = await loans.GetAllWithDetailsAsync(ct);
        var allReservations = await reservations.GetAllWithDetailsAsync(ct);

        int active = allLoans.Count(l => l.ReturnDate is null);
        int overdue = allLoans.Count(l => l.ReturnDate is null && l.DueDate.Date < DateTime.Today);
        decimal unpaidFines = allLoans
            .Where(l => !l.FinePaid)
            .Sum(l => l.ReturnDate is not null
                ? l.Fine
                : (l.DueDate.Date < DateTime.Today ? (DateTime.Today - l.DueDate.Date).Days * settings.FinePerDay : 0m));

        int pendingRes = allReservations.Count(r => r.Status == ReservationStatus.Pending);

        return new SummaryReportDto(
            await books.CountAsync(ct),
            await members.CountAsync(ct),
            active,
            overdue,
            unpaidFines,
            pendingRes);
    }

    public async Task<IReadOnlyList<MostBorrowedBookDto>> GetMostBorrowedAsync(int top = 10, CancellationToken ct = default)
    {
        var allLoans = await loans.GetAllWithDetailsAsync(ct);
        return allLoans
            .Where(l => l.Book is not null)
            .GroupBy(l => new { l.BookId, l.Book.Title, l.Book.Author })
            .Select(g => new MostBorrowedBookDto(g.Key.BookId, g.Key.Title, g.Key.Author, g.Count()))
            .OrderByDescending(x => x.BorrowCount)
            .Take(top)
            .ToList();
    }

    public async Task<IReadOnlyList<MonthlyLoanStatDto>> GetMonthlyLoansAsync(int months = 6, CancellationToken ct = default)
    {
        var allLoans = await loans.GetAllWithDetailsAsync(ct);
        var start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(months - 1));

        var grouped = allLoans
            .Where(l => l.IssueDate >= start)
            .GroupBy(l => new { l.IssueDate.Year, l.IssueDate.Month })
            .ToDictionary(g => (g.Key.Year, g.Key.Month), g => g.Count());

        var result = new List<MonthlyLoanStatDto>(months);
        for (int i = 0; i < months; i++)
        {
            var dt = start.AddMonths(i);
            grouped.TryGetValue((dt.Year, dt.Month), out int count);
            result.Add(new MonthlyLoanStatDto(dt.ToString("MMM yyyy"), count));
        }
        return result;
    }
}
