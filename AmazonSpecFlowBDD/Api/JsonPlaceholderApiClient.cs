using System;
using System.Threading.Tasks;
using AmazonSpecFlowBDD.Models;
using RestSharp;

namespace AmazonSpecFlowBDD.Api;

public sealed class JsonPlaceholderApiClient : IDisposable
{
    private readonly RestClient _client;

    public JsonPlaceholderApiClient()
    {
        var options = new RestClientOptions(
            "https://jsonplaceholder.typicode.com")
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        _client = new RestClient(options);
    }

    public Task<RestResponse<PostModel>> GetPostAsync(int postId)
    {
        var request =
            new RestRequest(
                "posts/{id}",
                Method.Get)
            .AddUrlSegment(
                "id",
                postId);

        return _client.ExecuteAsync<PostModel>(request);
    }

    public Task<RestResponse<PostModel>> CreatePostAsync(
        PostModel post)
    {
        var request =
            new RestRequest(
                "posts",
                Method.Post)
            .AddJsonBody(post);

        return _client.ExecuteAsync<PostModel>(request);
    }

    public Task<RestResponse<PostModel>> UpdatePostAsync(
        int postId,
        PostModel post)
    {
        var request =
            new RestRequest(
                "posts/{id}",
                Method.Put)
            .AddUrlSegment(
                "id",
                postId)
            .AddJsonBody(post);

        return _client.ExecuteAsync<PostModel>(request);
    }

    public Task<RestResponse> DeletePostAsync(int postId)
    {
        var request =
            new RestRequest(
                "posts/{id}",
                Method.Delete)
            .AddUrlSegment(
                "id",
                postId);

        return _client.ExecuteAsync(request);
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}
