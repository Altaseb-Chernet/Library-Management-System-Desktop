using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public partial class ReportsForm : Form
{
    private readonly LibraryService libraryService;
    private readonly Label lblBanner;
    private readonly DataGridView overdueGrid;
    private readonly DataGridView popularGrid;
    private readonly DataGridView finesGrid;
    private readonly DataGridView monthlyGrid;

    public ReportsForm() : this(new LibraryService()) { }

    public ReportsForm(LibraryService service)
    {
        libraryService = service;
        BackColor = Theme.Surface;
        Font = new Font("Segoe UI", 9.5f);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var bannerCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.CardBg,
            Padding = new Padding(14, 0, 14, 0),
            Margin = new Padding(0, 0, 0, 8)
        };
        lblBanner = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Theme.TextDark,
            TextAlign = ContentAlignment.MiddleLeft
        };
        bannerCard.Controls.Add(lblBanner);

        var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f) };

        overdueGrid = Theme.MakeGrid();
        overdueGrid.Columns.Add("Id", "Loan #");
        overdueGrid.Columns.Add("Member", "Member");
        overdueGrid.Columns.Add("Book", "Book Title");
        overdueGrid.Columns.Add("DueDate", "Due Date");
        overdueGrid.Columns.Add("DaysLate", "Days Late");
        overdueGrid.Columns.Add("Fine", "Fine (Birr)");

        popularGrid = Theme.MakeGrid();
        popularGrid.Columns.Add("Title", "Book Title");
        popularGrid.Columns.Add("Author", "Author");
        popularGrid.Columns.Add("Count", "Times Borrowed");

        finesGrid = Theme.MakeGrid();
        finesGrid.Columns.Add("Id", "Loan #");
        finesGrid.Columns.Add("Member", "Member");
        finesGrid.Columns.Add("Book", "Book Title");
        finesGrid.Columns.Add("Status", "Status");
        finesGrid.Columns.Add("Fine", "Unpaid Fine (Birr)");

        monthlyGrid = Theme.MakeGrid();
        monthlyGrid.Columns.Add("Month", "Month");
        monthlyGrid.Columns.Add("Count", "Loans Issued");

        tabs.TabPages.Add(MakeTab("Overdue Loans", overdueGrid));
        tabs.TabPages.Add(MakeTab("Most Borrowed Books", popularGrid));
        tabs.TabPages.Add(MakeTab("Unpaid Fines", finesGrid));
        tabs.TabPages.Add(MakeTab("Monthly Loan Stats", monthlyGrid));

        root.Controls.Add(bannerCard, 0, 0);
        root.Controls.Add(tabs, 0, 1);
        Controls.Add(root);

        libraryService.DataChanged += LoadReports;
        Disposed += (_, _) => libraryService.DataChanged -= LoadReports;
        LoadReports();
    }

    private static TabPage MakeTab(string title, DataGridView grid)
    {
        var page = new TabPage(title) { BackColor = Theme.CardBg, Padding = new Padding(10) };
        page.Controls.Add(grid);
        return page;
    }

    private void LoadReports()
    {
        var s = libraryService.Summary;
        lblBanner.Text =
            $"Books: {s.TotalBooks}    |    Members: {s.TotalMembers}    |    " +
            $"Active Loans: {s.ActiveLoans}    |    Overdue: {s.OverdueLoans}    |    " +
            $"Unpaid Fines: {s.TotalUnpaidFines:N2} Birr    |    Pending Reservations: {s.PendingReservations}";

        overdueGrid.Rows.Clear();
        foreach (var l in libraryService.Loans.Where(x => x.Status == "Overdue"))
        {
            int daysLate = Math.Max(0, (DateTime.Today - l.DueDate.Date).Days);
            overdueGrid.Rows.Add(l.Id, l.MemberName, l.BookTitle, l.DueDate.ToString("dd MMM yyyy"), daysLate, l.Fine.ToString("N2"));
        }

        popularGrid.Rows.Clear();
        foreach (var b in libraryService.MostBorrowed)
            popularGrid.Rows.Add(b.Title, b.Author, b.BorrowCount);

        finesGrid.Rows.Clear();
        foreach (var l in libraryService.Loans.Where(x => !x.FinePaid && x.Fine > 0).OrderByDescending(x => x.Fine))
            finesGrid.Rows.Add(l.Id, l.MemberName, l.BookTitle, l.Status, l.Fine.ToString("N2"));

        monthlyGrid.Rows.Clear();
        foreach (var m in libraryService.MonthlyLoans)
            monthlyGrid.Rows.Add(m.Month, m.LoanCount);
    }
}
