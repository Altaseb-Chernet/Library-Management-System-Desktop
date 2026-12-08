using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public sealed class LibraryService
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly HttpClient http = new()
    {
        BaseAddress = new Uri(
            Environment.GetEnvironmentVariable("LIBRARY_API_URL")
            ?? "http://localhost:5087/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public event Action? DataChanged;
    public event Action<string>? StatusMessage;

    public StaffMember? CurrentUser { get; private set; }
    public string ApiBaseUrl => http.BaseAddress?.ToString() ?? "";

    public List<Book> Books { get; private set; } = new();
    public List<Member> Members { get; private set; } = new();
    public List<Loan> Loans { get; private set; } = new();
    public List<Reservation> Reservations { get; private set; } = new();
    public List<StaffMember> Staff { get; private set; } = new();
    public SummaryReport Summary { get; private set; } = new();
    public List<MostBorrowedBook> MostBorrowed { get; private set; } = new();
    public List<MonthlyLoanStat> MonthlyLoans { get; private set; } = new();
    public LibrarySetting Settings { get; private set; } = new();

    public Result Login(string username, string password)
    {
        try
        {
            var resp = http.PostAsJsonAsync("api/auth/login", new { username = username.Trim(), password })
                           .GetAwaiter().GetResult();
            var body = resp.Content.ReadFromJsonAsync<ApiResult<AuthPayload>>(JsonOpts)
                           .GetAwaiter().GetResult();

            if (!resp.IsSuccessStatusCode || body is null || !body.Ok || body.Data is null)
                return new Result(false, body?.Message ?? "Invalid username or password.");

            if (body.Data.Role.Equals("Member", StringComparison.OrdinalIgnoreCase))
                return new Result(false, "Member accounts should sign in via the Web Portal.");

            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.Data.Token);
            CurrentUser = new StaffMember
            {
                Username = body.Data.Username,
                FullName = body.Data.FullName,
                Role = body.Data.Role,
                IsActive = true
            };

            SyncAll();
            return new Result(true, body.Message);
        }
        catch (Exception ex)
        {
            return new Result(false, $"Cannot connect to API ({ApiBaseUrl}): {ex.Message}");
        }
    }

    public void Logout()
    {
        CurrentUser = null;
        http.DefaultRequestHeaders.Authorization = null;
        Books.Clear();
        Members.Clear();
        Loans.Clear();
        Reservations.Clear();
        Staff.Clear();
    }

    public void SyncAll()
    {
        if (CurrentUser is null) return;

        Books = GetOrDefault<List<Book>>("api/books") ?? new();
        Members = GetOrDefault<List<Member>>("api/members") ?? new();
        Loans = GetOrDefault<List<Loan>>("api/loans") ?? new();
        Reservations = GetOrDefault<List<Reservation>>("api/reservations") ?? new();
        Summary = GetOrDefault<SummaryReport>("api/reports/summary") ?? new();
        MostBorrowed = GetOrDefault<List<MostBorrowedBook>>("api/reports/most-borrowed?top=10") ?? new();
        MonthlyLoans = GetOrDefault<List<MonthlyLoanStat>>("api/reports/monthly-loans?months=6") ?? new();
        Settings = GetOrDefault<LibrarySetting>("api/users/settings") ?? new();

        if (CurrentUser.Role.Equals("Administrator", StringComparison.OrdinalIgnoreCase))
            Staff = GetOrDefault<List<StaffMember>>("api/users") ?? new();

        DataChanged?.Invoke();
    }

    // ---- Books ------------------------------------------------------------
    public List<string> Categories() =>
        Books.Select(b => b.Category).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().OrderBy(c => c).ToList();

    public Result AddBook(string title, string author, string isbn, string category, int totalCopies) =>
        Mutate(HttpMethod.Post, "api/books", new { title, author, isbn, category, totalCopies });

    public Result UpdateBook(int id, string title, string author, string isbn, string category, int totalCopies) =>
        Mutate(HttpMethod.Put, $"api/books/{id}", new { title, author, isbn, category, totalCopies });

    public Result DeleteBook(int id) =>
        Mutate(HttpMethod.Delete, $"api/books/{id}");

    // ---- Members ----------------------------------------------------------
    public Result AddMember(string name, string email, string phone) =>
        Mutate(HttpMethod.Post, "api/members", new { name, email, phone });

    public Result UpdateMember(int id, string name, string email, string phone, bool isActive) =>
        Mutate(HttpMethod.Put, $"api/members/{id}", new { name, email, phone, isActive });

    public Result DeleteMember(int id) =>
        Mutate(HttpMethod.Delete, $"api/members/{id}");

    // ---- Loans ------------------------------------------------------------
    public Result IssueLoan(int memberId, int bookId) =>
        Mutate(HttpMethod.Post, "api/loans/issue", new { memberId, bookId });

    public Result ReturnLoan(int loanId) =>
        Mutate(HttpMethod.Post, $"api/loans/{loanId}/return");

    public Result RenewLoan(int loanId) =>
        Mutate(HttpMethod.Post, $"api/loans/{loanId}/renew");

    public Result PayFine(int loanId) =>
        Mutate(HttpMethod.Post, $"api/loans/{loanId}/pay-fine");

    // ---- Reservations -----------------------------------------------------
    public Result CancelReservation(int reservationId) =>
        Mutate(HttpMethod.Post, $"api/reservations/{reservationId}/cancel");

    // ---- Staff & Settings (Administrator) ---------------------------------
    public Result AddStaff(string username, string password, string fullName, string role) =>
        Mutate(HttpMethod.Post, "api/users", new { username, password, fullName, role });

    public Result UpdateStaff(int id, string role, bool isActive) =>
        Mutate(HttpMethod.Put, $"api/users/{id}", new { role, isActive });

    public Result UpdateSettings(LibrarySetting setting) =>
        Mutate(HttpMethod.Put, "api/users/settings", setting);

    // ---- HTTP helpers -----------------------------------------------------
    private Result Mutate(HttpMethod method, string url, object? payload = null)
    {
        try
        {
            using var req = new HttpRequestMessage(method, url);
            if (payload is not null) req.Content = JsonContent.Create(payload, options: JsonOpts);
            using var resp = http.Send(req);
            var body = resp.Content.ReadFromJsonAsync<ApiResult>(JsonOpts).GetAwaiter().GetResult();
            var res = new Result(body?.Ok ?? resp.IsSuccessStatusCode, body?.Message ?? resp.ReasonPhrase ?? "Request failed.");
            if (res.Ok)
            {
                StatusMessage?.Invoke(res.Message);
                SyncAll();
            }
            return res;
        }
        catch (Exception ex)
        {
            return new Result(false, $"API error: {ex.Message}");
        }
    }

    private T? GetOrDefault<T>(string url)
    {
        try
        {
            return http.GetFromJsonAsync<T>(url, JsonOpts).GetAwaiter().GetResult();
        }
        catch
        {
            return default;
        }
    }

    private sealed record ApiResult(bool Ok, string Message);
    private sealed record ApiResult<T>(bool Ok, string Message, T? Data);
    private sealed record AuthPayload(string Token, string Username, string FullName, string Role, int? MemberId);
}
