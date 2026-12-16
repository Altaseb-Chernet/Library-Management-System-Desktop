using System.ComponentModel;

namespace LibraryManagementSystem.Forms;

partial class StaffForm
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
        this.Name = "StaffForm";
        this.Text = "Staff Management";
        ResumeLayout(false);
    }
}
