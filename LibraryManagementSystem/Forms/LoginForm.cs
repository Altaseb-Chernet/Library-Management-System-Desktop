using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public partial class LoginForm : Form
{
    private readonly LibraryService libraryService;
    private readonly TextBox txtUsername;
    private readonly TextBox txtPassword;
    private readonly Label lblStatus;
    private readonly Button btnSignIn;

    public string UserRole => libraryService.CurrentUser?.Role ?? string.Empty;

    public LoginForm() : this(new LibraryService()) { }

    public LoginForm(LibraryService service)
    {
        libraryService = service;

        Text = "Library Management System - Sign In";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(480, 430);
        BackColor = Theme.Surface;
        Font = new Font("Segoe UI", 9.5f);

        var root = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Surface,
            Padding = new Padding(24)
        };

        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.CardBg,
            Padding = new Padding(26, 22, 26, 22)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 9
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Title
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Subtitle
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // User label
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // User box
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Pass label
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Pass box
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Show pass
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Status msg
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));  // Sign In button

        var lblTitle = new Label
        {
            Text = "Library Management System",
            Dock = DockStyle.Fill,
            AutoSize = true,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Theme.SidebarBg,
            Margin = new Padding(0, 0, 0, 2)
        };
        var lblSub = new Label
        {
            Text = "Staff Portal",
            Dock = DockStyle.Fill,
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Theme.TextMuted,
            Margin = new Padding(0, 0, 0, 14)
        };

        txtUsername = Theme.MakeTextBox("admin or librarian");
        txtPassword = Theme.MakeTextBox("Password");
        txtPassword.UseSystemPasswordChar = true;

        var chkShow = new CheckBox
        {
            Text = "Show password",
            AutoSize = true,
            ForeColor = Theme.TextMuted,
            Margin = new Padding(0, 2, 0, 6)
        };
        chkShow.CheckedChanged += (_, _) => txtPassword.UseSystemPasswordChar = !chkShow.Checked;

        lblStatus = new Label
        {
            Text = "",
            Dock = DockStyle.Fill,
            ForeColor = Theme.Danger,
            Font = new Font("Segoe UI", 8.5f),
            Margin = new Padding(0, 2, 0, 6)
        };

        btnSignIn = Theme.MakeButton("Sign In", Theme.Primary, Color.White, 40);
        btnSignIn.Dock = DockStyle.Fill;
        btnSignIn.Margin = new Padding(0);
        btnSignIn.Click += SignIn_Click;

        AcceptButton = btnSignIn;

        layout.Controls.Add(lblTitle, 0, 0);
        layout.Controls.Add(lblSub, 0, 1);
        layout.Controls.Add(Theme.MakeFieldLabel("Username"), 0, 2);
        layout.Controls.Add(txtUsername, 0, 3);
        layout.Controls.Add(Theme.MakeFieldLabel("Password"), 0, 4);
        layout.Controls.Add(txtPassword, 0, 5);
        layout.Controls.Add(chkShow, 0, 6);
        layout.Controls.Add(lblStatus, 0, 7);
        layout.Controls.Add(btnSignIn, 0, 8);

        card.Controls.Add(layout);
        root.Controls.Add(card);
        Controls.Add(root);
    }

    private void SignIn_Click(object? sender, EventArgs e)
    {
        lblStatus.Text = "Signing in...";
        lblStatus.ForeColor = Theme.TextMuted;
        btnSignIn.Enabled = false;
        Application.DoEvents();

        var res = libraryService.Login(txtUsername.Text, txtPassword.Text);
        btnSignIn.Enabled = true;

        if (!res.Ok)
        {
            lblStatus.ForeColor = Theme.Danger;
            lblStatus.Text = res.Message;
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
