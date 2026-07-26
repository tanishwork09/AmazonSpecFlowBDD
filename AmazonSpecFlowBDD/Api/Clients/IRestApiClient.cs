using RestSharp;

namespace AmazonSpecFlowBDD.Api.Clients;

public interface IRestApiClient
{
    Task<RestResponse<TResponse>> ExecuteAsync<TResponse>(
        RestRequest request,
        CancellationToken cancellationToken = default);

    Task<RestResponse> ExecuteAsync(
        RestRequest request,
        CancellationToken cancellationToken = default);
}
