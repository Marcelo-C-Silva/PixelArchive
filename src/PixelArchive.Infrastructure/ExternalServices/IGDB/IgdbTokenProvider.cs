using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using PixelArchive.Application.Interfaces;

namespace PixelArchive.Infrastructure.ExternalServices.IGDB;

/// <summary>Mantém o token da Twitch em memória e o renova antes de expirar.</summary>
public class IgdbTokenProvider(IHttpClientFactory httpFactory, IOptions<IgdbOptions> options, TimeProvider clock)
{
    private static readonly TimeSpan RenewalMargin = TimeSpan.FromMinutes(5);
    private readonly SemaphoreSlim _gate = new(1, 1);
    private string? _token;
    private DateTimeOffset _renewAt;

    /// <param name="rejected">Token recusado pela API, que não deve ser devolvido de novo.</param>
    public async Task<string> GetTokenAsync(string? rejected, CancellationToken ct)
    {
        await _gate.WaitAsync(ct);
        try
        {
            if (_token is not null && _token != rejected && clock.GetUtcNow() < _renewAt)
                return _token;

            var config = options.Value;
            if (string.IsNullOrWhiteSpace(config.ClientId) || string.IsNullOrWhiteSpace(config.ClientSecret))
                throw new CatalogUnavailableException("Configure IGDB:ClientId e IGDB:ClientSecret.");

            using var body = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = config.ClientId,
                ["client_secret"] = config.ClientSecret,
                ["grant_type"] = "client_credentials",
            });
            using var response = await httpFactory.CreateClient(IgdbClient.HttpClientName)
                .PostAsync("https://id.twitch.tv/oauth2/token", body, ct);
            if (!response.IsSuccessStatusCode)
                throw new CatalogUnavailableException($"A Twitch recusou a autenticação (HTTP {(int)response.StatusCode}).");

            var token = await response.Content.ReadFromJsonAsync<TokenResponse>(IgdbClient.Json, ct);
            if (string.IsNullOrEmpty(token?.AccessToken))
                throw new CatalogUnavailableException("A Twitch não devolveu um token.");

            _renewAt = clock.GetUtcNow() + TimeSpan.FromSeconds(token.ExpiresIn) - RenewalMargin;
            return _token = token.AccessToken;
        }
        finally
        {
            _gate.Release();
        }
    }

    private record TokenResponse(string? AccessToken, int ExpiresIn);
}
