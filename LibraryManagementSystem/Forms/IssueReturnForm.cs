using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public partial class IssueReturnForm : Form
{
    private readonly LibraryService libraryService;
    private readonly ComboBox cmbMember;
    private readonly ComboBox cmbBook;
    private readonly Label lblSmartHint;
    private readonly ComboBox cmbFilter;
    private readonly DataGridView grid;

    public IssueReturnForm() : this(new LibraryService()) { }

    public IssueReturnForm(LibraryService service)
    {
        libraryService = service;
        BackColor = Theme.Surface;
        Font = new Font("Segoe UI", 9.5f);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 118)); // Issue card
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));  // Filter & actions
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Loans grid

        // ---- Top: Smart Issue Card ----------------------------------------
        var issueCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.CardBg,
            Padding = new Padding(14, 10, 14, 10),
            Margin = new Padding(0, 0, 0, 8)
        };

        var issueLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 3
        };
        issueLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        issueLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        issueLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        issueLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        issueLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        issueLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        cmbMember = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = nameof(Member.Name),
            Margin = new Padding(0, 2, 10, 2)
        };
        cmbMember.SelectedIndexChanged += (_, _) => UpdateSmartHint();

        cmbBook = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = nameof(Book.Title),
            Margin = new Padding(0, 2, 10, 2)
        };
        cmbBook.SelectedIndexChanged += (_, _) => UpdateSmartHint();

        var btnIssue = Theme.MakeButton("Issue Book", Theme.Primary, Color.White, 32);
        btnIssue.Dock = DockStyle.Fill;
        btnIssue.Margin = new Padding(0);
        btnIssue.Click += Issue_Click;

        lblSmartHint = new Label
        {
            Text = "Select a member and book to check eligibility and availability.",
            Dock = DockStyle.Fill,
            ForeColor = Theme.TextMuted,
            Font = new Font("Segoe UI", 9f),
            TextAlign = ContentAlignment.MiddleLeft
        };

        issueLayout.Controls.Add(Theme.MakeFieldLabel("Select Member"), 0, 0);
        issueLayout.Controls.Add(Theme.MakeFieldLabel("Select Available Book"), 1, 0);
        issueLayout.Controls.Add(cmbMember, 0, 1);
        issueLayout.Controls.Add(cmbBook, 1, 1);
        issueLayout.Controls.Add(btnIssue, 2, 1);
        issueLayout.Controls.Add(lblSmartHint, 0, 2);
        issueLayout.SetColumnSpan(lblSmartHint, 3);

        issueCard.Controls.Add(issueLayout);

        // ---- Middle: Filter & Loan Actions --------------------------------
        var actionBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.CardBg,
            Padding = new Padding(14, 8, 14, 8),
            Margin = new Padding(0, 0, 0, 8),
            ColumnCount = 5,
            RowCount = 1
        };
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));

        var lblFilter = new Label
        {
            Text = "Filter:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        cmbFilter = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 2, 14, 2)
        };
        cmbFilter.Items.AddRange(new object[] { "All", "Active", "Overdue", "Returned" });
        cmbFilter.SelectedIndex = 0;
        cmbFilter.SelectedIndexChanged += (_, _) => LoadLoans();

        var btnReturn = Theme.MakeButton("Return Selected", Theme.Success, Color.White, 32);
        var btnRenew = Theme.MakeButton("Renew Selected", Theme.Primary, Color.White, 32);
        var btnPayFine = Theme.MakeButton("Collect Fine", Theme.Warning, Color.White, 32);

        foreach (var b in new[] { btnReturn, btnRenew, btnPayFine })
        {
            b.Dock = DockStyle.Fill;
            b.Margin = new Padding(4, 0, 4, 0);
        }

        btnReturn.Click += Return_Click;
        btnRenew.Click += Renew_Click;
        btnPayFine.Click += PayFine_Click;

        actionBar.Controls.Add(lblFilter, 0, 0);
        actionBar.Controls.Add(cmbFilter, 1, 0);
        actionBar.Controls.Add(btnReturn, 2, 0);
        actionBar.Controls.Add(btnRenew, 3, 0);
        actionBar.Controls.Add(btnPayFine, 4, 0);

        // ---- Bottom: Loans Grid -------------------------------------------
        grid = Theme.MakeGrid();
        grid.Columns.Add("Id", "Loan #");
        grid.Columns["Id"]!.FillWeight = 45;
        grid.Columns.Add("Member", "Member");
        grid.Columns["Member"]!.FillWeight = 110;
        grid.Columns.Add("Book", "Book Title");
        grid.Columns["Book"]!.FillWeight = 135;
        grid.Columns.Add("Issued", "Issued");
        grid.Columns["Issued"]!.FillWeight = 75;
        grid.Columns.Add("Due", "Due Date");
        grid.Columns["Due"]!.FillWeight = 75;
        grid.Columns.Add("Returned", "Returned");
        grid.Columns["Returned"]!.FillWeight = 75;
        grid.Columns.Add("Status", "Status");
        grid.Columns["Status"]!.FillWeight = 65;
        grid.Columns.Add("Fine", "Fine (Birr)");
        grid.Columns["Fine"]!.FillWeight = 70;
        grid.Columns.Add("Paid", "Fine Paid");
        grid.Columns["Paid"]!.FillWeight = 60;

        var gridCard = Theme.MakeCardContainer("Loan Transactions", grid);

        root.Controls.Add(issueCard, 0, 0);
        root.Controls.Add(actionBar, 0, 1);
        root.Controls.Add(gridCard, 0, 2);
        Controls.Add(root);

        libraryService.DataChanged += RefreshAll;
        Disposed += (_, _) => libraryService.DataChanged -= RefreshAll;
        RefreshAll();
    }

    private void RefreshAll()
    {
        cmbMember.DataSource = libraryService.Members.Where(m => m.IsActive).OrderBy(m => m.Name).ToList();
        cmbBook.DataSource = libraryService.Books.Where(b => b.AvailableCopies > 0).OrderBy(b => b.Title).ToList();
        UpdateSmartHint();
        LoadLoans();
    }

    private void UpdateSmartHint()
    {
        var m = cmbMember.SelectedItem as Member;
        var b = cmbBook.SelectedItem as Book;
        if (m is null || b is null)
        {
            lblSmartHint.Text = "Select an active member and an available book.";
            lblSmartHint.ForeColor = Theme.TextMuted;
            return;
        }

        int maxLoans = libraryService.Settings.MaxLoansPerMember;
        bool hasOverdue = libraryService.Loans.Any(l => l.MemberId == m.Id && l.Status == "Overdue");
        bool hasUnpaid = libraryService.Loans.Any(l => l.MemberId == m.Id && l.Fine > 0 && !l.FinePaid);
        int pendingRes = libraryService.Reservations.Count(r => r.BookId == b.Id && r.Status == "Pending");

        if (hasOverdue)
        {
            lblSmartHint.Text = $"Blocked: {m.Name} has overdue books that must be returned first.";
            lblSmartHint.ForeColor = Theme.Danger;
        }
        else if (hasUnpaid)
        {
            lblSmartHint.Text = $"Blocked: {m.Name} has unpaid fines. Collect fines before issuing.";
            lblSmartHint.ForeColor = Theme.Danger;
        }
        else if (m.ActiveLoans >= maxLoans)
        {
            lblSmartHint.Text = $"Blocked: {m.Name} already has {m.ActiveLoans}/{maxLoans} active loans.";
            lblSmartHint.ForeColor = Theme.Danger;
        }
        else
        {
            string resNote = pendingRes > 0 ? $"  |  {pendingRes} pending reservation(s)" : "";
            lblSmartHint.Text = $"{m.Name}: {m.ActiveLoans}/{maxLoans} loans  |  '{b.Title}': {b.AvailableCopies} available{resNote}";
            lblSmartHint.ForeColor = Theme.Success;
        }
    }

    private void LoadLoans()
    {
        var filter = cmbFilter.SelectedItem as string ?? "All";
        var list = libraryService.Loans.Where(l => filter == "All" || l.Status == filter).ToList();

        grid.Rows.Clear();
        foreach (var l in list)
        {
            int idx = grid.Rows.Add(
                l.Id,
                l.MemberName,
                l.BookTitle,
                l.IssueDate.ToString("dd MMM yyyy"),
                l.DueDate.ToString("dd MMM yyyy"),
                l.ReturnDate?.ToString("dd MMM yyyy") ?? "-",
                l.Status,
                l.Fine.ToString("N2"),
                l.Fine <= 0 ? "-" : (l.FinePaid ? "Yes" : "No"));

            grid.Rows[idx].Cells["Status"].Style.ForeColor = l.Status switch
            {
                "Overdue" => Theme.Danger,
                "Active" => Theme.Primary,
                _ => Theme.Success
            };
        }
    }

    private int? SelectedLoanId() =>
        grid.SelectedRows.Count > 0 ? Convert.ToInt32(grid.SelectedRows[0].Cells["Id"].Value) : null;

    private void Issue_Click(object? sender, EventArgs e)
    {
        if (cmbMember.SelectedItem is not Member m || cmbBook.SelectedItem is not Book b) return;
        var res = libraryService.IssueLoan(m.Id, b.Id);
        ShowFeedback(res);
    }

    private void Return_Click(object? sender, EventArgs e)
    {
        var id = SelectedLoanId();
        if (!id.HasValue) { MessageBox.Show("Select a loan row first."); return; }
        ShowFeedback(libraryService.ReturnLoan(id.Value));
    }

    private void Renew_Click(object? sender, EventArgs e)
    {
        var id = SelectedLoanId();
        if (!id.HasValue) { MessageBox.Show("Select a loan row first."); return; }
        ShowFeedback(libraryService.RenewLoan(id.Value));
    }

    private void PayFine_Click(object? sender, EventArgs e)
    {
        var id = SelectedLoanId();
        if (!id.HasValue) { MessageBox.Show("Select a loan row first."); return; }
        ShowFeedback(libraryService.PayFine(id.Value));
    }

    private static void ShowFeedback(Result res) =>
        MessageBox.Show(res.Message, "Issue / Return", MessageBoxButtons.OK,
            res.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
}
