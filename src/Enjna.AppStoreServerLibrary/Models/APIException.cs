using System;
using Enjna.AppStoreServerLibrary.Models.Enums;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// An exception that indicates an App Store Server API error response.
/// </summary>
public sealed class APIException : Exception
{
    /// <summary>
    /// The HTTP status code of the response.
    /// </summary>
    public int HttpStatusCode { get; }

    /// <summary>
    /// The raw numeric error code from the API response, if available.
    /// </summary>
    public long? RawApiError { get; }

    /// <summary>
    /// The API error code, if it maps to a known <see cref="APIError"/> value.
    /// </summary>
    public APIError? ApiError { get; }

    /// <summary>
    /// The error message from the API response, if available.
    /// </summary>
    public string? ErrorMessage { get; }

    /// <summary>
    /// How long the API asked you to wait before retrying, from the response's <c>Retry-After</c>
    /// header. Apple sends the time to retry at, and this is what was left of it when the response
    /// was read. It is <c>null</c> when the response had no such time, which is the usual case
    /// outside <c>429 Too Many Requests</c>.
    /// </summary>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/identifying-rate-limits"/>
    public TimeSpan? RetryAfter { get; }

    public APIException(int httpStatusCode, long? rawApiError = null, APIError? apiError = null, string? errorMessage = null)
        : base(errorMessage ?? $"App Store Server API error: HTTP {httpStatusCode}")
    {
        HttpStatusCode = httpStatusCode;
        RawApiError = rawApiError;
        ApiError = apiError;
        ErrorMessage = errorMessage;
    }

    /// <summary>
    /// Creates a new App Store Server API exception that says how long to wait before retrying.
    /// </summary>
    /// <param name="httpStatusCode">The HTTP status code of the response.</param>
    /// <param name="rawApiError">The raw numeric error code from the API response, if available.</param>
    /// <param name="apiError">The API error code, if it maps to a known <see cref="APIError"/> value.</param>
    /// <param name="errorMessage">The error message from the API response, if available.</param>
    /// <param name="retryAfter">How long the API asked you to wait before retrying, if available.</param>
    public APIException(int httpStatusCode, long? rawApiError, APIError? apiError, string? errorMessage, TimeSpan? retryAfter)
        : this(httpStatusCode, rawApiError, apiError, errorMessage)
    {
        RetryAfter = retryAfter;
    }
}
