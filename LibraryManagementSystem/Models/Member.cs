namespace LibraryManagementSystem.Models;

public sealed class Member
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime JoinDate { get; set; }
    public bool IsActive { get; set; } = true;
    public int ActiveLoans { get; set; }
}
