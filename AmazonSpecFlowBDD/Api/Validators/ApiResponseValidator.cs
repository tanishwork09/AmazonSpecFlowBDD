using NUnit.Framework;
using RestSharp;

namespace AmazonSpecFlowBDD.Api.Validators;

public static class ApiResponseValidator
{
    // Checks whether RestSharp completed the HTTP request.
    public static void ValidateRequestCompleted(
        RestResponse? response)
    {
        Assert.That(
            response,
            Is.Not.Null,
            "No API response was stored.");

        Assert.That(
            response!.ResponseStatus,
            Is.EqualTo(ResponseStatus.Completed),
            BuildTransportFailureMessage(response));
    }

    // Checks the returned HTTP status code.
    //
    // Examples:
    // 200 = OK
    // 201 = Created
    // 404 = Not Found
    public static void ValidateStatusCode(
        RestResponse? response,
        int expectedStatusCode)
    {
        Assert.That(
            response,
            Is.Not.Null,
            "No API response was stored in ApiScenarioContext.");

        Assert.Multiple(() =>
        {
            Assert.That(
                response!.ResponseStatus,
                Is.EqualTo(ResponseStatus.Completed),
                BuildTransportFailureMessage(response));

            Assert.That(
                (int)response.StatusCode,
                Is.EqualTo(expectedStatusCode),
                BuildUnexpectedStatusMessage(
                    response,
                    expectedStatusCode));
        });
    }

    // Checks that Amazon returned some HTML content.
    public static void ValidateContentNotEmpty(
        RestResponse? response)
    {
        Assert.That(
            response,
            Is.Not.Null,
            "No API response was stored.");

        Assert.That(
            response!.Content,
            Is.Not.Null.And.Not.Empty,
            "The HTTP response content was empty.");
    }

    // Checks that the returned content type is HTML.
    public static void ValidateHtmlResponse(
        RestResponse? response)
    {
        Assert.That(
            response,
            Is.Not.Null,
            "No API response was stored.");

        string contentType =
            response!.ContentType?.ToString() ?? string.Empty;

        Assert.That(
            contentType,
            Does.Contain("text/html").IgnoreCase,
            $"Expected an HTML response, but received: " +
            $"{contentType}");
    }

    // Creates a detailed message when the HTTP request
    // fails because of network, timeout or connection issues.
    private static string BuildTransportFailureMessage(
        RestResponse response)
    {
        return
            "The HTTP request did not complete successfully." +
            Environment.NewLine +
            $"ResponseStatus: {response.ResponseStatus}" +
            Environment.NewLine +
            $"ErrorMessage: {response.ErrorMessage}" +
            Environment.NewLine +
            $"Exception: {response.ErrorException}";
    }

    // Creates a detailed message when the status code
    // is different from the expected value.
    private static string BuildUnexpectedStatusMessage(
        RestResponse response,
        int expectedStatusCode)
    {
        return
            $"Expected HTTP {expectedStatusCode}, " +
            $"but received HTTP {(int)response.StatusCode}." +
            Environment.NewLine +
            $"Response body: {response.Content}";
    }
}