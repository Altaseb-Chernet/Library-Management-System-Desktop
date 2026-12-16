using System.ComponentModel;

namespace LibraryManagementSystem.Forms;

partial class MembersForm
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
        this.Name = "MembersForm";
        this.Text = "Members Management";
        ResumeLayout(false);
    }
}
