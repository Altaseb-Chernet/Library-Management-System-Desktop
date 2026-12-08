using Library.Application.DTOs;
using Library.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoansController(ILoanService loanService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? filter, CancellationToken ct)
    {
        if (User.IsInRole("Member"))
        {
            var memberIdClaim = User.FindFirst("memberId")?.Value;
            if (!int.TryParse(memberIdClaim, out int memberId))
                return Forbid();
            return Ok(await loanService.GetLoansAsync(filter, memberId, ct));
        }

        return Ok(await loanService.GetLoansAsync(filter, null, ct));
    }

    [HttpPost("issue")]
    [Authorize(Roles = "Administrator,Librarian")]
    public async Task<IActionResult> Issue([FromBody] IssueLoanRequest request, CancellationToken ct)
    {
        var result = await loanService.IssueAsync(request, ct);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:int}/return")]
    [Authorize(Roles = "Administrator,Librarian")]
    public async Task<IActionResult> Return(int id, CancellationToken ct)
    {
        var result = await loanService.ReturnAsync(id, ct);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:int}/renew")]
    [Authorize(Roles = "Administrator,Librarian,Member")]
    public async Task<IActionResult> Renew(int id, CancellationToken ct)
    {
        var result = await loanService.RenewAsync(id, ct);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:int}/pay-fine")]
    [Authorize(Roles = "Administrator,Librarian")]
    public async Task<IActionResult> PayFine(int id, CancellationToken ct)
    {
        var result = await loanService.PayFineAsync(id, ct);
        return result.Ok ? Ok(result) : BadRequest(result);
    }
}
