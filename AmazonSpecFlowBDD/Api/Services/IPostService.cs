using AmazonSpecFlowBDD.Api.Requests;
using AmazonSpecFlowBDD.Api.Responses;
using RestSharp;

namespace AmazonSpecFlowBDD.Api.Services;

public interface IPostService
{
    Task<RestResponse<PostResponse>> GetPostAsync(
        int postId,
        CancellationToken cancellationToken = default);

    Task<RestResponse<PostResponse>> CreatePostAsync(
        CreatePostRequest requestBody,
        CancellationToken cancellationToken = default);

    Task<RestResponse<PostResponse>> UpdatePostAsync(
        int postId,
        UpdatePostRequest requestBody,
        CancellationToken cancellationToken = default);

    Task<RestResponse> DeletePostAsync(
        int postId,
        CancellationToken cancellationToken = default);
}
