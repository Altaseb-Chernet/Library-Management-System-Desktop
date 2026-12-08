using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public class ReservationsForm : Form
{
    private readonly LibraryService libraryService;
    private readonly ComboBox cmbStatus;
    private readonly DataGridView grid;

    public ReservationsForm(LibraryService service)
    {
        libraryService = service;
        BackColor = Theme.Surface;
        Font = new Font("Segoe UI", 9.5f);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var bar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.CardBg,
            Padding = new Padding(14, 8, 14, 8),
            Margin = new Padding(0, 0, 0, 8),
            ColumnCount = 3,
            RowCount = 1
        };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var lbl = new Label { Text = "Status:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };

        cmbStatus = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 14, 2) };
        cmbStatus.Items.AddRange(new object[] { "All", "Pending", "Fulfilled", "Cancelled" });
        cmbStatus.SelectedIndex = 0;
        cmbStatus.SelectedIndexChanged += (_, _) => LoadGrid();

        var btnCancel = Theme.MakeButton("Cancel Selected Reservation", Theme.Danger, Color.White, 32);
        btnCancel.Width = 220;
        btnCancel.Dock = DockStyle.Right;
        btnCancel.Click += Cancel_Click;

        bar.Controls.Add(lbl, 0, 0);
        bar.Controls.Add(cmbStatus, 1, 0);
        bar.Controls.Add(btnCancel, 2, 0);

        grid = Theme.MakeGrid();
        grid.Columns.Add("Id", "ID");
        grid.Columns["Id"]!.FillWeight = 40;
        grid.Columns.Add("Book", "Book Title");
        grid.Columns["Book"]!.FillWeight = 150;
        grid.Columns.Add("Member", "Member");
        grid.Columns["Member"]!.FillWeight = 120;
        grid.Columns.Add("ReservedAt", "Reserved At");
        grid.Columns["ReservedAt"]!.FillWeight = 90;
        grid.Columns.Add("ExpiresAt", "Expires At");
        grid.Columns["ExpiresAt"]!.FillWeight = 90;
        grid.Columns.Add("Status", "Status");
        grid.Columns["Status"]!.FillWeight = 70;

        root.Controls.Add(bar, 0, 0);
        root.Controls.Add(Theme.MakeCardContainer("Web Reservations", grid), 0, 1);
        Controls.Add(root);

        libraryService.DataChanged += LoadGrid;
        Disposed += (_, _) => libraryService.DataChanged -= LoadGrid;
        LoadGrid();
    }

    private void LoadGrid()
    {
        var filter = cmbStatus.SelectedItem as string ?? "All";
        var list = libraryService.Reservations.Where(r => filter == "All" || r.Status == filter).ToList();

        grid.Rows.Clear();
        foreach (var r in list)
        {
            int idx = grid.Rows.Add(
                r.Id,
                r.BookTitle,
                r.MemberName,
                r.ReservedAt.ToLocalTime().ToString("dd MMM yyyy HH:mm"),
                r.ExpiresAt?.ToLocalTime().ToString("dd MMM yyyy") ?? "-",
                r.Status);

            grid.Rows[idx].Cells["Status"].Style.ForeColor = r.Status switch
            {
                "Pending" => Theme.Warning,
                "Fulfilled" => Theme.Success,
                _ => Theme.TextMuted
            };
        }
    }

    private void Cancel_Click(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Select a reservation row first.");
            return;
        }
        int id = Convert.ToInt32(grid.SelectedRows[0].Cells["Id"].Value);
        var res = libraryService.CancelReservation(id);
        MessageBox.Show(res.Message, "Reservations", MessageBoxButtons.OK,
            res.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }
}
