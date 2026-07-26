namespace AmazonSpecFlowBDD.Models;

public sealed class ProductData
{
    public string TestCaseId { get; init; } = string.Empty;
    public string RunMode { get; init; } = "YES";
    public string SearchText { get; init; } = string.Empty;
    public int SuggestionIndex { get; init; } = 3;
    public int MinimumRating { get; init; } = 4;
    public int MinimumPrice { get; init; } = 1000;
    public int ResultIndex { get; init; } = 2;
    public int Quantity { get; init; } = 1;
    public string AddressMode { get; init; } = "EXISTING";
    public string PaymentMethod { get; init; } = "UPI";
    public string ExpectedPage { get; init; } = "CART_OR_CHECKOUT";
}
