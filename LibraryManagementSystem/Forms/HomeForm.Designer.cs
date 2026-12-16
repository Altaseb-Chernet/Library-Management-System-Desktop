using System.ComponentModel;

namespace LibraryManagementSystem.Forms;

partial class HomeForm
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
        this.Name = "HomeForm";
        this.Text = "Home";
        ResumeLayout(false);
    }
}
