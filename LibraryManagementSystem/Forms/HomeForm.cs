using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public partial class HomeForm : Form
{
    private readonly LibraryService libraryService;
    private readonly Label lblTotalBooks;
    private readonly Label lblTotalMembers;
    private readonly Label lblActiveLoans;
    private readonly Label lblOverdueLoans;
    private readonly Label lblUnpaidFines;
    private readonly Label lblPendingRes;
    private readonly DataGridView overdueGrid;
    private readonly DataGridView popularGrid;

    public HomeForm() : this(new LibraryService()) { }

    public HomeForm(LibraryService service)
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
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 226));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // ---- KPI Grid (3 columns x 2 rows so cards never crowd or overlap) -
        var kpiRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2
        };
        for (int i = 0; i < 3; i++)
            kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        kpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        kpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        kpiRow.Controls.Add(Theme.MakeCard("Total Books", out lblTotalBooks, Theme.Primary), 0, 0);
        kpiRow.Controls.Add(Theme.MakeCard("Total Members", out lblTotalMembers, Theme.Success), 1, 0);
        kpiRow.Controls.Add(Theme.MakeCard("Active Loans", out lblActiveLoans, Theme.PrimaryDark), 2, 0);
        kpiRow.Controls.Add(Theme.MakeCard("Overdue Loans", out lblOverdueLoans, Theme.Danger), 0, 1);
        kpiRow.Controls.Add(Theme.MakeCard("Unpaid Fines (Birr)", out lblUnpaidFines, Theme.Warning), 1, 1);
        kpiRow.Controls.Add(Theme.MakeCard("Pending Reservations", out lblPendingRes, Color.FromArgb(124, 58, 237)), 2, 1);

        // ---- Bottom Split: Overdue Alerts | Most Borrowed -----------------
        var bottomRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        bottomRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        bottomRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

        overdueGrid = Theme.MakeGrid();
        overdueGrid.Columns.Add("Member", "Member");
        overdueGrid.Columns.Add("Book", "Book Title");
        overdueGrid.Columns.Add("DueDate", "Due");
        overdueGrid.Columns.Add("DaysLate", "Late");
        overdueGrid.Columns.Add("Fine", "Fine");

        popularGrid = Theme.MakeGrid();
        popularGrid.Columns.Add("Title", "Book Title");
        popularGrid.Columns.Add("Author", "Author");
        popularGrid.Columns.Add("Count", "Borrowed");

        bottomRow.Controls.Add(Theme.MakeCardContainer("Overdue Loan Alerts", overdueGrid), 0, 0);
        bottomRow.Controls.Add(Theme.MakeCardContainer("Most Borrowed Books", popularGrid), 1, 0);

        root.Controls.Add(kpiRow, 0, 0);
        root.Controls.Add(bottomRow, 0, 1);
        Controls.Add(root);

        libraryService.DataChanged += RefreshData;
        Disposed += (_, _) => libraryService.DataChanged -= RefreshData;
        RefreshData();
    }

    private void RefreshData()
    {
        var s = libraryService.Summary;
        lblTotalBooks.Text = s.TotalBooks.ToString();
        lblTotalMembers.Text = s.TotalMembers.ToString();
        lblActiveLoans.Text = s.ActiveLoans.ToString();
        lblOverdueLoans.Text = s.OverdueLoans.ToString();
        lblOverdueLoans.ForeColor = s.OverdueLoans > 0 ? Theme.Danger : Theme.TextDark;
        lblUnpaidFines.Text = s.TotalUnpaidFines.ToString("N2");
        lblPendingRes.Text = s.PendingReservations.ToString();

        overdueGrid.Rows.Clear();
        foreach (var l in libraryService.Loans.Where(x => x.Status == "Overdue"))
        {
            int daysLate = Math.Max(0, (DateTime.Today - l.DueDate.Date).Days);
            overdueGrid.Rows.Add(l.MemberName, l.BookTitle, l.DueDate.ToString("dd MMM yyyy"), daysLate, l.Fine.ToString("N2"));
        }

        popularGrid.Rows.Clear();
        foreach (var b in libraryService.MostBorrowed)
            popularGrid.Rows.Add(b.Title, b.Author, b.BorrowCount);
    }
}
