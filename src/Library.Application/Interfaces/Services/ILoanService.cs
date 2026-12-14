using Library.Application.Common;
using Library.Application.DTOs;

namespace Library.Application.Interfaces.Services;

public interface ILoanService
{
    Task<IReadOnlyList<LoanDto>> GetLoansAsync(string? filter, int? memberId = null, CancellationToken ct = default);
    Task<Result<LoanDto>> IssueAsync(IssueLoanRequest request, CancellationToken ct = default);
    Task<Result<LoanDto>> ReturnAsync(int loanId, CancellationToken ct = default);
    Task<Result<LoanDto>> RenewAsync(int loanId, CancellationToken ct = default);
    Task<Result> PayFineAsync(int loanId, CancellationToken ct = default);
}
