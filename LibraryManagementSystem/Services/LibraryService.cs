using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

/// <summary>
/// Shared desktop state & event coordinator. Delegates HTTP calls to dedicated API services.
/// </summary>
public sealed class LibraryService
{
    private readonly LibraryApiClient api;
    private readonly AuthApiService authApi;
    private readonly BookApiService bookApi;
    private readonly MemberApiService memberApi;
    private readonly LoanApiService loanApi;
    private readonly ReservationApiService reservationApi;
    private readonly ReportApiService reportApi;
    private readonly StaffApiService staffApi;

    public LibraryService()
    {
        api = new LibraryApiClient();
        authApi = new AuthApiService(api);
        bookApi = new BookApiService(api);
        memberApi = new MemberApiService(api);
        loanApi = new LoanApiService(api);
        reservationApi = new ReservationApiService(api);
        reportApi = new ReportApiService(api);
        staffApi = new StaffApiService(api);
    }

    public event Action? DataChanged;
    public event Action<string>? StatusMessage;

    public StaffMember? CurrentUser { get; private set; }
    public string ApiBaseUrl => api.BaseUrl;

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
        var (res, user) = authApi.Login(username, password);
        if (!res.Ok || user is null) return res;

        CurrentUser = user;
        SyncAll();
        return res;
    }

    public void Logout()
    {
        CurrentUser = null;
        authApi.Logout();
        Books.Clear();
        Members.Clear();
        Loans.Clear();
        Reservations.Clear();
        Staff.Clear();
    }

    public void SyncAll()
    {
        if (CurrentUser is null) return;

        Books = bookApi.GetAll();
        Members = memberApi.GetAll();
        Loans = loanApi.GetAll();
        Reservations = reservationApi.GetAll();
        Summary = reportApi.GetSummary();
        MostBorrowed = reportApi.GetMostBorrowed();
        MonthlyLoans = reportApi.GetMonthlyLoans();
        Settings = staffApi.GetSettings();

        if (CurrentUser.Role.Equals("Administrator", StringComparison.OrdinalIgnoreCase))
            Staff = staffApi.GetUsers();

        DataChanged?.Invoke();
    }

    // ---- Books ------------------------------------------------------------
    public List<string> Categories() =>
        Books.Select(b => b.Category).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().OrderBy(c => c).ToList();

    public Result AddBook(string title, string author, string isbn, string category, int totalCopies) =>
        Notify(bookApi.Add(title, author, isbn, category, totalCopies));

    public Result UpdateBook(int id, string title, string author, string isbn, string category, int totalCopies) =>
        Notify(bookApi.Update(id, title, author, isbn, category, totalCopies));

    public Result DeleteBook(int id) =>
        Notify(bookApi.Delete(id));

    // ---- Members ----------------------------------------------------------
    public Result AddMember(string name, string email, string phone) =>
        Notify(memberApi.Add(name, email, phone));

    public Result UpdateMember(int id, string name, string email, string phone, bool isActive) =>
        Notify(memberApi.Update(id, name, email, phone, isActive));

    public Result DeleteMember(int id) =>
        Notify(memberApi.Delete(id));

    // ---- Loans ------------------------------------------------------------
    public Result IssueLoan(int memberId, int bookId) =>
        Notify(loanApi.Issue(memberId, bookId));

    public Result ReturnLoan(int loanId) =>
        Notify(loanApi.Return(loanId));

    public Result RenewLoan(int loanId) =>
        Notify(loanApi.Renew(loanId));

    public Result PayFine(int loanId) =>
        Notify(loanApi.PayFine(loanId));

    // ---- Reservations -----------------------------------------------------
    public Result CancelReservation(int reservationId) =>
        Notify(reservationApi.Cancel(reservationId));

    // ---- Staff & Settings (Administrator) ---------------------------------
    public Result AddStaff(string username, string password, string fullName, string role) =>
        Notify(staffApi.AddUser(username, password, fullName, role));

    public Result UpdateStaff(int id, string role, bool isActive) =>
        Notify(staffApi.UpdateUser(id, role, isActive));

    public Result UpdateSettings(LibrarySetting setting) =>
        Notify(staffApi.UpdateSettings(setting));

    private Result Notify(Result res)
    {
        if (res.Ok)
        {
            StatusMessage?.Invoke(res.Message);
            SyncAll();
        }
        return res;
    }
}
