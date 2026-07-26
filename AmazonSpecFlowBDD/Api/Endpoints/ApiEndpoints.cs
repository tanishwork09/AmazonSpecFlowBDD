namespace AmazonSpecFlowBDD.Api.Endpoints;

public static class ApiEndpoints
{
    // Endpoint for creating a post.
    // Final URL:
    // https://jsonplaceholder.typicode.com/posts
    public const string Posts = "posts";

    // Endpoint for GET, PUT and DELETE using a post ID.
    // Example:
    // https://jsonplaceholder.typicode.com/posts/1
    public const string PostById = "posts/{id}";
}