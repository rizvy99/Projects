namespace ShopSphereBLL.Service;

public interface IUserAdminService
{
    Task<IReadOnlyList<ManagedUser>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ManagedUser> CreateStaffAsync(string email, string displayName, string password, CancellationToken cancellationToken = default);
    Task<bool> SetActiveAsync(string id, bool isActive, CancellationToken cancellationToken = default);
}



