using AmazonSpecFlowBDD.Api.Clients;
using AmazonSpecFlowBDD.Api.Endpoints;
using AmazonSpecFlowBDD.Api.Requests;
using AmazonSpecFlowBDD.Api.Responses;
using AmazonSpecFlowBDD.Api.Validators;
using RestSharp;

namespace AmazonSpecFlowBDD.Api.Services;

public sealed class PostService : IPostService
{
    private readonly IRestApiClient _apiClient;

    public PostService(IRestApiClient apiClient)
    {
        _apiClient = apiClient ??
            throw new ArgumentNullException(nameof(apiClient));
    }

    public Task<RestResponse<PostResponse>> GetPostAsync(
        int postId,
        CancellationToken cancellationToken = default)
    {
        PostRequestValidator.ValidatePostId(postId);

        var request = new RestRequest(
            ApiEndpoints.PostById,
            Method.Get);

        request.AddUrlSegment("id", postId);

        return _apiClient.ExecuteAsync<PostResponse>(
            request,
            cancellationToken);
    }

    public Task<RestResponse<PostResponse>> CreatePostAsync(
        CreatePostRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        PostRequestValidator.Validate(requestBody);

        var request = new RestRequest(
            ApiEndpoints.Posts,
            Method.Post);

        request.AddJsonBody(requestBody);

        return _apiClient.ExecuteAsync<PostResponse>(
            request,
            cancellationToken);
    }

    public Task<RestResponse<PostResponse>> UpdatePostAsync(
        int postId,
        UpdatePostRequest requestBody,
        CancellationToken cancellationToken = default)
    {
        PostRequestValidator.Validate(
            postId,
            requestBody);

        var request = new RestRequest(
            ApiEndpoints.PostById,
            Method.Put);

        request.AddUrlSegment("id", postId);
        request.AddJsonBody(requestBody);

        return _apiClient.ExecuteAsync<PostResponse>(
            request,
            cancellationToken);
    }

    public Task<RestResponse> DeletePostAsync(
        int postId,
        CancellationToken cancellationToken = default)
    {
        PostRequestValidator.ValidatePostId(postId);

        var request = new RestRequest(
            ApiEndpoints.PostById,
            Method.Delete);

        request.AddUrlSegment("id", postId);

        return _apiClient.ExecuteAsync(
            request,
            cancellationToken);
    }
}
