using System.Globalization;

namespace ShopSphereMVC.Helpers;

public static class CurrencyFormatter
{
    public static string FormatTaka(decimal amount)
    {
        return "৳" + amount.ToString("N0", CultureInfo.InvariantCulture);
    }
}
