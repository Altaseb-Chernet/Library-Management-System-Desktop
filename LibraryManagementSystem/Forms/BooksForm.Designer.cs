using System.ComponentModel;

namespace LibraryManagementSystem.Forms;

partial class BooksForm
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
        SuspendLayout();
        this.Name = "BooksForm";
        this.Text = "Books Management";
        ResumeLayout(false);
    }
}
