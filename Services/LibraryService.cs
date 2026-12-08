using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LibraryApp.Models;

namespace LibraryApp.Services;

/// <summary>
/// Phase 2: communicates with the ASP.NET Core Web API (Onion Architecture + SQL Server).
/// Keeps the same public surface so all WinForms screens work seamlessly.
/// </summary>
public static class LibraryService
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri(
            Environment.GetEnvironmentVariable("LIBRARY_API_URL")
            ?? "http://localhost:5087/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    // ---- Business rules (synced from /api/users/settings on login) --------
    public static int LoanDays { get; private set; } = 14;
    public static int MaxLoansPerMember { get; private set; } = 3;
    public static int MaxRenewals { get; private set; } = 1;
    public static decimal FinePerDay { get; private set; } = 2m;

    // ---- Local view cache populated from the REST API ---------------------
    private static List<Book> books = new();
    private static List<Member> members = new();
    private static List<Loan> loans = new();

    /// <summary>Raised after any change so open screens can refresh themselves.</summary>
    public static event Action? DataChanged;

    public static AppUser? CurrentUser { get; private set; }

    private static void Changed() => DataChanged?.Invoke();

    // ---- Authentication ---------------------------------------------------
    public static Result Login(string username, string password)
    {
        try
        {
            var resp = Http.PostAsJsonAsync("api/auth/login", new { username, password }).GetAwaiter().GetResult();
            var body = resp.Content.ReadFromJsonAsync<ApiResult<AuthPayload>>(JsonOpts).GetAwaiter().GetResult();
            if (!resp.IsSuccessStatusCode || body is null || !body.Ok || body.Data is null)
                return new Result(false, body?.Message ?? "Wrong username or password.");

            if (body.Data.Role.Equals("Member", StringComparison.OrdinalIgnoreCase))
                return new Result(false, "Members should sign in on the Web Portal.");

            Http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.Data.Token);
            CurrentUser = new AppUser
            {
                Username = body.Data.Username,
                FullName = body.Data.FullName,
                Role = body.Data.Role
            };

            SyncAll();
            return new Result(true, body.Message);
        }
        catch (Exception ex)
        {
            return new Result(false, $"Cannot reach Library API ({Http.BaseAddress}): {ex.Message}");
        }
    }

    public static void Logout()
    {
        CurrentUser = null;
        Http.DefaultRequestHeaders.Authorization = null;
        books.Clear();
        members.Clear();
        loans.Clear();
    }

    public static void SyncAll()
    {
        if (CurrentUser is null) return;

        books = GetOrDefault<List<Book>>("api/books") ?? new();
        members = GetOrDefault<List<Member>>("api/members") ?? new();
        loans = GetOrDefault<List<Loan>>("api/loans") ?? new();

        var settings = GetOrDefault<SettingsPayload>("api/users/settings");
        if (settings is not null)
        {
            LoanDays = settings.LoanDays;
            MaxLoansPerMember = settings.MaxLoansPerMember;
            MaxRenewals = settings.MaxRenewals;
            FinePerDay = settings.FinePerDay;
        }
    }

    // ---- Books ------------------------------------------------------------
    public static Book? GetBook(int id) => books.FirstOrDefault(b => b.Id == id);

    public static List<string> Categories() =>
        books.Select(b => b.Category).Distinct().OrderBy(c => c).ToList();

    public static List<Book> SearchBooks(string text, string? category)
    {
        text = (text ?? "").Trim();
        return books.Where(b =>
                (string.IsNullOrEmpty(category) || b.Category == category) &&
                (text.Length == 0 ||
                 b.Title.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                 b.Author.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                 b.Isbn.Contains(text, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(b => b.Title).ToList();
    }

    public static List<Book> AvailableBooks() =>
        books.Where(b => b.AvailableCopies > 0).OrderBy(b => b.Title).ToList();

    public static int BookCount => books.Count;

    public static Result AddBook(string title, string author, string isbn, string category, int copies)
    {
        var r = Send<Book>(HttpMethod.Post, "api/books", new { title, author, isbn, category, totalCopies = copies });
        if (r.Ok) RefreshAndNotify();
        return r;
    }

    public static Result UpdateBook(int id, string title, string author, string isbn, string category, int copies)
    {
        var r = Send<Book>(HttpMethod.Put, $"api/books/{id}", new { title, author, isbn, category, totalCopies = copies });
        if (r.Ok) RefreshAndNotify();
        return r;
    }

    public static Result DeleteBook(int id)
    {
        var r = Send(HttpMethod.Delete, $"api/books/{id}");
        if (r.Ok) RefreshAndNotify();
        return r;
    }

    // ---- Members ----------------------------------------------------------
    public static Member? GetMember(int id) => members.FirstOrDefault(m => m.Id == id);

    public static int MemberCount => members.Count;

    public static List<Member> SearchMembers(string text)
    {
        text = (text ?? "").Trim();
        return members.Where(m => text.Length == 0 ||
                m.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                m.Email.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                m.Phone.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                m.Code.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Name).ToList();
    }

    public static List<Member> ActiveMembers() =>
        members.Where(m => m.IsActive).OrderBy(m => m.Name).ToList();

    public static Result AddMember(string name, string email, string phone)
    {
        var r = Send<Member>(HttpMethod.Post, "api/members", new { name, email, phone });
        if (r.Ok) RefreshAndNotify();
        return r;
    }

    public static Result UpdateMember(int id, string name, string email, string phone, bool active)
    {
        var r = Send<Member>(HttpMethod.Put, $"api/members/{id}", new { name, email, phone, isActive = active });
        if (r.Ok) RefreshAndNotify();
        return r;
    }

    public static Result DeleteMember(int id)
    {
        var r = Send(HttpMethod.Delete, $"api/members/{id}");
        if (r.Ok) RefreshAndNotify();
        return r;
    }

    // ---- Loans ------------------------------------------------------------
    public static bool IsOverdue(Loan l) => l.ReturnDate == null && l.DueDate.Date < DateTime.Today;

    public static string StatusOf(Loan l) =>
        l.ReturnDate != null ? "Returned" : IsOverdue(l) ? "Overdue" : "Active";

    public static decimal FineOf(Loan l)
    {
        if (l.ReturnDate != null) return l.Fine;
        return IsOverdue(l) ? (DateTime.Today - l.DueDate.Date).Days * FinePerDay : 0m;
    }

    public static int ActiveLoanCount => loans.Count(l => l.ReturnDate == null);
    public static int OverdueLoanCount => loans.Count(IsOverdue);

    public static List<Loan> GetLoans(string filter) => loans.Where(l => filter switch
        {
            "Active" => l.ReturnDate == null,
            "Overdue" => IsOverdue(l),
            "Returned" => l.ReturnDate != null,
            _ => true
        })
        .OrderByDescending(l => l.IssueDate).ThenByDescending(l => l.Id).ToList();

    public static List<Loan> UnpaidFines() =>
        loans.Where(l => !l.FinePaid && FineOf(l) > 0).OrderByDescending(l => FineOf(l)).ToList();

    public static int ActiveLoansOf(int memberId) =>
        loans.Count(l => l.MemberId == memberId && l.ReturnDate == null);

    public static List<(Book Book, int Count)> MostBorrowed(int top = 10) =>
        loans.GroupBy(l => l.BookId)
             .Select(g => (Book: GetBook(g.Key), Count: g.Count()))
             .Where(x => x.Book != null)
             .Select(x => (x.Book!, x.Count))
             .OrderByDescending(x => x.Item2).Take(top).ToList();

    public static Result Issue(int memberId, int bookId)
    {
        var r = Send<Loan>(HttpMethod.Post, "api/loans/issue", new { memberId, bookId });
        if (r.Ok) RefreshAndNotify();
        return r;
    }

    public static (Result Result, Loan? Loan) Return(int loanId)
    {
        var (res, loan) = SendWithData<Loan>(HttpMethod.Post, $"api/loans/{loanId}/return", null);
        if (res.Ok) RefreshAndNotify();
        return (res, loan);
    }

    public static Result Renew(int loanId)
    {
        var r = Send<Loan>(HttpMethod.Post, $"api/loans/{loanId}/renew", null);
        if (r.Ok) RefreshAndNotify();
        return r;
    }

    public static Result PayFine(int loanId)
    {
        var r = Send(HttpMethod.Post, $"api/loans/{loanId}/pay-fine", null);
        if (r.Ok) RefreshAndNotify();
        return r;
    }

    // ---- HTTP helpers -----------------------------------------------------
    private static void RefreshAndNotify()
    {
        SyncAll();
        Changed();
    }

    private static T? GetOrDefault<T>(string url)
    {
        try
        {
            return Http.GetFromJsonAsync<T>(url, JsonOpts).GetAwaiter().GetResult();
        }
        catch
        {
            return default;
        }
    }

    private static Result Send(HttpMethod method, string url, object? payload = null)
    {
        try
        {
            using var req = new HttpRequestMessage(method, url);
            if (payload is not null) req.Content = JsonContent.Create(payload, options: JsonOpts);
            using var resp = Http.Send(req);
            var body = resp.Content.ReadFromJsonAsync<ApiResult>(JsonOpts).GetAwaiter().GetResult();
            return new Result(body?.Ok ?? resp.IsSuccessStatusCode, body?.Message ?? resp.ReasonPhrase ?? "Request failed.");
        }
        catch (Exception ex)
        {
            return new Result(false, $"API error: {ex.Message}");
        }
    }

    private static Result Send<T>(HttpMethod method, string url, object? payload = null) =>
        SendWithData<T>(method, url, payload).Result;

    private static (Result Result, T? Data) SendWithData<T>(HttpMethod method, string url, object? payload = null)
    {
        try
        {
            using var req = new HttpRequestMessage(method, url);
            if (payload is not null) req.Content = JsonContent.Create(payload, options: JsonOpts);
            using var resp = Http.Send(req);
            var body = resp.Content.ReadFromJsonAsync<ApiResult<T>>(JsonOpts).GetAwaiter().GetResult();
            var res = new Result(body?.Ok ?? resp.IsSuccessStatusCode, body?.Message ?? resp.ReasonPhrase ?? "Request failed.");
            return (res, body is null ? default : body.Data);
        }
        catch (Exception ex)
        {
            return (new Result(false, $"API error: {ex.Message}"), default);
        }
    }

    private sealed record ApiResult(bool Ok, string Message);
    private sealed record ApiResult<T>(bool Ok, string Message, T? Data);
    private sealed record AuthPayload(string Token, string Username, string FullName, string Role, int? MemberId);
    private sealed record SettingsPayload(int LoanDays, int MaxLoansPerMember, int MaxRenewals, decimal FinePerDay);
}
