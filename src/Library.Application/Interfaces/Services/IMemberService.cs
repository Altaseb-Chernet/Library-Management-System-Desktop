using Library.Application.Common;
using Library.Application.DTOs;

namespace Library.Application.Interfaces.Services;

public interface IMemberService
{
    Task<IReadOnlyList<MemberDto>> SearchAsync(string? text, CancellationToken ct = default);
    Task<MemberDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<MemberDto>> CreateAsync(CreateMemberRequest request, CancellationToken ct = default);
    Task<Result<MemberDto>> UpdateAsync(int id, UpdateMemberRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
