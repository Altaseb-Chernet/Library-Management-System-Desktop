using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public partial class MembersForm : Form
{
    private readonly LibraryService libraryService;
    private readonly TextBox txtSearch;
    private readonly DataGridView grid;
    private readonly TextBox txtName;
    private readonly TextBox txtEmail;
    private readonly TextBox txtPhone;
    private readonly CheckBox chkActive;
    private readonly Label lblFormMsg;
    private int? selectedMemberId;
    private bool isLoadingGrid;

    public MembersForm() : this(new LibraryService()) { }

    public MembersForm(LibraryService service)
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
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var leftCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.CardBg,
            Padding = new Padding(14),
            Margin = new Padding(0, 0, 8, 0)
        };

        txtSearch = new TextBox
        {
            Dock = DockStyle.Top,
            PlaceholderText = "Search by code (M-001), name, email, or phone...",
            Font = new Font("Segoe UI", 10f),
            Margin = new Padding(0, 0, 0, 10)
        };
        txtSearch.TextChanged += (_, _) => LoadGrid();

        var searchWrap = new Panel { Dock = DockStyle.Top, Height = 38 };
        searchWrap.Controls.Add(txtSearch);

        grid = Theme.MakeGrid();
        grid.Columns.Add("Id", "ID");
        grid.Columns["Id"]!.Visible = false;
        grid.Columns.Add("Code", "Code");
        grid.Columns["Code"]!.FillWeight = 55;
        grid.Columns.Add("Name", "Full Name");
        grid.Columns["Name"]!.FillWeight = 120;
        grid.Columns.Add("Email", "Email");
        grid.Columns["Email"]!.FillWeight = 120;
        grid.Columns.Add("Phone", "Phone");
        grid.Columns["Phone"]!.FillWeight = 85;
        grid.Columns.Add("Loans", "Active Loans");
        grid.Columns["Loans"]!.FillWeight = 65;
        grid.Columns.Add("Status", "Status");
        grid.Columns["Status"]!.FillWeight = 60;
        grid.CellClick += Grid_CellClick;

        leftCard.Controls.Add(grid);
        leftCard.Controls.Add(searchWrap);
        split.Controls.Add(leftCard, 0, 0);

        // ---- Right: Member Form -------------------------------------------
        var rightCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.CardBg,
            Padding = new Padding(16)
        };

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1
        };

        var heading = new Label
        {
            Text = "Member Details",
            AutoSize = true,
            Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
            ForeColor = Theme.TextDark,
            Margin = new Padding(0, 0, 0, 10)
        };

        txtName = Theme.MakeTextBox("Full name");
        txtEmail = Theme.MakeTextBox("member@example.com");
        txtPhone = Theme.MakeTextBox("0911000000");

        chkActive = new CheckBox
        {
            Text = "Active Member Account",
            Checked = true,
            AutoSize = true,
            Margin = new Padding(0, 4, 0, 8)
        };

        lblFormMsg = new Label
        {
            Text = "",
            AutoSize = true,
            MaximumSize = new Size(300, 0),
            Margin = new Padding(0, 4, 0, 8)
        };

        var btnGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 82,
            ColumnCount = 2,
            RowCount = 2
        };
        btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var btnAdd = Theme.MakeButton("Register", Theme.Primary, Color.White, 34);
        var btnUpdate = Theme.MakeButton("Update", Theme.Success, Color.White, 34);
        var btnDelete = Theme.MakeButton("Delete", Theme.Danger, Color.White, 34);
        var btnNew = Theme.MakeButton("Clear Form", Color.White, Theme.TextDark, 34);

        foreach (var b in new[] { btnAdd, btnUpdate, btnDelete, btnNew })
        {
            b.Dock = DockStyle.Fill;
            b.Margin = new Padding(3);
        }

        btnAdd.Click += (_, _) => SaveMember(isUpdate: false);
        btnUpdate.Click += (_, _) => SaveMember(isUpdate: true);
        btnDelete.Click += DeleteSelected;
        btnNew.Click += (_, _) => ClearForm();

        btnGrid.Controls.Add(btnAdd, 0, 0);
        btnGrid.Controls.Add(btnUpdate, 1, 0);
        btnGrid.Controls.Add(btnDelete, 0, 1);
        btnGrid.Controls.Add(btnNew, 1, 1);

        form.Controls.Add(heading);
        form.Controls.Add(Theme.MakeFieldLabel("Full Name *"));
        form.Controls.Add(txtName);
        form.Controls.Add(Theme.MakeFieldLabel("Email *"));
        form.Controls.Add(txtEmail);
        form.Controls.Add(Theme.MakeFieldLabel("Phone *"));
        form.Controls.Add(txtPhone);
        form.Controls.Add(chkActive);
        form.Controls.Add(lblFormMsg);
        form.Controls.Add(btnGrid);

        rightCard.Controls.Add(form);
        split.Controls.Add(rightCard, 1, 0);
        Controls.Add(split);

        libraryService.DataChanged += LoadGrid;
        Disposed += (_, _) => libraryService.DataChanged -= LoadGrid;
        LoadGrid();
    }

    private void LoadGrid()
    {
        isLoadingGrid = true;
        var text = txtSearch.Text.Trim();
        var filtered = libraryService.Members.Where(m =>
            text.Length == 0 ||
            m.Code.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            m.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            m.Email.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            m.Phone.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Name)
            .ToList();

        grid.Rows.Clear();
        foreach (var m in filtered)
        {
            int idx = grid.Rows.Add(m.Id, m.Code, m.Name, m.Email, m.Phone, m.ActiveLoans, m.IsActive ? "Active" : "Inactive");
            grid.Rows[idx].Cells["Status"].Style.ForeColor = m.IsActive ? Theme.Success : Theme.Danger;
        }
        grid.ClearSelection();
        grid.CurrentCell = null;
        isLoadingGrid = false;
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (isLoadingGrid || e.RowIndex < 0) return;
        int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["Id"].Value);
        var m = libraryService.Members.FirstOrDefault(x => x.Id == id);
        if (m is null) return;

        selectedMemberId = m.Id;
        txtName.Text = m.Name;
        txtEmail.Text = m.Email;
        txtPhone.Text = m.Phone;
        chkActive.Checked = m.IsActive;
        lblFormMsg.Text = "";
    }

    private void SaveMember(bool isUpdate)
    {
        if (isUpdate && !selectedMemberId.HasValue)
        {
            ShowMsg("Select a member to update.", true);
            return;
        }
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
        {
            ShowMsg("Name, Email, and Phone are required.", true);
            return;
        }

        var res = isUpdate
            ? libraryService.UpdateMember(selectedMemberId!.Value, txtName.Text, txtEmail.Text, txtPhone.Text, chkActive.Checked)
            : libraryService.AddMember(txtName.Text, txtEmail.Text, txtPhone.Text);

        ShowMsg(res.Message, !res.Ok);
        if (res.Ok && !isUpdate) ClearForm();
    }

    private void DeleteSelected(object? sender, EventArgs e)
    {
        if (!selectedMemberId.HasValue)
        {
            ShowMsg("Select a member to delete.", true);
            return;
        }
        if (MessageBox.Show("Delete the selected member?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        var res = libraryService.DeleteMember(selectedMemberId.Value);
        ShowMsg(res.Message, !res.Ok);
        if (res.Ok) ClearForm();
    }

    private void ClearForm()
    {
        selectedMemberId = null;
        txtName.Clear();
        txtEmail.Clear();
        txtPhone.Clear();
        chkActive.Checked = true;
        lblFormMsg.Text = "";
        grid.ClearSelection();
    }

    private void ShowMsg(string msg, bool isError)
    {
        lblFormMsg.ForeColor = isError ? Theme.Danger : Theme.Success;
        lblFormMsg.Text = msg;
    }
}
