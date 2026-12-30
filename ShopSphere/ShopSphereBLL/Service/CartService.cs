using Microsoft.EntityFrameworkCore;
using ShopSphereDAL.Models;
using ShopSphereDAL.Repository;

namespace ShopSphereBLL.Service;

public class CartService : ICartService
{
    private readonly IRepository<Cart> _carts;
    private readonly IRepository<CartItem> _cartItems;
    private readonly IRepository<Product> _products;
    private readonly IUnitOfWork _unitOfWork;

    public CartService(
        IRepository<Cart> carts,
        IRepository<CartItem> cartItems,
        IRepository<Product> products,
        IUnitOfWork unitOfWork)
    {
        _carts = carts;
        _cartItems = cartItems;
        _products = products;
        _unitOfWork = unitOfWork;
    }

    public async Task<Cart> GetAsync(string customerId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerId);

        var cart = await _carts.Query()
            .Include(item => item.Items)
            .ThenInclude(item => item.Product)
            .ThenInclude(product => product.Inventory)
            .SingleOrDefaultAsync(item => item.CustomerId == customerId, cancellationToken);

        if (cart != null)
        {
            return cart;
        }

        cart = new Cart { CustomerId = customerId };
        await _carts.AddAsync(cart, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return cart;
    }

    public async Task AddAsync(string customerId, int productId, int quantity, CancellationToken cancellationToken = default)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        var product = await _products.Query()
            .Include(item => item.Inventory)
            .SingleOrDefaultAsync(item => item.Id == productId && item.IsActive, cancellationToken);
        if (product == null)
        {
            throw new KeyNotFoundException("Product was not found.");
        }

        var cart = await GetAsync(customerId, cancellationToken);
        var item = cart.Items.SingleOrDefault(cartItem => cartItem.ProductId == productId);
        var requested = checked((item?.Quantity ?? 0) + quantity);

        if (product.Inventory == null || requested > product.Inventory.AvailableQuantity)
        {
            throw new InvalidOperationException("Requested quantity is not available in stock.");
        }

        if (item == null)
        {
            cart.Items.Add(new CartItem { ProductId = productId, Quantity = quantity });
        }
        else
        {
            item.Quantity = requested;
        }

        cart.UpdatedUtc = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateQuantityAsync(string customerId, int productId, int quantity, CancellationToken cancellationToken = default)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        var item = await _cartItems.Query()
            .Include(cartItem => cartItem.Cart)
            .Include(cartItem => cartItem.Product)
            .ThenInclude(product => product.Inventory)
            .SingleOrDefaultAsync(cartItem => cartItem.Cart.CustomerId == customerId && cartItem.ProductId == productId, cancellationToken);
        if (item == null)
        {
            throw new KeyNotFoundException("Cart item was not found.");
        }

        if (item.Product.Inventory == null || quantity > item.Product.Inventory.AvailableQuantity)
        {
            throw new InvalidOperationException("Requested quantity is not available in stock.");
        }

        item.Quantity = quantity;
        item.Cart.UpdatedUtc = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(string customerId, int productId, CancellationToken cancellationToken = default)
    {
        var item = await _cartItems.Query()
            .Include(cartItem => cartItem.Cart)
            .SingleOrDefaultAsync(cartItem => cartItem.Cart.CustomerId == customerId && cartItem.ProductId == productId, cancellationToken);
        if (item == null)
        {
            return;
        }

        item.Cart.UpdatedUtc = DateTime.UtcNow;
        _cartItems.Delete(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
