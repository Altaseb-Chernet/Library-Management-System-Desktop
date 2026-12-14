# UI Controls and Properties Guide

This guide explains the Windows Forms controls, responsive layout patterns, and shared `Theme` helpers used in the **Library Management System** Desktop Application (`LibraryManagementSystem/`).

All screens are built **programmatically in C#** (no fixed-pixel `.Designer.cs` coordinates), ensuring zero overlapping controls at both default (`1280×800`) and maximized/fullscreen window sizes.

---

## 1. Core Responsive Layout Properties

### `TableLayoutPanel`
Used across every form instead of fixed `Location` coordinates:
- **Percentage Columns/Rows (`SizeType.Percent`)**: Automatically expand or shrink grids, KPI cards, and split panels when the window resizes.
- **Fixed / AutoSize Rows (`SizeType.Absolute`, `SizeType.AutoSize`)**: Keep headers, search bars, and action buttons at crisp, consistent heights without clipping.

### `Dock`
- `DockStyle.Left` — Keeps the navigation sidebar (`220px`) anchored on the left.
- `DockStyle.Top` — Keeps page headers, search bars, and action bars aligned at the top.
- `DockStyle.Bottom` — Keeps the `StatusStrip` and sidebar `Refresh` / `Sign Out` buttons anchored at the bottom.
- `DockStyle.Fill` — Expands `DataGridView`s and host panels to fill all remaining space.

### `AutoScaleMode.Dpi` & `MinimumSize`
- `AutoScaleMode = AutoScaleMode.Dpi` scales fonts and controls cleanly on high-DPI Windows displays.
- `MainForm.MinimumSize = new Size(1024, 680)` prevents the window from shrinking below a readable layout.

### `UseMnemonic = false`
Set on navigation buttons and headings so `&` characters (e.g. `"Staff & Rules"`, `"Users, Roles & Library Rules"`) display literally instead of being hidden as keyboard mnemonics.

---

## 2. Shared Design System (`Forms/Theme.cs`)

`Theme` centralizes colors and factory methods so every screen shares a consistent modern look:

- **Palette**:
  - `SidebarBg` (`#162A45`), `SidebarHover` (`#223E64`), `SidebarActive` (`#2563EB`)
  - `Surface` (`#F4F6F9`), `CardBg` (`White`), `Border` (`#E2E8F0`)
  - `Primary` (`#2563EB`), `Success` (`#16A34A`), `Warning` (`#D97706`), `Danger` (`#DC2626`)
- **`Theme.MakeGrid()`**:
  - Creates a read-only, full-row-select `DataGridView` with `DoubleBuffered = true` (smooth scrolling), `AutoSizeColumnsMode.Fill`, `ColumnHeadersHeight = 40`, `WrapMode = DataGridViewTriState.False` (single-line headers), and alternating row colors.
- **`Theme.MakeCard(title, out valueLabel, accentColor)`**:
  - Builds a KPI card with a `4px` colored left accent bar, muted title, and `16pt` bold metric value (`AutoSize = true` so numbers never clip).
- **`Theme.MakeCardContainer(heading, body)`**:
  - Wraps a `DataGridView` or panel in a bordered white card with a bold section title.
- **`Theme.MakeButton` / `Theme.MakeTextBox` / `Theme.MakeFieldLabel`**:
  - Standardized flat buttons, bordered text boxes with `PlaceholderText`, and bold field labels.

---

## 3. Screen-by-Screen Controls

### `LoginForm`
- Fixed dialog (`480×430`, `AutoScaleMode.Dpi`) with a centered white card (`TableLayoutPanel`, 9 rows).
- Controls: `txtUsername`, `txtPassword` (`UseSystemPasswordChar = true`), `chkShow` (`Show password` checkbox), `lblStatus` (error/progress feedback), and `btnSignIn` (`AcceptButton = btnSignIn` so pressing `Enter` signs in).

### `MainForm`
- **Left Sidebar (`Panel`, `220px`)**: `brand` label (`Library Desk`), `navPanel` (`FlowLayoutPanel` holding navigation `Button`s), and `bottomPanel` (`Refresh` and `Sign Out` buttons).
- **Top Header (`Panel`, `56px`)**: `lblPageTitle` (left) and `lblUserBadge` (right, showing full name and role).
- **Center Host (`contentHost`, `Panel`)**: Hosts the active child `Form` (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`).
- **Status Bar (`StatusStrip`)**: `statusLabel` subscribed to `LibraryService.StatusMessage`.

### `HomeForm`
- **Top (`226px`)**: 3-column × 2-row `TableLayoutPanel` hosting 6 `Theme.MakeCard(...)` KPI cards.
- **Bottom (`100%`)**: 2-column (`55% / 45%`) `TableLayoutPanel` hosting `overdueGrid` and `popularGrid`.

### `BooksForm`, `MembersForm`, & `StaffForm`
- **2-Column `TableLayoutPanel`** (`62% / 38%` for Books/Members; `60% / 40%` for Staff) so the table and form are always visible side-by-side.
- **Grid Selection (`CellClick` + `isLoadingGrid` guard)**:
  - After loading rows, `grid.ClearSelection()` and `grid.CurrentCell = null` are called.
  - Using `CellClick` instead of `SelectionChanged` ensures all input fields start **empty** when opening a screen and only populate when the user clicks a row.
- **`StaffForm` Right Panel**: Uses `AutoScroll = true` so both user management and `Library Policy Settings` (`NumericUpDown` controls) remain accessible on smaller screens.

### `IssueReturnForm`
- **Top Card (`118px`)**: `cmbMember`, `cmbBook` (`ComboBox` with `DropDownStyle = DropDownList`), `btnIssue`, and `lblSmartHint` (live eligibility & reservation status).
- **Middle Bar (`54px`)**: `cmbFilter` (`All`, `Active`, `Overdue`, `Returned`) + `Return Selected`, `Renew Selected`, and `Collect Fine` buttons.
- **Bottom (`100%`)**: Loans `DataGridView` with color-coded `Status` cells.

### `ReservationsForm` & `ReportsForm`
- **`ReservationsForm`**: Status filter bar (`All`, `Pending`, `Fulfilled`, `Cancelled`), `Cancel Selected Reservation` button, and reservations `DataGridView`.
- **`ReportsForm`**: Top summary banner (`lblBanner`) + `TabControl` with 4 tabs (`Overdue Loans`, `Most Borrowed Books`, `Unpaid Fines`, `Monthly Loan Stats`), each containing a `Theme.MakeGrid()`.

---

## 4. Future Web UI (Next.js)
In the upcoming **Next.js** web application, these same workflows will be presented in the browser using responsive React components (Catalogue grid with Reserve buttons, Member My Account page, and Staff/Admin Charts Dashboard), consuming the exact same `Library.API` endpoints.
