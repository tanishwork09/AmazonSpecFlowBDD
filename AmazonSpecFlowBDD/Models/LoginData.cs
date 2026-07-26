namespace AmazonSpecFlowBDD.Models;

public sealed class LoginData
{
    public string TestCaseId { get; init; } = string.Empty;
    public string RunMode { get; init; } = "YES";
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string ExpectedResult { get; init; } = string.Empty;
    public string ExpectedMessage { get; init; } = string.Empty;
}
