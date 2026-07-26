using AmazonSpecFlowBDD.Api.Responses;
using NUnit.Framework;

namespace AmazonSpecFlowBDD.Api.Validators;

public static class PostResponseValidator
{
    public static void ValidateId(
        PostResponse? response,
        int expectedId)
    {
        PostResponse post = RequireResponse(response);

        Assert.That(
            post.Id,
            Is.EqualTo(expectedId),
            "The returned post id is incorrect.");
    }

    public static void ValidateTitle(
        PostResponse? response,
        string expectedTitle)
    {
        PostResponse post = RequireResponse(response);

        Assert.That(
            post.Title,
            Is.EqualTo(expectedTitle),
            "The returned post title is incorrect.");
    }

    public static void ValidateBody(
        PostResponse? response,
        string expectedBody)
    {
        PostResponse post = RequireResponse(response);

        Assert.That(
            post.Body,
            Is.EqualTo(expectedBody),
            "The returned post body is incorrect.");
    }

    private static PostResponse RequireResponse(
        PostResponse? response)
    {
        Assert.That(
            response,
            Is.Not.Null,
            "The response body was empty or could not be " +
            "deserialized into PostResponse.");

        return response!;
    }
}
