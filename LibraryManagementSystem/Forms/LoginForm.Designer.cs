using System.ComponentModel;

namespace LibraryManagementSystem.Forms;

partial class LoginForm
{
    private IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        this.root = new Panel();
        this.card = new Panel();
        this.layout = new TableLayoutPanel();
        this.lblTitle = new Label();
        this.lblSub = new Label();
        this.lblUserLabel = new Label();
        this.txtUsername = new TextBox();
        this.lblPassLabel = new Label();
        this.txtPassword = new TextBox();
        this.chkShow = new CheckBox();
        this.lblStatus = new Label();
        this.btnSignIn = new Button();

        this.root.SuspendLayout();
        this.card.SuspendLayout();
        this.layout.SuspendLayout();
        this.SuspendLayout();

        // root
        this.root.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
        this.root.Controls.Add(this.card);
        this.root.Dock = System.Windows.Forms.DockStyle.Fill;
        this.root.Padding = new System.Windows.Forms.Padding(24);
        this.root.Size = new System.Drawing.Size(560, 500);

        // card
        this.card.BackColor = System.Drawing.Color.White;
        this.card.Controls.Add(this.layout);
        this.card.Dock = System.Windows.Forms.DockStyle.Fill;
        this.card.Padding = new System.Windows.Forms.Padding(26, 22, 26, 22);

        // layout
        this.layout.ColumnCount = 1;
        this.layout.ColumnStyles.Add(new ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.layout.Controls.Add(this.lblTitle, 0, 0);
        this.layout.Controls.Add(this.lblSub, 0, 1);
        this.layout.Controls.Add(this.lblUserLabel, 0, 2);
        this.layout.Controls.Add(this.txtUsername, 0, 3);
        this.layout.Controls.Add(this.lblPassLabel, 0, 4);
        this.layout.Controls.Add(this.txtPassword, 0, 5);
        this.layout.Controls.Add(this.chkShow, 0, 6);
        this.layout.Controls.Add(this.lblStatus, 0, 7);
        this.layout.Controls.Add(this.btnSignIn, 0, 8);
        this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
        this.layout.RowCount = 9;
        this.layout.RowStyles.Add(new RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.layout.RowStyles.Add(new RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.layout.RowStyles.Add(new RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.layout.RowStyles.Add(new RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.layout.RowStyles.Add(new RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.layout.RowStyles.Add(new RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.layout.RowStyles.Add(new RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.layout.RowStyles.Add(new RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.layout.RowStyles.Add(new RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));

        // lblTitle
        this.lblTitle.AutoSize = true;
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
        this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
        this.lblTitle.Text = "Library Management System";

        // lblSub
        this.lblSub.AutoSize = true;
        this.lblSub.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
        this.lblSub.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
        this.lblSub.Text = "Staff Portal";

        // lblUserLabel
        this.lblUserLabel.AutoSize = true;
        this.lblUserLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblUserLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
        this.lblUserLabel.Text = "Username";

        // txtUsername
        this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
        this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
        this.txtUsername.Margin = new System.Windows.Forms.Padding(0, 4, 0, 10);
        this.txtUsername.PlaceholderText = "admin or librarian";
        this.txtUsername.Size = new System.Drawing.Size(508, 27);
        this.txtUsername.TabIndex = 3;

        // lblPassLabel
        this.lblPassLabel.AutoSize = true;
        this.lblPassLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblPassLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
        this.lblPassLabel.Text = "Password";

        // txtPassword
        this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
        this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
        this.txtPassword.Margin = new System.Windows.Forms.Padding(0, 4, 0, 10);
        this.txtPassword.PlaceholderText = "Password";
        this.txtPassword.Size = new System.Drawing.Size(508, 27);
        this.txtPassword.TabIndex = 5;
        this.txtPassword.UseSystemPasswordChar = true;

        // chkShow
        this.chkShow.AutoSize = true;
        this.chkShow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
        this.chkShow.Margin = new System.Windows.Forms.Padding(0, 2, 0, 6);
        this.chkShow.Text = "Show password";
        this.chkShow.TabIndex = 6;

        // lblStatus
        this.lblStatus.AutoSize = false;
        this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
        this.lblStatus.Margin = new System.Windows.Forms.Padding(0, 2, 0, 6);
        this.lblStatus.Text = "";
        this.lblStatus.TabIndex = 7;

        // btnSignIn
        this.btnSignIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
        this.btnSignIn.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnSignIn.FlatAppearance.BorderSize = 0;
        this.btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSignIn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnSignIn.ForeColor = System.Drawing.Color.White;
        this.btnSignIn.Margin = new System.Windows.Forms.Padding(0);
        this.btnSignIn.Size = new System.Drawing.Size(508, 42);
        this.btnSignIn.TabIndex = 8;
        this.btnSignIn.Text = "Sign In";
        this.btnSignIn.UseVisualStyleBackColor = false;

        // LoginForm
        this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(560, 500);
        this.Controls.Add(this.root);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "LoginForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Library Management System - Sign In";

        this.root.ResumeLayout(false);
        this.card.ResumeLayout(false);
        this.layout.ResumeLayout(false);
        this.layout.PerformLayout();
        this.ResumeLayout(false);
    }

    private Panel root;
    private Panel card;
    private TableLayoutPanel layout;
    private Label lblTitle;
    private Label lblSub;
    private Label lblUserLabel;
    private TextBox txtUsername;
    private Label lblPassLabel;
    private TextBox txtPassword;
    private CheckBox chkShow;
    private Label lblStatus;
    private Button btnSignIn;
}
