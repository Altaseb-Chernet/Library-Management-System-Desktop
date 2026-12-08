using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Forms;

public partial class BooksForm : Form
{
    private readonly LibraryService libraryService;
    private readonly TextBox txtSearch;
    private readonly ComboBox cmbCategory;
    private readonly DataGridView grid;
    private readonly TextBox txtTitle;
    private readonly TextBox txtAuthor;
    private readonly TextBox txtIsbn;
    private readonly ComboBox cmbEditCategory;
    private readonly NumericUpDown numCopies;
    private readonly Label lblFormMsg;
    private int? selectedBookId;
    private bool isLoadingGrid;

    public BooksForm() : this(new LibraryService()) { }

    public BooksForm(LibraryService service)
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

        // ---- Left: Search Bar + Books Grid --------------------------------
        var leftCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.CardBg,
            Padding = new Padding(14),
            Margin = new Padding(0, 0, 8, 0)
        };

        var searchBar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 42,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(0, 0, 0, 8)
        };
        searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        searchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));

        txtSearch = new TextBox
        {
            Dock = DockStyle.Fill,
            PlaceholderText = "Search by title, author, or ISBN...",
            Font = new Font("Segoe UI", 10f),
            Margin = new Padding(0, 0, 8, 0)
        };
        txtSearch.TextChanged += (_, _) => LoadGrid();

        cmbCategory = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5f),
            Margin = new Padding(0, 0, 8, 0)
        };
        cmbCategory.SelectedIndexChanged += (_, _) => LoadGrid();

        var btnClearFilter = Theme.MakeButton("Reset", Color.White, Theme.TextDark, 30);
        btnClearFilter.Dock = DockStyle.Fill;
        btnClearFilter.Margin = new Padding(0);
        btnClearFilter.Click += (_, _) =>
        {
            txtSearch.Clear();
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        };

        searchBar.Controls.Add(txtSearch, 0, 0);
        searchBar.Controls.Add(cmbCategory, 1, 0);
        searchBar.Controls.Add(btnClearFilter, 2, 0);

        grid = Theme.MakeGrid();
        grid.Columns.Add("Id", "ID");
        grid.Columns["Id"]!.FillWeight = 35;
        grid.Columns.Add("Title", "Title");
        grid.Columns["Title"]!.FillWeight = 140;
        grid.Columns.Add("Author", "Author");
        grid.Columns["Author"]!.FillWeight = 100;
        grid.Columns.Add("Isbn", "ISBN");
        grid.Columns["Isbn"]!.FillWeight = 85;
        grid.Columns.Add("Category", "Category");
        grid.Columns["Category"]!.FillWeight = 80;
        grid.Columns.Add("Copies", "Avail / Total");
        grid.Columns["Copies"]!.FillWeight = 65;
        grid.CellClick += Grid_CellClick;

        leftCard.Controls.Add(grid);
        leftCard.Controls.Add(searchBar);
        split.Controls.Add(leftCard, 0, 0);

        // ---- Right: Clean Entry Form (TableLayoutPanel, zero overlap) -----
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
            Text = "Book Details",
            AutoSize = true,
            Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
            ForeColor = Theme.TextDark,
            Margin = new Padding(0, 0, 0, 10)
        };

        txtTitle = Theme.MakeTextBox("e.g. Clean Code");
        txtAuthor = Theme.MakeTextBox("e.g. Robert C. Martin");
        txtIsbn = Theme.MakeTextBox("e.g. 9780132350884");
        cmbEditCategory = new ComboBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10f),
            Margin = new Padding(0, 2, 0, 8)
        };
        cmbEditCategory.Items.AddRange(new object[] { "Computer Science", "Literature", "Science", "History", "Mathematics", "Engineering" });

        numCopies = new NumericUpDown
        {
            Dock = DockStyle.Fill,
            Minimum = 1,
            Maximum = 500,
            Value = 1,
            Font = new Font("Segoe UI", 10f),
            Margin = new Padding(0, 2, 0, 10)
        };

        lblFormMsg = new Label
        {
            Text = "",
            AutoSize = true,
            MaximumSize = new Size(300, 0),
            ForeColor = Theme.Danger,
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

        var btnAdd = Theme.MakeButton("Add Book", Theme.Primary, Color.White, 34);
        var btnUpdate = Theme.MakeButton("Update", Theme.Success, Color.White, 34);
        var btnDelete = Theme.MakeButton("Delete", Theme.Danger, Color.White, 34);
        var btnNew = Theme.MakeButton("Clear Form", Color.White, Theme.TextDark, 34);

        foreach (var b in new[] { btnAdd, btnUpdate, btnDelete, btnNew })
        {
            b.Dock = DockStyle.Fill;
            b.Margin = new Padding(3);
        }

        btnAdd.Click += (_, _) => SaveBook(isUpdate: false);
        btnUpdate.Click += (_, _) => SaveBook(isUpdate: true);
        btnDelete.Click += DeleteSelected;
        btnNew.Click += (_, _) => ClearForm();

        btnGrid.Controls.Add(btnAdd, 0, 0);
        btnGrid.Controls.Add(btnUpdate, 1, 0);
        btnGrid.Controls.Add(btnDelete, 0, 1);
        btnGrid.Controls.Add(btnNew, 1, 1);

        form.Controls.Add(heading);
        form.Controls.Add(Theme.MakeFieldLabel("Title *"));
        form.Controls.Add(txtTitle);
        form.Controls.Add(Theme.MakeFieldLabel("Author *"));
        form.Controls.Add(txtAuthor);
        form.Controls.Add(Theme.MakeFieldLabel("ISBN *"));
        form.Controls.Add(txtIsbn);
        form.Controls.Add(Theme.MakeFieldLabel("Category *"));
        form.Controls.Add(cmbEditCategory);
        form.Controls.Add(Theme.MakeFieldLabel("Total Copies *"));
        form.Controls.Add(numCopies);
        form.Controls.Add(lblFormMsg);
        form.Controls.Add(btnGrid);

        rightCard.Controls.Add(form);
        split.Controls.Add(rightCard, 1, 0);
        Controls.Add(split);

        libraryService.DataChanged += RefreshAll;
        Disposed += (_, _) => libraryService.DataChanged -= RefreshAll;
        RefreshAll();
    }

    private void RefreshAll()
    {
        var currentCat = cmbCategory.SelectedItem as string;
        cmbCategory.Items.Clear();
        cmbCategory.Items.Add("All Categories");
        foreach (var c in libraryService.Categories())
            cmbCategory.Items.Add(c);
        cmbCategory.SelectedIndex = currentCat != null && cmbCategory.Items.Contains(currentCat)
            ? cmbCategory.Items.IndexOf(currentCat)
            : 0;

        LoadGrid();
    }

    private void LoadGrid()
    {
        isLoadingGrid = true;
        var text = txtSearch.Text.Trim();
        var cat = cmbCategory.SelectedIndex > 0 ? cmbCategory.SelectedItem as string : null;

        var filtered = libraryService.Books.Where(b =>
            (cat is null || b.Category == cat) &&
            (text.Length == 0 ||
             b.Title.Contains(text, StringComparison.OrdinalIgnoreCase) ||
             b.Author.Contains(text, StringComparison.OrdinalIgnoreCase) ||
             b.Isbn.Contains(text, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(b => b.Title)
            .ToList();

        grid.Rows.Clear();
        foreach (var b in filtered)
        {
            int idx = grid.Rows.Add(b.Id, b.Title, b.Author, b.Isbn, b.Category, $"{b.AvailableCopies} / {b.TotalCopies}");
            grid.Rows[idx].Cells["Copies"].Style.ForeColor = b.AvailableCopies == 0 ? Theme.Danger : Theme.Success;
        }
        grid.ClearSelection();
        grid.CurrentCell = null;
        isLoadingGrid = false;
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (isLoadingGrid || e.RowIndex < 0) return;
        int id = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["Id"].Value);
        var b = libraryService.Books.FirstOrDefault(x => x.Id == id);
        if (b is null) return;

        selectedBookId = b.Id;
        txtTitle.Text = b.Title;
        txtAuthor.Text = b.Author;
        txtIsbn.Text = b.Isbn;
        cmbEditCategory.Text = b.Category;
        numCopies.Value = Math.Max(1, b.TotalCopies);
        lblFormMsg.Text = "";
    }

    private void SaveBook(bool isUpdate)
    {
        if (isUpdate && !selectedBookId.HasValue)
        {
            ShowMsg("Select a book from the list to update.", isError: true);
            return;
        }
        if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text) ||
            string.IsNullOrWhiteSpace(txtIsbn.Text) || string.IsNullOrWhiteSpace(cmbEditCategory.Text))
        {
            ShowMsg("Title, Author, ISBN, and Category are required.", isError: true);
            return;
        }

        var res = isUpdate
            ? libraryService.UpdateBook(selectedBookId!.Value, txtTitle.Text, txtAuthor.Text, txtIsbn.Text, cmbEditCategory.Text, (int)numCopies.Value)
            : libraryService.AddBook(txtTitle.Text, txtAuthor.Text, txtIsbn.Text, cmbEditCategory.Text, (int)numCopies.Value);

        ShowMsg(res.Message, !res.Ok);
        if (res.Ok && !isUpdate) ClearForm();
    }

    private void DeleteSelected(object? sender, EventArgs e)
    {
        if (!selectedBookId.HasValue)
        {
            ShowMsg("Select a book to delete.", isError: true);
            return;
        }
        if (MessageBox.Show("Delete the selected book?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        var res = libraryService.DeleteBook(selectedBookId.Value);
        ShowMsg(res.Message, !res.Ok);
        if (res.Ok) ClearForm();
    }

    private void ClearForm()
    {
        selectedBookId = null;
        txtTitle.Clear();
        txtAuthor.Clear();
        txtIsbn.Clear();
        cmbEditCategory.Text = "";
        numCopies.Value = 1;
        lblFormMsg.Text = "";
        grid.ClearSelection();
    }

    private void ShowMsg(string msg, bool isError)
    {
        lblFormMsg.ForeColor = isError ? Theme.Danger : Theme.Success;
        lblFormMsg.Text = msg;
    }
}
