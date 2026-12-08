using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public partial class StaffForm : Form
{
    private readonly LibraryService libraryService;
    private readonly DataGridView grid;
    private readonly TextBox txtUsername;
    private readonly TextBox txtFullName;
    private readonly TextBox txtPassword;
    private readonly ComboBox cmbRole;
    private readonly CheckBox chkActive;
    private readonly NumericUpDown numLoanDays;
    private readonly NumericUpDown numMaxLoans;
    private readonly NumericUpDown numMaxRenewals;
    private readonly NumericUpDown numFinePerDay;
    private readonly Label lblMsg;
    private int? selectedUserId;
    private bool isLoadingGrid;

    public StaffForm() : this(new LibraryService()) { }

    public StaffForm(LibraryService service)
    {
        libraryService = service;
        BackColor = Theme.Surface;
        Font = new Font("Segoe UI", 9.5f);

        var split = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Theme.Surface
        };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // ---- Left: Users Grid ---------------------------------------------
        grid = Theme.MakeGrid();
        grid.Columns.Add("Id", "ID");
        grid.Columns["Id"]!.FillWeight = 40;
        grid.Columns.Add("Username", "Username");
        grid.Columns["Username"]!.FillWeight = 90;
        grid.Columns.Add("FullName", "Full Name");
        grid.Columns["FullName"]!.FillWeight = 130;
        grid.Columns.Add("Role", "Role");
        grid.Columns["Role"]!.FillWeight = 85;
        grid.Columns.Add("Status", "Status");
        grid.Columns["Status"]!.FillWeight = 65;
        grid.CellClick += Grid_CellClick;

        var leftCard = Theme.MakeCardContainer("System Users & Roles", grid);
        leftCard.Margin = new Padding(0, 0, 8, 0);
        split.Controls.Add(leftCard, 0, 0);

        // ---- Right: User Management + Library Rules -----------------------
        var rightCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.CardBg,
            Padding = new Padding(16),
            AutoScroll = true
        };

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1
        };

        var lblUserHead = new Label
        {
            Text = "Create / Update User",
            AutoSize = true,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Theme.TextDark,
            Margin = new Padding(0, 0, 0, 8)
        };

        txtUsername = Theme.MakeTextBox("Username");
        txtFullName = Theme.MakeTextBox("Full name");
        txtPassword = Theme.MakeTextBox("Password (for new user)");
        txtPassword.UseSystemPasswordChar = true;

        cmbRole = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 0, 8) };
        cmbRole.Items.AddRange(new object[] { "Librarian", "Administrator", "Member" });
        cmbRole.SelectedIndex = 0;

        chkActive = new CheckBox { Text = "Account Active", Checked = true, AutoSize = true, Margin = new Padding(0, 2, 0, 8) };

        var userBtns = new TableLayoutPanel { Dock = DockStyle.Top, Height = 38, ColumnCount = 2, RowCount = 1 };
        userBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        userBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var btnCreate = Theme.MakeButton("Create User", Theme.Primary, Color.White, 32);
        var btnUpdateRole = Theme.MakeButton("Update Role/Status", Theme.Success, Color.White, 32);
        btnCreate.Dock = DockStyle.Fill;
        btnUpdateRole.Dock = DockStyle.Fill;
        btnCreate.Margin = new Padding(0, 0, 4, 0);
        btnUpdateRole.Margin = new Padding(4, 0, 0, 0);

        btnCreate.Click += CreateUser_Click;
        btnUpdateRole.Click += UpdateUser_Click;
        userBtns.Controls.Add(btnCreate, 0, 0);
        userBtns.Controls.Add(btnUpdateRole, 1, 0);

        var lblRulesHead = new Label
        {
            Text = "Library Policy Settings",
            AutoSize = true,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Theme.TextDark,
            Margin = new Padding(0, 18, 0, 8)
        };

        numLoanDays = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 90, Value = 14, Margin = new Padding(0, 2, 0, 6) };
        numMaxLoans = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 20, Value = 3, Margin = new Padding(0, 2, 0, 6) };
        numMaxRenewals = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 10, Value = 1, Margin = new Padding(0, 2, 0, 6) };
        numFinePerDay = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 100, DecimalPlaces = 2, Value = 2, Margin = new Padding(0, 2, 0, 8) };

        var btnSaveRules = Theme.MakeButton("Save Policy Settings", Theme.SidebarBg, Color.White, 34);
        btnSaveRules.Dock = DockStyle.Top;
        btnSaveRules.Click += SaveSettings_Click;

        lblMsg = new Label { Text = "", AutoSize = true, MaximumSize = new Size(320, 0), Margin = new Padding(0, 8, 0, 0) };

        form.Controls.Add(lblUserHead);
        form.Controls.Add(Theme.MakeFieldLabel("Username *"));
        form.Controls.Add(txtUsername);
        form.Controls.Add(Theme.MakeFieldLabel("Full Name *"));
        form.Controls.Add(txtFullName);
        form.Controls.Add(Theme.MakeFieldLabel("Password (new user)"));
        form.Controls.Add(txtPassword);
        form.Controls.Add(Theme.MakeFieldLabel("Role"));
        form.Controls.Add(cmbRole);
        form.Controls.Add(chkActive);
        form.Controls.Add(userBtns);
        form.Controls.Add(lblRulesHead);
        form.Controls.Add(Theme.MakeFieldLabel("Loan Duration (Days)"));
        form.Controls.Add(numLoanDays);
        form.Controls.Add(Theme.MakeFieldLabel("Max Loans Per Member"));
        form.Controls.Add(numMaxLoans);
        form.Controls.Add(Theme.MakeFieldLabel("Max Renewals"));
        form.Controls.Add(numMaxRenewals);
        form.Controls.Add(Theme.MakeFieldLabel("Overdue Fine Per Day (Birr)"));
        form.Controls.Add(numFinePerDay);
        form.Controls.Add(btnSaveRules);
        form.Controls.Add(lblMsg);

        rightCard.Controls.Add(form);
        split.Controls.Add(rightCard, 1, 0);
        Controls.Add(split);

        libraryService.DataChanged += LoadAll;
        Disposed += (_, _) => libraryService.DataChanged -= LoadAll;
        LoadAll();
    }

    private void LoadAll()
    {
        isLoadingGrid = true;
        grid.Rows.Clear();
        foreach (var u in libraryService.Staff)
        {
            int idx = grid.Rows.Add(u.Id, u.Username, u.FullName, u.Role, u.IsActive ? "Active" : "Inactive");
            grid.Rows[idx].Cells["Status"].Style.ForeColor = u.IsActive ? Theme.Success : Theme.Danger;
        }
        grid.ClearSelection();
        grid.CurrentCell = null;
        isLoadingGrid = false;

        var s = libraryService.Settings;
        numLoanDays.Value = Math.Clamp(s.LoanDays, 1, 90);
        numMaxLoans.Value = Math.Clamp(s.MaxLoansPerMember, 1, 20);
        numMaxRenewals.Value = Math.Clamp(s.MaxRenewals, 0, 10);
        numFinePerDay.Value = Math.Clamp(s.FinePerDay, 0, 100);
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (isLoadingGrid || e.RowIndex < 0) return;
        int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["Id"].Value);
        var u = libraryService.Staff.FirstOrDefault(x => x.Id == id);
        if (u is null) return;

        selectedUserId = u.Id;
        txtUsername.Text = u.Username;
        txtFullName.Text = u.FullName;
        cmbRole.SelectedItem = u.Role;
        chkActive.Checked = u.IsActive;
    }

    private void CreateUser_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            ShowMsg("Username, Full Name, and Password are required.", true);
            return;
        }
        var res = libraryService.AddStaff(txtUsername.Text, txtPassword.Text, txtFullName.Text, cmbRole.SelectedItem?.ToString() ?? "Librarian");
        ShowMsg(res.Message, !res.Ok);
        if (res.Ok) txtPassword.Clear();
    }

    private void UpdateUser_Click(object? sender, EventArgs e)
    {
        if (!selectedUserId.HasValue)
        {
            ShowMsg("Select a user from the table first.", true);
            return;
        }
        var res = libraryService.UpdateStaff(selectedUserId.Value, cmbRole.SelectedItem?.ToString() ?? "Librarian", chkActive.Checked);
        ShowMsg(res.Message, !res.Ok);
    }

    private void SaveSettings_Click(object? sender, EventArgs e)
    {
        var res = libraryService.UpdateSettings(new LibrarySetting
        {
            LoanDays = (int)numLoanDays.Value,
            MaxLoansPerMember = (int)numMaxLoans.Value,
            MaxRenewals = (int)numMaxRenewals.Value,
            FinePerDay = numFinePerDay.Value
        });
        ShowMsg(res.Message, !res.Ok);
    }

    private void ShowMsg(string msg, bool isError)
    {
        lblMsg.ForeColor = isError ? Theme.Danger : Theme.Success;
        lblMsg.Text = msg;
    }
}
