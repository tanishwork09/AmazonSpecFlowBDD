using AmazonSpecFlowBDD.Api.Configuration;
using RestSharp;

namespace AmazonSpecFlowBDD.Api.Clients;

public sealed class RestApiClient : IRestApiClient, IDisposable
{
    private readonly RestClient _client;
    private bool _disposed;

    public RestApiClient(ApiSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (!Uri.TryCreate(
                settings.BaseUrl,
                UriKind.Absolute,
                out _))
        {
            throw new ArgumentException(
                $"API BaseUrl is invalid: {settings.BaseUrl}",
                nameof(settings));
        }

        if (settings.TimeoutSeconds <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(settings),
                "API TimeoutSeconds must be greater than zero.");
        }

        var options = new RestClientOptions(settings.BaseUrl)
        {
            Timeout = TimeSpan.FromSeconds(
                settings.TimeoutSeconds)
        };

        _client = new RestClient(options);
    }

    public Task<RestResponse<TResponse>> ExecuteAsync<TResponse>(
        RestRequest request,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(request);

        return _client.ExecuteAsync<TResponse>(
            request,
            cancellationToken);
    }

    public Task<RestResponse> ExecuteAsync(
        RestRequest request,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(request);

        return _client.ExecuteAsync(
            request,
            cancellationToken);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _client.Dispose();
        _disposed = true;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(
                nameof(RestApiClient));
        }
    }
}
