using System.Threading.Tasks;
using AmazonSpecFlowBDD.Api;
using AmazonSpecFlowBDD.Models;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace AmazonSpecFlowBDD.Steps;

[Binding]
public sealed class ApiCrudSteps
{
    private JsonPlaceholderApiClient? _apiClient;
    private RestResponse? _lastResponse;
    private PostModel? _lastPost;

    private JsonPlaceholderApiClient ApiClient =>
        _apiClient ??= new JsonPlaceholderApiClient();

    [When(@"I send a GET request for post (.*)")]
    public async Task WhenISendAGetRequestForPost(int postId)
    {
        RestResponse<PostModel> response =
            await ApiClient.GetPostAsync(postId);

        SaveResponse(response);

        TestContext.Progress.WriteLine(
            $"GET /posts/{postId} returned " +
            $"{(int)response.StatusCode}.");
    }

    [When(
        @"I create a post with title ""(.*)"", body ""(.*)"" and user id (.*)")]
    public async Task WhenICreateAPost(
        string title,
        string body,
        int userId)
    {
        var post =
            new PostModel
            {
                Title = title,
                Body = body,
                UserId = userId
            };

        RestResponse<PostModel> response =
            await ApiClient.CreatePostAsync(post);

        SaveResponse(response);

        TestContext.Progress.WriteLine(
            $"POST /posts returned " +
            $"{(int)response.StatusCode}.");
    }

    [When(
        @"I update post (.*) with title ""(.*)"", body ""(.*)"" and user id (.*)")]
    public async Task WhenIUpdatePost(
        int postId,
        string title,
        string body,
        int userId)
    {
        var post =
            new PostModel
            {
                Id = postId,
                Title = title,
                Body = body,
                UserId = userId
            };

        RestResponse<PostModel> response =
            await ApiClient.UpdatePostAsync(
                postId,
                post);

        SaveResponse(response);

        TestContext.Progress.WriteLine(
            $"PUT /posts/{postId} returned " +
            $"{(int)response.StatusCode}.");
    }

    [When(@"I delete post (.*)")]
    public async Task WhenIDeletePost(int postId)
    {
        RestResponse response =
            await ApiClient.DeletePostAsync(postId);

        _lastResponse = response;
        _lastPost = null;

        TestContext.Progress.WriteLine(
            $"DELETE /posts/{postId} returned " +
            $"{(int)response.StatusCode}.");
    }

    [Then(@"the API status code should be (.*)")]
    public void ThenTheApiStatusCodeShouldBe(
        int expectedStatusCode)
    {
        Assert.That(
            _lastResponse,
            Is.Not.Null,
            "No API response was stored.");

        Assert.That(
            _lastResponse!.ResponseStatus,
            Is.EqualTo(ResponseStatus.Completed),
            $"The HTTP request did not complete. " +
            $"Error: {_lastResponse.ErrorMessage}");

        Assert.That(
            (int)_lastResponse.StatusCode,
            Is.EqualTo(expectedStatusCode),
            $"Unexpected status code. " +
            $"Response body: {_lastResponse.Content}");
    }

    [Then(@"the returned post id should be (.*)")]
    public void ThenTheReturnedPostIdShouldBe(int expectedId)
    {
        Assert.That(
            _lastPost,
            Is.Not.Null,
            "The API response was not deserialized " +
            "into PostModel.");

        Assert.That(
            _lastPost!.Id,
            Is.EqualTo(expectedId));
    }

    [Then(@"the returned post title should be ""(.*)""")]
    public void ThenTheReturnedPostTitleShouldBe(
        string expectedTitle)
    {
        Assert.That(
            _lastPost,
            Is.Not.Null,
            "The API response was not deserialized " +
            "into PostModel.");

        Assert.That(
            _lastPost!.Title,
            Is.EqualTo(expectedTitle));
    }

    [Then(@"the returned post body should be ""(.*)""")]
    public void ThenTheReturnedPostBodyShouldBe(
        string expectedBody)
    {
        Assert.That(
            _lastPost,
            Is.Not.Null,
            "The API response was not deserialized " +
            "into PostModel.");

        Assert.That(
            _lastPost!.Body,
            Is.EqualTo(expectedBody));
    }

    [AfterScenario("Api")]
    public void DisposeApiClient()
    {
        _apiClient?.Dispose();
        _apiClient = null;
    }

    private void SaveResponse(
        RestResponse<PostModel> response)
    {
        _lastResponse = response;
        _lastPost = response.Data;
    }
}
