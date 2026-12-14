using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public sealed class StaffApiService(LibraryApiClient api)
{
    public List<StaffMember> GetUsers() => api.GetOrDefault<List<StaffMember>>("api/users") ?? new();

    public Result AddUser(string username, string password, string fullName, string role) =>
        api.Send(HttpMethod.Post, "api/users", new { username, password, fullName, role });

    public Result UpdateUser(int id, string role, bool isActive) =>
        api.Send(HttpMethod.Put, $"api/users/{id}", new { role, isActive });

    public LibrarySetting GetSettings() => api.GetOrDefault<LibrarySetting>("api/users/settings") ?? new();

    public Result UpdateSettings(LibrarySetting setting) =>
        api.Send(HttpMethod.Put, "api/users/settings", setting);
}
