using Microsoft.AspNetCore.Identity;
using ShopSphereDAL.Models;

namespace ShopSphereBLL.Service;

public class UserAdminService : IUserAdminService
{
    private readonly UserManager<ApplicationUser> _users;

    public UserAdminService(UserManager<ApplicationUser> users)
    {
        _users = users;
    }

    public async Task<IReadOnlyList<ManagedUser>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = new List<ManagedUser>();
        foreach (var user in _users.Users.OrderBy(u => u.Email))
            result.Add(Map(user, await _users.GetRolesAsync(user)));
        return result;
    }

    public async Task<ManagedUser> CreateStaffAsync(string email, string displayName, string password, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        var user = new ApplicationUser { Email = email.Trim(), UserName = email.Trim(), DisplayName = displayName.Trim(), EmailConfirmed = true };
        var created = await _users.CreateAsync(user, password);
        if (!created.Succeeded) throw new InvalidOperationException(string.Join("; ", created.Errors.Select(e => e.Description)));
        var assigned = await _users.AddToRoleAsync(user, "Staff");
        if (!assigned.Succeeded) throw new InvalidOperationException(string.Join("; ", assigned.Errors.Select(e => e.Description)));
        return Map(user, ["Staff"]);
    }

    public async Task<bool> SetActiveAsync(string id, bool isActive, CancellationToken cancellationToken = default)
    {
        var user = await _users.FindByIdAsync(id);
        if (user == null) return false;
        user.IsActive = isActive;
        var result = await _users.UpdateAsync(user);
        if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        return true;
    }

    private static ManagedUser Map(ApplicationUser user, IList<string> roles) =>
        new(user.Id, user.Email ?? string.Empty, user.DisplayName, user.IsActive, roles.ToArray());
}



