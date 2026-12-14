using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public sealed class AuthApiService(LibraryApiClient api)
{
    public (Result Result, StaffMember? User) Login(string username, string password)
    {
        var (res, data) = api.PostWithData<AuthPayload>("api/auth/login", new { username = username.Trim(), password });
        if (!res.Ok || data is null)
            return (new Result(false, res.Message), null);

        if (data.Role.Equals("Member", StringComparison.OrdinalIgnoreCase))
            return (new Result(false, "Member accounts should sign in via the Web Portal."), null);

        api.SetToken(data.Token);
        var user = new StaffMember
        {
            Username = data.Username,
            FullName = data.FullName,
            Role = data.Role,
            IsActive = true
        };

        return (res, user);
    }

    public void Logout() => api.ClearToken();

    private sealed record AuthPayload(string Token, string Username, string FullName, string Role, int? MemberId);
}
