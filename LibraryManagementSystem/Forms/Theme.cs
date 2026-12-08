using System.Reflection;

namespace LibraryManagementSystem.Forms;

public static class Theme
{
    public static readonly Color SidebarBg = Color.FromArgb(22, 42, 69);
    public static readonly Color SidebarHover = Color.FromArgb(34, 62, 100);
    public static readonly Color SidebarActive = Color.FromArgb(37, 99, 235);
    public static readonly Color Surface = Color.FromArgb(244, 246, 249);
    public static readonly Color CardBg = Color.White;
    public static readonly Color Border = Color.FromArgb(226, 232, 240);
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Warning = Color.FromArgb(217, 119, 6);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

    public static Button MakeButton(string text, Color backColor, Color foreColor, int height = 34)
    {
        var btn = new Button
        {
            Text = text,
            Height = height,
            FlatStyle = FlatStyle.Flat,
            BackColor = backColor,
            ForeColor = foreColor,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            AutoSize = false,
            Margin = new Padding(0, 0, 8, 0)
        };
        btn.FlatAppearance.BorderSize = backColor == Color.White ? 1 : 0;
        btn.FlatAppearance.BorderColor = Border;
        return btn;
    }

    public static TextBox MakeTextBox(string placeholder = "")
    {
        return new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10f),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = placeholder,
            Margin = new Padding(0, 2, 0, 8)
        };
    }

    public static Label MakeFieldLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        UseMnemonic = false,
        Font = new Font("Segoe UI", 9f, FontStyle.Bold),
        ForeColor = TextDark,
        Margin = new Padding(0, 4, 0, 2)
    };

    public static DataGridView MakeGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = CardBg,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Border,
            EnableHeadersVisualStyles = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Font = new Font("Segoe UI", 9.5f)
        };

        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextDark;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

        grid.RowTemplate.Height = 34;
        grid.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
        grid.DefaultCellStyle.ForeColor = TextDark;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = TextDark;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);

        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            grid,
            new object[] { true });

        return grid;
    }

    public static Panel MakeCard(string title, out Label valueLabel, Color accentColor)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CardBg,
            Padding = new Padding(14, 10, 14, 10),
            Margin = new Padding(6)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            using var accent = new SolidBrush(accentColor);
            e.Graphics.FillRectangle(accent, 0, 0, 4, card.Height);
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var titleLbl = new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            AutoSize = true,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = TextMuted,
            Margin = new Padding(0, 0, 0, 2)
        };

        valueLabel = new Label
        {
            Text = "0",
            Dock = DockStyle.Fill,
            AutoSize = true,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = TextDark,
            TextAlign = ContentAlignment.MiddleLeft
        };

        layout.Controls.Add(titleLbl, 0, 0);
        layout.Controls.Add(valueLabel, 0, 1);
        card.Controls.Add(layout);
        return card;
    }

    public static Panel MakeCardContainer(string heading, Control body)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CardBg,
            Padding = new Padding(14),
            Margin = new Padding(6)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var lbl = new Label
        {
            Text = heading,
            Dock = DockStyle.Top,
            Height = 28,
            UseMnemonic = false,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = TextDark
        };

        body.Dock = DockStyle.Fill;
        card.Controls.Add(body);
        card.Controls.Add(lbl);
        return card;
    }
}
