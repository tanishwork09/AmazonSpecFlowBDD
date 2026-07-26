using System.Text.Json.Serialization;

namespace AmazonSpecFlowBDD.Api.Requests;

public sealed class CreatePostRequest
{
    [JsonPropertyName("userId")]
    public int UserId { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("body")]
    public string Body { get; set; } = string.Empty;
}
