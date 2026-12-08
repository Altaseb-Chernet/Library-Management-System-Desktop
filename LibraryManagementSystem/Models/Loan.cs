namespace LibraryManagementSystem.Models;

public sealed class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = "";
    public int MemberId { get; set; }
    public string MemberName { get; set; } = "";
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int Renewals { get; set; }
    public decimal Fine { get; set; }
    public bool FinePaid { get; set; }
    public string Status { get; set; } = "";
    public bool IsReturned => ReturnDate.HasValue;
}
