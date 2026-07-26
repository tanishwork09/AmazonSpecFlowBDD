using AmazonSpecFlowBDD.Api.Clients;
using AmazonSpecFlowBDD.Api.Context;
using AmazonSpecFlowBDD.Api.Requests;
using AmazonSpecFlowBDD.Api.Responses;
using AmazonSpecFlowBDD.Api.Services;
using AmazonSpecFlowBDD.Api.Validators;
using AmazonSpecFlowBDD.Utilities;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace AmazonSpecFlowBDD.Steps;

[Binding]
public sealed class ApiCrudSteps
{
    private readonly RestApiClient _apiClient;
    private readonly IPostService _postService;
    private readonly ApiScenarioContext _apiContext = new();

    public ApiCrudSteps()
    {
        _apiClient = new RestApiClient(
            ConfigReader.Settings.Api);

        _postService = new PostService(_apiClient);
    }

    [When(@"I send a GET request for post (.*)")]
    public async Task WhenISendAGetRequestForPost(int postId)
    {
        RestResponse<PostResponse> response =
            await _postService.GetPostAsync(postId);

        _apiContext.Save(response);
        WriteResponseToTestOutput("GET", $"posts/{postId}", response);
    }

    [When(
        @"I create a post with title ""(.*)"", body ""(.*)"" and user id (.*)")]
    public async Task WhenICreateAPost(
        string title,
        string body,
        int userId)
    {
        var requestBody = new CreatePostRequest
        {
            Title = title,
            Body = body,
            UserId = userId
        };

        RestResponse<PostResponse> response =
            await _postService.CreatePostAsync(requestBody);

        _apiContext.Save(response);
        WriteResponseToTestOutput("POST", "posts", response);
    }

    [When(
        @"I update post (.*) with title ""(.*)"", body ""(.*)"" and user id (.*)")]
    public async Task WhenIUpdatePost(
        int postId,
        string title,
        string body,
        int userId)
    {
        var requestBody = new UpdatePostRequest
        {
            Id = postId,
            Title = title,
            Body = body,
            UserId = userId
        };

        RestResponse<PostResponse> response =
            await _postService.UpdatePostAsync(
                postId,
                requestBody);

        _apiContext.Save(response);
        WriteResponseToTestOutput("PUT", $"posts/{postId}", response);
    }

    [When(@"I delete post (.*)")]
    public async Task WhenIDeletePost(int postId)
    {
        RestResponse response =
            await _postService.DeletePostAsync(postId);

        _apiContext.Save(response);
        WriteResponseToTestOutput("DELETE", $"posts/{postId}", response);
    }

    [Then(@"the API status code should be (.*)")]
    public void ThenTheApiStatusCodeShouldBe(
        int expectedStatusCode)
    {
        ApiResponseValidator.ValidateStatusCode(
            _apiContext.LastResponse,
            expectedStatusCode);
    }

    [Then(@"the returned post id should be (.*)")]
    public void ThenTheReturnedPostIdShouldBe(int expectedId)
    {
        PostResponseValidator.ValidateId(
            _apiContext.LastPostResponse,
            expectedId);
    }

    [Then(@"the returned post title should be ""(.*)""")]
    public void ThenTheReturnedPostTitleShouldBe(
        string expectedTitle)
    {
        PostResponseValidator.ValidateTitle(
            _apiContext.LastPostResponse,
            expectedTitle);
    }

    [Then(@"the returned post body should be ""(.*)""")]
    public void ThenTheReturnedPostBodyShouldBe(
        string expectedBody)
    {
        PostResponseValidator.ValidateBody(
            _apiContext.LastPostResponse,
            expectedBody);
    }

    [AfterScenario("Api")]
    public void DisposeApiClient()
    {
        _apiClient.Dispose();
    }

    private static void WriteResponseToTestOutput(
        string method,
        string resource,
        RestResponse response)
    {
        TestContext.Progress.WriteLine(
            $"{method} /{resource} returned " +
            $"HTTP {(int)response.StatusCode}.");

        TestContext.Progress.WriteLine(
            $"Response: {response.Content}");
    }
}
