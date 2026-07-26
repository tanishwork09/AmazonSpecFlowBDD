namespace AmazonSpecFlowBDD.Api.Endpoints;

public static class AmazonHttpEndpoints
{
    // Amazon home page:
    // https://www.amazon.in/
    public const string HomePage = "/";

    // Amazon search page:
    // https://www.amazon.in/s?k=mechanical+keyboard
    public const string SearchPage = "/s";

    // Invalid page used for negative testing.
    public const string InvalidPage =
        "/this-page-does-not-exist-123456";
}