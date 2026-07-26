using RestSharp;

namespace AmazonSpecFlowBDD.Api.Services;

public interface IAmazonHttpService
{
    // Sends a GET request to the Amazon home page.
    Task<RestResponse> GetHomePageAsync();

    // Sends a GET request to the Amazon search page.
    Task<RestResponse> SearchAsync(string keyword);

    // Sends a GET request to a deliberately invalid Amazon page.
    Task<RestResponse> GetInvalidPageAsync();
}