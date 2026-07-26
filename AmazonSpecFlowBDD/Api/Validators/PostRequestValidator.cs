using AmazonSpecFlowBDD.Api.Requests;

namespace AmazonSpecFlowBDD.Api.Validators;

public static class PostRequestValidator
{
    public static void ValidatePostId(int postId)
    {
        if (postId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(postId),
                "Post id must be greater than zero.");
        }
    }

    public static void Validate(CreatePostRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidateCommonFields(
            request.UserId,
            request.Title,
            request.Body);
    }

    public static void Validate(
        int postId,
        UpdatePostRequest request)
    {
        ValidatePostId(postId);
        ArgumentNullException.ThrowIfNull(request);

        if (request.Id != postId)
        {
            throw new ArgumentException(
                "The request body id must match the route post id.",
                nameof(request));
        }

        ValidateCommonFields(
            request.UserId,
            request.Title,
            request.Body);
    }

    private static void ValidateCommonFields(
        int userId,
        string title,
        string body)
    {
        if (userId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(userId),
                "User id must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Post title cannot be empty.",
                nameof(title));
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException(
                "Post body cannot be empty.",
                nameof(body));
        }
    }
}
