using AmazonSpecFlowBDD.Api.Clients;
using AmazonSpecFlowBDD.Api.Context;
using AmazonSpecFlowBDD.Api.Services;
using AmazonSpecFlowBDD.Api.Validators;
using AmazonSpecFlowBDD.Utilities;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace AmazonSpecFlowBDD.Steps;

[Binding]
public sealed class AmazonHttpSteps
{
    private readonly RestApiClient _apiClient;
    private readonly IAmazonHttpService _amazonHttpService;
    private readonly ApiScenarioContext _apiContext = new();

    public AmazonHttpSteps()
    {
        // Reads the AmazonHttp section from appsettings.json.
        _apiClient = new RestApiClient(
            ConfigReader.Settings.AmazonHttp);

        // Passes the RestSharp client to the Amazon service.
        _amazonHttpService =
            new AmazonHttpService(_apiClient);
    }

    [When(
        @"I send a RestSharp GET request to the Amazon home page")]
    public async Task WhenISendAGetRequestToAmazonHomePage()
    {
        RestResponse response =
            await _amazonHttpService.GetHomePageAsync();

        _apiContext.Save(response);

        WriteResponseToOutput(
            "GET",
            AmazonHttpEndpointsDescription.HomePage,
            response);
    }

    [When(
        @"I send an Amazon HTTP search request for ""(.*)""")]
    public async Task WhenISendAnAmazonSearchRequest(
        string keyword)
    {
        RestResponse response =
            await _amazonHttpService.SearchAsync(keyword);

        _apiContext.Save(response);

        WriteResponseToOutput(
            "GET",
            $"Amazon search: {keyword}",
            response);
    }

    [When(
        @"I send a RestSharp request to an invalid Amazon page")]
    public async Task WhenISendRequestToInvalidAmazonPage()
    {
        RestResponse response =
            await _amazonHttpService.GetInvalidPageAsync();

        _apiContext.Save(response);

        WriteResponseToOutput(
            "GET",
            AmazonHttpEndpointsDescription.InvalidPage,
            response);
    }

    [Then(@"the Amazon HTTP request should complete")]
    public void ThenTheAmazonHttpRequestShouldComplete()
    {
        ApiResponseValidator.ValidateRequestCompleted(
            _apiContext.GetRequiredResponse());
    }

    [Then(
        @"the Amazon HTTP status code should be (.*)")]
    public void ThenTheAmazonHttpStatusCodeShouldBe(
        int expectedStatusCode)
    {
        ApiResponseValidator.ValidateStatusCode(
            _apiContext.GetRequiredResponse(),
            expectedStatusCode);
    }

    [Then(
        @"the Amazon HTTP response content should not be empty")]
    public void ThenTheAmazonHttpResponseShouldNotBeEmpty()
    {
        ApiResponseValidator.ValidateContentNotEmpty(
            _apiContext.GetRequiredResponse());
    }

    [Then(
        @"the Amazon HTTP response should contain HTML")]
    public void ThenTheAmazonHttpResponseShouldContainHtml()
    {
        ApiResponseValidator.ValidateHtmlResponse(
            _apiContext.GetRequiredResponse());
    }

    // Runs after scenarios tagged @AmazonHttp.
    [AfterScenario("AmazonHttp")]
    public void DisposeAmazonHttpClient()
    {
        _apiClient.Dispose();
    }

    private static void WriteResponseToOutput(
     string method,
     string requestDescription,
     RestResponse response)
    {
        TestContext.Progress.WriteLine(
            $"{method} request: {requestDescription}");

        TestContext.Progress.WriteLine(
            $"HTTP status code: {(int)response.StatusCode}");

        TestContext.Progress.WriteLine(
            $"Response status: {response.ResponseStatus}");

        TestContext.Progress.WriteLine(
            $"Content type: {response.ContentType}");

        TestContext.Progress.WriteLine(
            $"Final URL: {response.ResponseUri}");

        if (!string.IsNullOrWhiteSpace(response.ErrorMessage))
        {
            TestContext.Progress.WriteLine(
                $"Error message: {response.ErrorMessage}");
        }
    }

    // Only used to make the output easy to understand.
    private static class AmazonHttpEndpointsDescription
    {
        public const string HomePage =
            "https://www.amazon.in/";

        public const string InvalidPage =
            "Invalid Amazon public page";
    }
}