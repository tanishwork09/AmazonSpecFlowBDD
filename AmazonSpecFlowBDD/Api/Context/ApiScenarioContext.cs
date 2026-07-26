using AmazonSpecFlowBDD.Api.Responses;
using RestSharp;

namespace AmazonSpecFlowBDD.Api.Context;

public sealed class ApiScenarioContext
{
    // Stores the latest response for both:
    // JSONPlaceholder and Amazon HTTP requests.
    public RestResponse? LastResponse { get; private set; }

    // Stores the converted JSONPlaceholder post data.
    // Amazon returns HTML, so this remains null for Amazon requests.
    public PostResponse? LastPostResponse { get; private set; }

    // Used by JSONPlaceholder GET, POST and PUT requests.
    public void Save(RestResponse<PostResponse> response)
    {
        ArgumentNullException.ThrowIfNull(response);

        LastResponse = response;
        LastPostResponse = response.Data;
    }

    // Used by Amazon HTML requests and DELETE requests.
    public void Save(RestResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        LastResponse = response;
        LastPostResponse = null;
    }

    // Returns the saved response for validation.
    public RestResponse GetRequiredResponse()
    {
        return LastResponse ??
            throw new InvalidOperationException(
                "No API response has been saved. Send the request before validating it.");
    }
}