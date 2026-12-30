namespace ShopSphereBLL.Service;

public class DemoPaymentRequest
{
    public DemoPaymentRequest(decimal amount, string method, bool simulateSuccess)
    {
        Amount = amount;
        Method = method;
        SimulateSuccess = simulateSuccess;
    }

    public decimal Amount { get; set; }
    public string Method { get; set; }
    public bool SimulateSuccess { get; set; }
}



