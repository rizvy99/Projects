namespace ShopSphereBLL.Service;

public class OrderLineRequest
{
    public OrderLineRequest(int productId, int quantity)
    {
        ProductId = productId;
        Quantity = quantity;
    }

    public int ProductId { get; set; }
    public int Quantity { get; set; }
}



