using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public partial class MainForm : Form
{
    private LibraryService libraryService;
    private List<Button> navButtons = new();
    private Form? currentPage;

    public bool LoggedOut { get; private set; }

    public MainForm() : this(new LibraryService()) { }

    public MainForm(LibraryService service)
    {
        libraryService = service;
        InitializeComponent();

        // Apply theme colors
        BackColor = Theme.Surface;
        Font = new Font("Segoe UI", 9.5f);
        sidebar.BackColor = Theme.SidebarBg;
        navPanel.BackColor = Theme.SidebarBg;
        header.BackColor = Color.White;
        statusStrip.BackColor = Color.White;
        contentHost.BackColor = Theme.Surface;
        brand.ForeColor = Color.White;
        lblPageTitle.ForeColor = Theme.TextDark;

        // Set user badge text
        var user = libraryService.CurrentUser;
        lblUserBadge.Text = user is null ? "Staff" : $"{user.FullName}  ({user.Role})";
        lblUserBadge.ForeColor = Theme.Primary;

        // Apply button styling
        btnRefresh.BackColor = Theme.SidebarHover;
        btnRefresh.ForeColor = Color.White;
        btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(79, 90, 102);

        btnLogout.BackColor = Color.FromArgb(153, 27, 27);
        btnLogout.ForeColor = Color.White;
        btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(127, 29, 29);

        // Wire header border
        header.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
        };

        // Wire event handlers
        btnRefresh.Click += (_, _) =>
        {
            libraryService.SyncAll();
            statusLabel.Text = $"Updated at {DateTime.Now:HH:mm:ss}";
        };

        btnLogout.Click += (_, _) =>
        {
            libraryService.Logout();
            LoggedOut = true;
            Close();
        };

        libraryService.StatusMessage += msg => statusLabel.Text = $"{msg}  ({DateTime.Now:HH:mm:ss})";

        // ---- Navigation Pages - Setup after InitializeComponent
        var currentUser = libraryService.CurrentUser;
        AddNav(navPanel, "  Home", () => new HomeForm(libraryService), "Dashboard Overview", isDefault: true);
        AddNav(navPanel, "  Books", () => new BooksForm(libraryService), "Book Catalogue");
        AddNav(navPanel, "  Members", () => new MembersForm(libraryService), "Library Members");
        AddNav(navPanel, "  Issue / Return", () => new IssueReturnForm(libraryService), "Issue, Return, Renew & Fines");
        AddNav(navPanel, "  Reservations", () => new ReservationsForm(libraryService), "Web Reservations");
        AddNav(navPanel, "  Reports", () => new ReportsForm(libraryService), "Reports & Analytics");

        if (currentUser?.Role.Equals("Administrator", StringComparison.OrdinalIgnoreCase) == true)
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
