namespace LibraryManagementSystem.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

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
        components = new System.ComponentModel.Container();
        this.sidebar = new System.Windows.Forms.Panel();
        this.bottomPanel = new System.Windows.Forms.TableLayoutPanel();
        this.btnRefresh = new System.Windows.Forms.Button();
        this.btnLogout = new System.Windows.Forms.Button();
        this.brand = new System.Windows.Forms.Label();
        this.navPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.header = new System.Windows.Forms.Panel();
        this.lblUserBadge = new System.Windows.Forms.Label();
        this.lblPageTitle = new System.Windows.Forms.Label();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
        this.contentHost = new System.Windows.Forms.Panel();

        this.sidebar.SuspendLayout();
        this.bottomPanel.SuspendLayout();
        this.header.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();

        // sidebar
        this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
        this.sidebar.Controls.Add(this.navPanel);
        this.sidebar.Controls.Add(this.bottomPanel);
        this.sidebar.Controls.Add(this.brand);
        this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
        this.sidebar.Padding = new System.Windows.Forms.Padding(12, 16, 12, 14);
        this.sidebar.Size = new System.Drawing.Size(220, 745);
        this.sidebar.TabIndex = 0;

        // bottomPanel
        this.bottomPanel.ColumnCount = 1;
        this.bottomPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.bottomPanel.Controls.Add(this.btnRefresh, 0, 0);
        this.bottomPanel.Controls.Add(this.btnLogout, 0, 1);
        this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.bottomPanel.Height = 84;
        this.bottomPanel.RowCount = 2;
        this.bottomPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.bottomPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.bottomPanel.Size = new System.Drawing.Size(196, 84);
        this.bottomPanel.TabIndex = 2;

        // btnRefresh
        this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
        this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnRefresh.FlatAppearance.BorderSize = 0;
        this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRefresh.ForeColor = System.Drawing.Color.White;
        this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
        this.btnRefresh.Size = new System.Drawing.Size(196, 36);
        this.btnRefresh.TabIndex = 0;
        this.btnRefresh.Text = "Refresh";
        this.btnRefresh.UseVisualStyleBackColor = false;

        // btnLogout
        this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
        this.btnLogout.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnLogout.FlatAppearance.BorderSize = 0;
        this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLogout.ForeColor = System.Drawing.Color.White;
        this.btnLogout.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
        this.btnLogout.Size = new System.Drawing.Size(196, 36);
        this.btnLogout.TabIndex = 1;
        this.btnLogout.Text = "Sign Out";
        this.btnLogout.UseVisualStyleBackColor = false;

        // brand
        this.brand.Dock = System.Windows.Forms.DockStyle.Top;
        this.brand.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.brand.ForeColor = System.Drawing.Color.White;
        this.brand.Height = 44;
        this.brand.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.brand.Size = new System.Drawing.Size(196, 44);
        this.brand.TabIndex = 1;
        this.brand.Text = "Library Desk";
        this.brand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // navPanel
        this.navPanel.AutoScroll = true;
        this.navPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
        this.navPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.navPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.navPanel.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
        this.navPanel.Size = new System.Drawing.Size(196, 561);
        this.navPanel.TabIndex = 0;
        this.navPanel.WrapContents = false;

        // header
        this.header.BackColor = System.Drawing.Color.White;
        this.header.Controls.Add(this.lblUserBadge);
        this.header.Controls.Add(this.lblPageTitle);
        this.header.Dock = System.Windows.Forms.DockStyle.Top;
        this.header.Height = 56;
        this.header.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
        this.header.Size = new System.Drawing.Size(1060, 56);
        this.header.TabIndex = 1;

        // lblUserBadge
        this.lblUserBadge.AutoSize = false;
        this.lblUserBadge.Dock = System.Windows.Forms.DockStyle.Right;
        this.lblUserBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblUserBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
        this.lblUserBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblUserBadge.Width = 360;
        this.lblUserBadge.TabIndex = 1;
        this.lblUserBadge.Text = "Staff";
        this.lblUserBadge.UseMnemonic = false;

        // lblPageTitle
        this.lblPageTitle.AutoSize = false;
        this.lblPageTitle.Dock = System.Windows.Forms.DockStyle.Left;
        this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
        this.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblPageTitle.Width = 420;
        this.lblPageTitle.TabIndex = 0;
        this.lblPageTitle.Text = "Dashboard";
        this.lblPageTitle.UseMnemonic = false;

        // statusStrip
        this.statusStrip.BackColor = System.Drawing.Color.White;
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.statusLabel });
        this.statusStrip.Size = new System.Drawing.Size(1060, 22);
        this.statusStrip.TabIndex = 2;

        // statusLabel
        this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
        this.statusLabel.Name = "statusLabel";
        this.statusLabel.Size = new System.Drawing.Size(1045, 17);
        this.statusLabel.Spring = true;
        this.statusLabel.Text = "Library Management System";
        this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // contentHost
        this.contentHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
        this.contentHost.Dock = System.Windows.Forms.DockStyle.Fill;
        this.contentHost.Padding = new System.Windows.Forms.Padding(14);
        this.contentHost.Size = new System.Drawing.Size(1060, 667);
        this.contentHost.TabIndex = 3;

        // MainForm
        this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1280, 800);
        this.Controls.Add(this.contentHost);
        this.Controls.Add(this.statusStrip);
        this.Controls.Add(this.header);
        this.Controls.Add(this.sidebar);
        this.MinimumSize = new System.Drawing.Size(1024, 680);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Library Management System";
        this.WindowState = System.Windows.Forms.FormWindowState.Normal;

        this.sidebar.ResumeLayout(false);
        this.bottomPanel.ResumeLayout(false);
        this.header.ResumeLayout(false);
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Panel sidebar;
    private System.Windows.Forms.TableLayoutPanel bottomPanel;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Button btnLogout;
    private System.Windows.Forms.Label brand;
    private System.Windows.Forms.FlowLayoutPanel navPanel;
    private System.Windows.Forms.Panel header;
    private System.Windows.Forms.Label lblUserBadge;
    private System.Windows.Forms.Label lblPageTitle;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    private System.Windows.Forms.Panel contentHost;
}
