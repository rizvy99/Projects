using ShopSphereDAL.Models;
using ShopSphereDAL.Repository;

namespace ShopSphereBLL.Service;

public class ProductService : IProductService
{
    private readonly IRepository<Product> _products;
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Inventory> _inventory;
    private readonly IRepository<InventoryTransaction> _transactions;

    public ProductService(
        IRepository<Product> products,
        IRepository<Category> categories,
        IRepository<Inventory> inventory,
        IRepository<InventoryTransaction> transactions)
    {
        _products = products;
        _categories = categories;
        _inventory = inventory;
        _transactions = transactions;
    }

    public async Task<IReadOnlyList<Product>> GetActiveProductsAsync(CancellationToken cancellationToken = default) =>
        (await _products.FindAsync(p => p.IsActive, cancellationToken)).OrderBy(p => p.Name).ToArray();

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        (await _products.GetAllAsync(cancellationToken)).OrderBy(p => p.Name).ToArray();

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _products.GetByIdAsync(id, cancellationToken);

    public async Task<Product> CreateAsync(Product product, int initialStock = 0, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (string.IsNullOrWhiteSpace(product.Name) || string.IsNullOrWhiteSpace(product.Sku))
            throw new ArgumentException("Product name and SKU are required.");
        if (product.Price < 0) throw new ArgumentOutOfRangeException(nameof(product), "Price cannot be negative.");
        if (product.CategoryId <= 0) throw new ArgumentException("A valid category is required.");
        var category = await _categories.GetByIdAsync(product.CategoryId, cancellationToken);
        if (category == null || !category.IsActive) throw new ArgumentException("A valid active category is required.");
        if (initialStock < 0) throw new ArgumentOutOfRangeException(nameof(initialStock), "Stock cannot be negative.");

        product.Name = product.Name.Trim();
        product.Sku = product.Sku.Trim().ToUpperInvariant();
        await _products.AddAsync(product, cancellationToken);
        await _products.SaveChangesAsync(cancellationToken);
        var stock = new Inventory { ProductId = product.Id, AvailableQuantity = initialStock };
        await _inventory.AddAsync(stock, cancellationToken);
        if (initialStock > 0)
            await _transactions.AddAsync(new InventoryTransaction { ProductId = product.Id, QuantityChange = initialStock, TransactionType = "InitialStock", Reason = "Product setup" }, cancellationToken);
        await _inventory.SaveChangesAsync(cancellationToken);
        return product;
    }

    public async Task<bool> UpdateAsync(int id, Product changes, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken);
        if (product == null) return false;
        if (string.IsNullOrWhiteSpace(changes.Name) || string.IsNullOrWhiteSpace(changes.Sku))
            throw new ArgumentException("Product name and SKU are required.");
        if (changes.Price < 0) throw new ArgumentOutOfRangeException(nameof(changes), "Price cannot be negative.");
        var category = await _categories.GetByIdAsync(changes.CategoryId, cancellationToken);
        if (category == null || !category.IsActive) throw new ArgumentException("A valid active category is required.");
        product.Name = changes.Name.Trim();
        product.Description = changes.Description?.Trim();
        product.Sku = changes.Sku.Trim().ToUpperInvariant();
        product.Price = changes.Price;
        product.ImageUrl = changes.ImageUrl?.Trim();
        product.CategoryId = changes.CategoryId;
        _products.Update(product);
        await _products.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeactivateAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken);
        if (product == null) return false;
        product.IsActive = false;
        _products.Update(product);
        await _products.SaveChangesAsync(cancellationToken);
        return true;
    }
}



