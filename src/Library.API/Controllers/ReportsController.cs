using Library.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator,Librarian")]
public class ReportsController(IReportService reportService) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> Summary(CancellationToken ct)
        => Ok(await reportService.GetSummaryAsync(ct));

    [HttpGet("most-borrowed")]
    public async Task<IActionResult> MostBorrowed([FromQuery] int top = 10, CancellationToken ct = default)
        => Ok(await reportService.GetMostBorrowedAsync(top, ct));

    [HttpGet("monthly-loans")]
    public async Task<IActionResult> MonthlyLoans([FromQuery] int months = 6, CancellationToken ct = default)
        => Ok(await reportService.GetMonthlyLoansAsync(months, ct));
}
