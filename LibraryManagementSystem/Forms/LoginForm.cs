using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public partial class LoginForm : Form
{
    private readonly LibraryService libraryService;

    public string UserRole => libraryService.CurrentUser?.Role ?? string.Empty;

    public LoginForm() : this(new LibraryService()) { }

    public LoginForm(LibraryService service)
    {
        libraryService = service;
        InitializeComponent();

        // Apply theme
        BackColor = Theme.Surface;
        Font = new Font("Segoe UI", 9.5f);
        root.BackColor = Theme.Surface;
        card.BackColor = Theme.CardBg;
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        // Apply styling from Theme helpers
        lblTitle.ForeColor = Theme.SidebarBg;
        lblUserLabel.Text = "Username";
        lblUserLabel.ForeColor = Theme.TextDark;
        lblPassLabel.Text = "Password";
        lblPassLabel.ForeColor = Theme.TextDark;

        // Apply text box styling
        txtUsername.BackColor = Color.FromArgb(243, 244, 246);
        txtUsername.ForeColor = Theme.TextDark;
        txtUsername.BorderStyle = BorderStyle.FixedSingle;

        txtPassword.BackColor = Color.FromArgb(243, 244, 246);
        txtPassword.ForeColor = Theme.TextDark;
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.UseSystemPasswordChar = true;

        // Show password checkbox
        chkShow.ForeColor = Theme.TextMuted;
        chkShow.CheckedChanged += (_, _) => txtPassword.UseSystemPasswordChar = !chkShow.Checked;

        // Status label styling
        lblStatus.ForeColor = Theme.Danger;

        // Sign in button styling
        btnSignIn.BackColor = Theme.Primary;
        btnSignIn.ForeColor = Color.White;
        btnSignIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
        btnSignIn.Click += SignIn_Click;

        AcceptButton = btnSignIn;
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
