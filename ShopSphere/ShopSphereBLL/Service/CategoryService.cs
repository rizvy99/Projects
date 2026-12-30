using ShopSphereDAL.Models;
using ShopSphereDAL.Repository;

namespace ShopSphereBLL.Service;

public class CategoryService : ICategoryService
{
    private readonly IRepository<Category> _categories;

    public CategoryService(IRepository<Category> categories)
    {
        _categories = categories;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        var items = includeInactive
            ? await _categories.GetAllAsync(cancellationToken)
            : await _categories.FindAsync(c => c.IsActive, cancellationToken);
        return items.OrderBy(c => c.Name).ToArray();
    }

    public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _categories.GetByIdAsync(id, cancellationToken);

    public async Task<Category> CreateAsync(Category category, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(category);
        category.Name = category.Name.Trim();
        if (category.Name.Length < 2 || category.Name.Length > 100)
            throw new ArgumentException("Category name must be between 2 and 100 characters.");
        if ((await _categories.FindAsync(c => c.Name == category.Name, cancellationToken)).Count > 0)
            throw new InvalidOperationException("A category with this name already exists.");
        await _categories.AddAsync(category, cancellationToken);
        await _categories.SaveChangesAsync(cancellationToken);
        return category;
    }

    public async Task<bool> UpdateAsync(int id, string name, string? description, CancellationToken cancellationToken = default)
    {
        var category = await _categories.GetByIdAsync(id, cancellationToken);
        if (category == null) return false;
        name = name.Trim();
        if (name.Length < 2 || name.Length > 100)
            throw new ArgumentException("Category name must be between 2 and 100 characters.");
        if ((await _categories.FindAsync(c => c.Id != id && c.Name == name, cancellationToken)).Count > 0)
            throw new InvalidOperationException("A category with this name already exists.");
        category.Name = name;
        category.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        _categories.Update(category);
        await _categories.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeactivateAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _categories.GetByIdAsync(id, cancellationToken);
        if (category == null) return false;
        category.IsActive = false;
        _categories.Update(category);
        await _categories.SaveChangesAsync(cancellationToken);
        return true;
    }
}



