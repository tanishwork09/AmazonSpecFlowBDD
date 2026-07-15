namespace AmazonSpecFlowBDD.Models;

public sealed class SearchResultItem
{
    public string Title { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public int ReviewCount { get; init; }
}
