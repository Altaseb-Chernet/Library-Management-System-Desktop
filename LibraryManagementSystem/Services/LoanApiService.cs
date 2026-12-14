using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public sealed class LoanApiService(LibraryApiClient api)
{
    public List<Loan> GetAll() => api.GetOrDefault<List<Loan>>("api/loans") ?? new();

    public Result Issue(int memberId, int bookId) =>
        api.Send(HttpMethod.Post, "api/loans/issue", new { memberId, bookId });

    public Result Return(int loanId) =>
        api.Send(HttpMethod.Post, $"api/loans/{loanId}/return");

    public Result Renew(int loanId) =>
        api.Send(HttpMethod.Post, $"api/loans/{loanId}/renew");

    public Result PayFine(int loanId) =>
        api.Send(HttpMethod.Post, $"api/loans/{loanId}/pay-fine");
}
