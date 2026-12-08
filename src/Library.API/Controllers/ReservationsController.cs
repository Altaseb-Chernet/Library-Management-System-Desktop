using Library.Application.DTOs;
using Library.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservationsController(IReservationService reservationService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        if (User.IsInRole("Member"))
        {
            var memberIdClaim = User.FindFirst("memberId")?.Value;
            if (!int.TryParse(memberIdClaim, out int memberId))
                return Forbid();
            return Ok(await reservationService.GetReservationsAsync(memberId, ct));
        }
        return Ok(await reservationService.GetReservationsAsync(null, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReservationRequest request, CancellationToken ct)
    {
        int memberId;
        if (User.IsInRole("Member"))
        {
            var memberIdClaim = User.FindFirst("memberId")?.Value;
            if (!int.TryParse(memberIdClaim, out memberId))
                return Forbid();
        }
        else if (request.MemberId.HasValue)
        {
            memberId = request.MemberId.Value;
        }
        else
        {
            return BadRequest(new { ok = false, message = "MemberId is required." });
        }

        var result = await reservationService.CreateAsync(memberId, request.BookId, ct);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        bool isStaff = User.IsInRole("Administrator") || User.IsInRole("Librarian");
        int? memberId = int.TryParse(User.FindFirst("memberId")?.Value, out int mId) ? mId : null;
        var result = await reservationService.CancelAsync(id, memberId, isStaff, ct);
        return result.Ok ? Ok(result) : BadRequest(result);
    }
}
