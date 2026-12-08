using Library.Application.DTOs;
using Library.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await userService.GetAllAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var result = await userService.CreateAsync(request, ct);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateUserRoleRequest request, CancellationToken ct)
    {
        var result = await userService.UpdateRoleAsync(id, request, ct);
        return result.Ok ? Ok(result) : BadRequest(result);
    }

    [HttpGet("settings")]
    [Authorize(Roles = "Administrator,Librarian")]
    public async Task<IActionResult> GetSettings(CancellationToken ct)
        => Ok(await userService.GetSettingsAsync(ct));

    [HttpPut("settings")]
    public async Task<IActionResult> UpdateSettings([FromBody] LibrarySettingDto request, CancellationToken ct)
    {
        var result = await userService.UpdateSettingsAsync(request, ct);
        return result.Ok ? Ok(result) : BadRequest(result);
    }
}
