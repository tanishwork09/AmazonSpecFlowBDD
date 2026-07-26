namespace AmazonSpecFlowBDD.Api.Configuration;

public sealed class ApiSettings
{
    // Stores the API base address.
    // Example:
    // https://jsonplaceholder.typicode.com/
    // https://www.amazon.in/
    public string BaseUrl { get; set; } = string.Empty;

    // Maximum time RestSharp should wait for the response.
    public int TimeoutSeconds { get; set; } = 30;
}