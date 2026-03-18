namespace AbhaMicroservice.Application.Interfaces.Infrastructure;

public interface IAbdmHttpClient
{
    Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest payload, string? userBearerToken = null, CancellationToken cancellationToken = default);
    Task<TResponse> GetAsync<TResponse>(string endpoint, string? userBearerToken = null, CancellationToken cancellationToken = default);
    Task<byte[]> GetBytesAsync(string endpoint, string? userBearerToken = null, CancellationToken cancellationToken = default);
}
