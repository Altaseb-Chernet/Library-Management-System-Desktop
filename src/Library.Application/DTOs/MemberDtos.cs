namespace Library.Application.DTOs;

public record MemberDto(
    int Id,
    string Code,
    string Name,
    string Email,
    string Phone,
    DateTime JoinDate,
    bool IsActive,
    int ActiveLoans);

public record CreateMemberRequest(string Name, string Email, string Phone);

public record UpdateMemberRequest(string Name, string Email, string Phone, bool IsActive);
