using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace BungieNet.Api;

public abstract class BungieClientBase : IDisposable
{
	private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions()
	{
		MaxDepth = 128,
		WriteIndented = false,

		// e.g. Application has "scope" defined as "integer"/"int64" but returns it as a string.
		NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
	};

	private bool _disposed;
	private readonly HttpClient _httpClient;
	private readonly string _apiKey;
	private string? _bearerToken;


	private protected BungieClientBase(IBungieApiKey apiKey, IOptions<BungieClientOptions>? options)
	{
		ArgumentNullException.ThrowIfNull(apiKey);
		if (apiKey.Value == "")
			throw new ArgumentException("API key value cannot be an empty string.", nameof(apiKey) + "." + nameof(apiKey.Value));

		_httpClient = new HttpClient();
		_apiKey = apiKey.Value;

		options ??= new BungieClientOptions();

		long timeoutMilliseconds = options.Value.TimeoutMilliseconds;
		if (timeoutMilliseconds is < 0)
			throw new BungieClientException("Timeout cannot be negative.");

		if (timeoutMilliseconds > 0)
			_httpClient.Timeout = TimeSpan.FromMilliseconds(timeoutMilliseconds);
	}


	public void SetBearerToken(string bearerToken)
	{
		ArgumentNullException.ThrowIfNull(bearerToken);
		if (string.IsNullOrEmpty(bearerToken))
			throw new ArgumentException("Bearer token cannot be an empty string.", nameof(bearerToken));

		_bearerToken = bearerToken;
	}

	public void ClearBearerToken()
	{
		_bearerToken = null;
	}

	internal Uri GetEndpointUri(BungieEndpointBase endpointBase, PathPart[] pathParts, IEnumerable<QueryStringItem>? queryStringItems = null)
	{
		ArgumentNullException.ThrowIfNull(pathParts);
		if (pathParts.Length == 0)
			throw new ArgumentException("No endpoint path.");

		UriBuilder builder = new UriBuilder(
			endpointBase switch
			{
				BungieEndpointBase.Destiny1 => Constants.BaseUriD1,
				BungieEndpointBase.Stats => Constants.BaseUriStats,
				_ => Constants.BaseUri
			});

		builder.Path += string.Join("", pathParts);

		if (queryStringItems != null && queryStringItems.Any())
		{
			StringBuilder queryString = new StringBuilder();

			foreach (QueryStringItem queryStringItem in queryStringItems)
			{
				queryString.Append(WebUtility.UrlEncode(queryStringItem.Name)).Append('=');
				string value = queryStringItem.Value;
				if (queryStringItem.EncodeValue)
					value = WebUtility.UrlEncode(value);
				queryString.Append(value).Append('&');
			}

			if (queryString.Length > 0 && queryString[^1] == '&')
				queryString.Length--;

			builder.Query = queryString.ToString();
		}

		return builder.Uri;
	}

	protected async Task<TResponse> SendAsync<TResponse>(HttpMethod httpMethod, Uri requestUri, object? requestBody, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(httpMethod);
		ArgumentNullException.ThrowIfNull(requestUri);

		return await SendAsync<TResponse>(httpMethod, requestUri, requestBody, 1, cancellationToken).ConfigureAwait(false);
	}

	private async Task<TResponse> SendAsync<TResponse>(HttpMethod httpMethod, Uri requestUri, object? requestBody, int redirectsRemaining, CancellationToken cancellationToken)
	{
		ObjectDisposedException.ThrowIf(_disposed, typeof(BungieClient));

		HttpContent? requestContent = requestBody is not null ? JsonContent.Create(requestBody, options: SerializerOptions) : null;

		using HttpRequestMessage request = CreateRequestMessage(httpMethod, requestUri, requestContent);

		using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

		if (response.StatusCode.IsRedirectCode())
		{
			if (redirectsRemaining == 0)
				throw new BungieClientException("Too many redirects.");

			if (response.Headers.Location is not { } location)
				throw new BungieClientException("Redirect is missing the Location header.");

			return await SendAsync<TResponse>(httpMethod, response.Headers.Location, requestContent, redirectsRemaining - 1, cancellationToken).ConfigureAwait(false);
		}

		using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
		ApiResponse<TResponse>? apiResponse = await JsonSerializer.DeserializeAsync<ApiResponse<TResponse>>(stream, options: SerializerOptions, cancellationToken: cancellationToken).ConfigureAwait(false);

		if (apiResponse is null)
			throw new BungieClientException("API returned a 'null' token.");  // Shouldn't ever happen.

		if (apiResponse.ErrorCode > Exceptions.PlatformErrorCodes.Success)
			throw new BungieException(apiResponse.ErrorCode, apiResponse.ErrorStatus, apiResponse.Message, apiResponse.MessageData);

		if (apiResponse.Response is not { } result)
			throw new BungieClientException("API returned success but the response was null.");

		return result;
	}

	private HttpRequestMessage CreateRequestMessage(HttpMethod method, Uri uri, HttpContent? content)
	{
		HttpRequestMessage request = new HttpRequestMessage()
		{
			Method = method,
			Headers =
			{
				{ "Accept", MediaTypeNames.Application.Json },
				{ "X-API-Key", _apiKey }
			},
			RequestUri = uri,
			Content = content
		};

		if (_bearerToken is not null)
			request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _bearerToken);

		return request;
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);

		if (!_disposed)
		{
			_httpClient.Dispose();
			_disposed = true;
		}
	}
}
