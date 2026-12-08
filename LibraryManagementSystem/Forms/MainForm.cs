using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public partial class MainForm : Form
{
    private readonly LibraryService libraryService;
    private readonly Panel contentHost;
    private readonly Label lblPageTitle;
    private readonly Label lblUserBadge;
    private readonly ToolStripStatusLabel statusLabel;
    private readonly List<Button> navButtons = new();
    private Form? currentPage;

    public bool LoggedOut { get; private set; }

    public MainForm() : this(new LibraryService()) { }

    public MainForm(LibraryService service)
    {
        libraryService = service;

        Text = "Library Management System";
        MinimumSize = new Size(1024, 680);
        Size = new Size(1280, 800);
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Surface;
        Font = new Font("Segoe UI", 9.5f);

        // ---- Left Sidebar -------------------------------------------------
        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 220,
            BackColor = Theme.SidebarBg,
            Padding = new Padding(12, 16, 12, 14)
        };

        var brand = new Label
        {
            Text = "Library Desk",
            Dock = DockStyle.Top,
            Height = 44,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0)
        };

        var navPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(0, 12, 0, 0)
        };

        var bottomPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 84,
            RowCount = 2,
            ColumnCount = 1
        };
        bottomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        bottomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var btnRefresh = Theme.MakeButton("Refresh", Theme.SidebarHover, Color.White, 36);
        btnRefresh.Dock = DockStyle.Fill;
        btnRefresh.Margin = new Padding(0, 2, 0, 4);
        btnRefresh.Click += (_, _) =>
        {
            libraryService.SyncAll();
            statusLabel!.Text = $"Updated at {DateTime.Now:HH:mm:ss}";
        };

        var btnLogout = Theme.MakeButton("Sign Out", Color.FromArgb(153, 27, 27), Color.White, 36);
        btnLogout.Dock = DockStyle.Fill;
        btnLogout.Margin = new Padding(0, 2, 0, 0);
        btnLogout.Click += (_, _) =>
        {
            libraryService.Logout();
            LoggedOut = true;
            Close();
        };

        bottomPanel.Controls.Add(btnRefresh, 0, 0);
        bottomPanel.Controls.Add(btnLogout, 0, 1);

        sidebar.Controls.Add(navPanel);
        sidebar.Controls.Add(bottomPanel);
        sidebar.Controls.Add(brand);

        // ---- Top Header ---------------------------------------------------
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.White,
            Padding = new Padding(20, 0, 20, 0)
        };
        header.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
        };

        lblPageTitle = new Label
        {
            Text = "Dashboard",
            Dock = DockStyle.Left,
            AutoSize = false,
            Width = 420,
            UseMnemonic = false,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Theme.TextDark,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var user = libraryService.CurrentUser;
        lblUserBadge = new Label
        {
            Text = user is null ? "Staff" : $"{user.FullName}  ({user.Role})",
            Dock = DockStyle.Right,
            AutoSize = false,
            Width = 360,
            UseMnemonic = false,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Theme.Primary,
            TextAlign = ContentAlignment.MiddleRight
        };

        header.Controls.Add(lblUserBadge);
        header.Controls.Add(lblPageTitle);

        // ---- Status Bar ---------------------------------------------------
        var statusStrip = new StatusStrip { BackColor = Color.White };
        statusLabel = new ToolStripStatusLabel("Library Management System")
        {
            ForeColor = Theme.TextMuted
        };
        statusStrip.Items.Add(statusLabel);

        libraryService.StatusMessage += msg => statusLabel.Text = $"{msg}  ({DateTime.Now:HH:mm:ss})";

        // ---- Content Host -------------------------------------------------
        contentHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Surface,
            Padding = new Padding(14)
        };

        Controls.Add(contentHost);
        Controls.Add(header);
        Controls.Add(statusStrip);
        Controls.Add(sidebar);

        // ---- Navigation Pages ---------------------------------------------
        AddNav(navPanel, "  Home", () => new HomeForm(libraryService), "Dashboard Overview", isDefault: true);
        AddNav(navPanel, "  Books", () => new BooksForm(libraryService), "Book Catalogue");
        AddNav(navPanel, "  Members", () => new MembersForm(libraryService), "Library Members");
        AddNav(navPanel, "  Issue / Return", () => new IssueReturnForm(libraryService), "Issue, Return, Renew & Fines");
        AddNav(navPanel, "  Reservations", () => new ReservationsForm(libraryService), "Web Reservations");
        AddNav(navPanel, "  Reports", () => new ReportsForm(libraryService), "Reports & Analytics");

        if (user?.Role.Equals("Administrator", StringComparison.OrdinalIgnoreCase) == true)
            AddNav(navPanel, "  Staff & Rules", () => new StaffForm(libraryService), "Users, Roles & Library Rules");
    }

    private void AddNav(FlowLayoutPanel navPanel, string label, Func<Form> factory, string pageTitle, bool isDefault = false)
    {
        var btn = new Button
        {
            Text = label,
            Width = 192,
            Height = 40,
            FlatStyle = FlatStyle.Flat,
            UseMnemonic = false,
            BackColor = Theme.SidebarBg,
            ForeColor = Color.FromArgb(226, 232, 240),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 4)
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
        btn.Click += (_, _) => ActivateNav(btn, factory(), pageTitle);

        navButtons.Add(btn);
        navPanel.Controls.Add(btn);

        if (isDefault)
            ActivateNav(btn, factory(), pageTitle);
    }

    private void ActivateNav(Button activeBtn, Form page, string pageTitle)
    {
        foreach (var b in navButtons)
            b.BackColor = b == activeBtn ? Theme.SidebarActive : Theme.SidebarBg;

        lblPageTitle.Text = pageTitle;

        if (currentPage is not null)
        {
            contentHost.Controls.Remove(currentPage);
            currentPage.Dispose();
        }

        currentPage = page;
        page.TopLevel = false;
        page.FormBorderStyle = FormBorderStyle.None;
        page.Dock = DockStyle.Fill;
        contentHost.Controls.Add(page);
        page.Show();
    }
}
