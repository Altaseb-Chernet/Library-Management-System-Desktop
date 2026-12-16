using System.ComponentModel;

namespace LibraryManagementSystem.Forms;

partial class IssueReturnForm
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
        this.Name = "IssueReturnForm";
        this.Text = "Issue / Return";
        ResumeLayout(false);
    }
}
