using AmazonSpecFlowBDD.Api.Clients;
using AmazonSpecFlowBDD.Api.Endpoints;
using RestSharp;

namespace AmazonSpecFlowBDD.Api.Services;

public sealed class AmazonHttpService : IAmazonHttpService
{
    private readonly IRestApiClient _apiClient;

    // Receives the reusable RestSharp client.
    public AmazonHttpService(IRestApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    // Sends a GET request to:
    // https://www.amazon.in/
    public Task<RestResponse> GetHomePageAsync()
    {
        var request = new RestRequest(
            AmazonHttpEndpoints.HomePage,
            Method.Get);

        AddCommonHeaders(request);

        return _apiClient.ExecuteAsync(request);
    }

    // Sends a GET request similar to:
    // https://www.amazon.in/s?k=mechanical+keyboard
    public Task<RestResponse> SearchAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            throw new ArgumentException(
                "Amazon search keyword cannot be empty.",
                nameof(keyword));
        }

        var request = new RestRequest(
            AmazonHttpEndpoints.SearchPage,
            Method.Get);

        // Adds ?k=keyword to the URL.
        request.AddQueryParameter("k", keyword);

        AddCommonHeaders(request);

        return _apiClient.ExecuteAsync(request);
    }

    // Sends a GET request to a deliberately invalid Amazon page.
    public Task<RestResponse> GetInvalidPageAsync()
    {
        var request = new RestRequest(
            AmazonHttpEndpoints.InvalidPage,
            Method.Get);

        AddCommonHeaders(request);

        return _apiClient.ExecuteAsync(request);
    }

    // Adds normal HTTP headers to every Amazon request.
    private static void AddCommonHeaders(RestRequest request)
    {
        request.AddHeader(
            "Accept",
            "text/html,application/xhtml+xml,application/xml");

        request.AddHeader(
            "User-Agent",
            "Mozilla/5.0 RestSharp-Automation-Test");
    }
}