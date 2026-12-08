using Library.Application.Common;
using Library.Application.DTOs;
using Library.Application.Interfaces.Repositories;
using Library.Application.Interfaces.Services;
using Library.Domain.Entities;

namespace Library.Application.Services;

public class MemberService(
    IMemberRepository members,
    ILoanRepository loans,
    IUnitOfWork uow) : IMemberService
{
    public async Task<IReadOnlyList<MemberDto>> SearchAsync(string? text, CancellationToken ct = default)
    {
        var list = await members.SearchAsync(text, ct);
        var result = new List<MemberDto>(list.Count);
        foreach (var m in list)
        {
            int activeLoans = await loans.CountActiveByMemberAsync(m.Id, ct);
            result.Add(ToDto(m, activeLoans));
        }
        return result;
    }

    public async Task<MemberDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var m = await members.GetByIdAsync(id, ct);
        if (m is null) return null;
        int activeLoans = await loans.CountActiveByMemberAsync(m.Id, ct);
        return ToDto(m, activeLoans);
    }

    public async Task<Result<MemberDto>> CreateAsync(CreateMemberRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim();
        if (await members.GetByEmailAsync(email, ct) is not null)
            return new Result<MemberDto>(false, "A member with this email already exists.");

        var member = new Member
        {
            Name = request.Name.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            JoinDate = DateTime.Today,
            IsActive = true
        };

        await members.AddAsync(member, ct);
        await uow.SaveChangesAsync(ct);
        return new Result<MemberDto>(true, "Member registered successfully.", ToDto(member, 0));
    }

    public async Task<Result<MemberDto>> UpdateAsync(int id, UpdateMemberRequest request, CancellationToken ct = default)
    {
        var member = await members.GetByIdAsync(id, ct);
        if (member is null) return new Result<MemberDto>(false, "Member not found.");

        var email = request.Email.Trim();
        var existing = await members.GetByEmailAsync(email, ct);
        if (existing is not null && existing.Id != id)
            return new Result<MemberDto>(false, "Another member already uses this email.");

        member.Name = request.Name.Trim();
        member.Email = email;
        member.Phone = request.Phone.Trim();
        member.IsActive = request.IsActive;

        members.Update(member);
        await uow.SaveChangesAsync(ct);
        int activeLoans = await loans.CountActiveByMemberAsync(member.Id, ct);
        return new Result<MemberDto>(true, "Member updated successfully.", ToDto(member, activeLoans));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var member = await members.GetByIdAsync(id, ct);
        if (member is null) return new Result(false, "Member not found.");

        if (await loans.HasActiveOrUnpaidForMemberAsync(id, ct))
            return new Result(false, "This member has active loans or unpaid fines and cannot be deleted.");

        members.Remove(member);
        await uow.SaveChangesAsync(ct);
        return new Result(true, "Member deleted.");
    }

    private static MemberDto ToDto(Member m, int activeLoans) =>
        new(m.Id, m.Code, m.Name, m.Email, m.Phone, m.JoinDate, m.IsActive, activeLoans);
}
