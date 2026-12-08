namespace Library.Application.DTOs;

public record LoanDto(
    int Id,
    int BookId,
    string BookTitle,
    int MemberId,
    string MemberName,
    DateTime IssueDate,
    DateTime DueDate,
    DateTime? ReturnDate,
    int Renewals,
    decimal Fine,
    bool FinePaid,
    string Status);

public record IssueLoanRequest(int MemberId, int BookId);
