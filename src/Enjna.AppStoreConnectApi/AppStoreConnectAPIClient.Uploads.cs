using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    private static readonly TimeSpan UploadTimeout = TimeSpan.FromMinutes(30);

    // Apple decides how large a part of a file is, so no fixed time is enough for one on a slow
    // connection. This is how long an upload may go without sending anything.
    internal TimeSpan UploadStallTimeout { get; set; } = TimeSpan.FromMinutes(5);

    private HttpClient? _uploadHttpClient;

    /// <summary>
    /// Uploads an asset's bytes to the upload operations that App Store Connect returned when you
    /// reserved the asset. Commit the upload afterwards by patching the reserved resource with
    /// <c>uploaded</c> set to <c>true</c>. Where the resource's update request also takes a
    /// <c>sourceFileChecksum</c>, such as an App Review screenshot, send the checksum from
    /// <see cref="ComputeSourceFileChecksum"/> with it. The v2 in-app purchase and subscription
    /// images, the Game Center images, and the images and videos of the asset library take no checksum.
    /// </summary>
    /// <remarks>
    /// The parts go one after another, and the first that fails throws. Until you commit the upload,
    /// you can call this again with the operations that failed. The URLs in them expire.
    /// </remarks>
    /// <param name="uploadOperations">The upload operations from the reservation response.</param>
    /// <param name="fileData">The bytes of the whole, unsplit asset file.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once every part uploaded successfully.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the upload operations or the file data are <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when an upload operation has no URL, has a URL or HTTP method this client can't use, has a request header carrying a control character, or its byte range falls outside the file.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating a part could not be uploaded.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/uploading-assets-to-app-store-connect"/>
    public async Task UploadAssetAsync(
        IEnumerable<UploadOperation> uploadOperations,
        byte[] fileData,
        CancellationToken cancellationToken = default)
    {
        if (uploadOperations is null)
        {
            throw new ArgumentNullException(nameof(uploadOperations));
        }

        if (fileData is null)
        {
            throw new ArgumentNullException(nameof(fileData));
        }

        var operations = uploadOperations as IReadOnlyList<UploadOperation> ?? uploadOperations.ToList();
        var parts = new (Uri Url, HttpMethod Method, UploadOperationHeader[] Headers, int Offset, int Length)[operations.Count];

        for (var index = 0; index < operations.Count; index++)
        {
            var operation = operations[index];

            var (url, method, headers) = ReadUploadTarget(
                operation.Url,
                operation.Method,
                operation.RequestHeaders,
                nameof(uploadOperations));

            var offset = operation.Offset ?? 0;
            var length = operation.Length ?? fileData.Length - offset;

            if (offset < 0 || length < 0 || (long)offset + length > fileData.Length)
            {
                throw new ArgumentException(
                    $"The upload operation covers bytes {offset} to {(long)offset + length}, which falls outside the {fileData.Length} byte file.",
                    nameof(uploadOperations));
            }

            parts[index] = (url, method, headers, offset, length);
        }

        foreach (var (url, method, headers, offset, length) in parts)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(UploadTimeout);

            await SendUploadPartAsync(
                    url,
                    method,
                    headers,
                    new ByteArrayContent(fileData, offset, length),
                    timeout,
                    cancellationToken)
                .ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Uploads a file of any size, such as a build, to the upload operations that App Store Connect
    /// returned when you reserved it. Each part goes from the stream to Apple as it is read, so the
    /// file doesn't have to fit in memory. Commit the upload afterwards by patching the reserved
    /// resource with <c>uploaded</c> set to <c>true</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The parts go one after another, and the first that fails throws. Until you commit the upload,
    /// you can call this again with only the operations that failed. To know which those are, pass
    /// the operations one at a time. They expire at
    /// <see cref="DeliveryFileUploadOperation.Expiration"/>, and then you have to start over.
    /// </para>
    /// <para>
    /// The offsets of the operations count from the start of the stream, wherever its position is.
    /// This moves the position, so nothing else may use the stream until the task completes. The
    /// stream stays open, and you dispose it.
    /// </para>
    /// <para>
    /// A part can take as long as it needs. Only an upload that sends nothing for five minutes stops.
    /// </para>
    /// </remarks>
    /// <param name="uploadOperations">The upload operations from the reservation response, or the ones to send again.</param>
    /// <param name="file">The whole, unsplit file, as a stream that can seek, such as the one <see cref="File.OpenRead"/> returns.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once every part uploaded successfully.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the upload operations or the file are <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when the stream can't seek or can't be read, or an upload operation has no URL, has a URL or HTTP method this client can't use, has a request header carrying a control character, or its byte range falls outside the file. Nothing is sent then.</exception>
    /// <exception cref="TaskCanceledException">Thrown when the token is canceled, or, with a <see cref="TimeoutException"/> inside, when the upload stopped making progress.</exception>
    /// <exception cref="HttpRequestException">Thrown when the connection breaks, which can also happen when a part is refused before all of it is sent, or when the file can't be read, with the <see cref="IOException"/> inside.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating a part could not be uploaded.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/uploading-assets-to-app-store-connect"/>
    public async Task UploadFileAsync(
        IEnumerable<DeliveryFileUploadOperation> uploadOperations,
        Stream file,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(uploadOperations);
        ArgumentNullException.ThrowIfNull(file);

        if (!file.CanSeek || !file.CanRead)
        {
            throw new ArgumentException("The file has to be a stream that can be read and can seek.", nameof(file));
        }

        var fileLength = file.Length;
        var parts = new List<(Uri Url, HttpMethod Method, UploadOperationHeader[] Headers, long Offset, long Length)>();

        foreach (var operation in uploadOperations)
        {
            var (url, method, headers) = ReadUploadTarget(
                operation.Url,
                operation.Method,
                operation.RequestHeaders,
                nameof(uploadOperations));

            var offset = operation.Offset ?? 0;
            var length = operation.Length ?? fileLength - offset;

            if (offset < 0 || length < 0 || length > fileLength - offset)
            {
                throw new ArgumentException(
                    $"The upload operation covers {length} bytes from byte {offset}, which falls outside the {fileLength} byte file.",
                    nameof(uploadOperations));
            }

            parts.Add((url, method, headers, offset, length));
        }

        foreach (var (url, method, headers, offset, length) in parts)
        {
            using var stall = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            stall.CancelAfter(UploadStallTimeout);

            using var content = new UploadPartContent(
                file,
                offset,
                length,
                () => stall.CancelAfter(UploadStallTimeout),
                stall.Token);

            try
            {
                await SendUploadPartAsync(url, method, headers, content, stall, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                // A request that fails can end before its content stops reading, and the caller may
                // send the part again from the same stream.
                stall.Cancel();
                await content.Copying.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            }
        }
    }

    private async Task SendUploadPartAsync(
        Uri url,
        HttpMethod method,
        UploadOperationHeader[] headers,
        HttpContent content,
        CancellationTokenSource timeout,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, url);
        request.Content = content;

        foreach (var header in headers)
        {
            if (header.Name is null)
            {
                continue;
            }

            if (!request.Headers.TryAddWithoutValidation(header.Name, header.Value))
            {
                content.Headers.TryAddWithoutValidation(header.Name, header.Value);
            }
        }

        try
        {
            using var response = await GetUploadHttpClient().SendAsync(request, timeout.Token).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw await CreateApiExceptionAsync(response, null, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException exception) when (timeout.IsCancellationRequested)
        {
            // The same exceptions HttpClient throws for a canceled token and for its own timeout.
            throw cancellationToken.IsCancellationRequested
                ? new TaskCanceledException(exception.Message, exception, cancellationToken)
                : new TaskCanceledException(
                    "The upload of a part timed out.",
                    new TimeoutException(exception.Message, exception),
                    timeout.Token);
        }
    }

    private static (Uri Url, HttpMethod Method, UploadOperationHeader[] Headers) ReadUploadTarget(
        string? operationUrl,
        string? operationMethod,
        UploadOperationHeader[]? requestHeaders,
        string parameterName)
    {
        if (operationUrl is null)
        {
            throw new ArgumentException("An upload operation is missing its URL.", parameterName);
        }

        if (!Uri.TryCreate(operationUrl, UriKind.Absolute, out var url)
            || (url.Scheme != Uri.UriSchemeHttp && url.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException(
                $"An upload operation has a URL that isn't an absolute HTTP URL: \"{operationUrl}\".",
                parameterName);
        }

        HttpMethod method;

        if (string.IsNullOrEmpty(operationMethod))
        {
            method = HttpMethod.Put;
        }
        else
        {
            try
            {
                method = new HttpMethod(operationMethod);
            }
            catch (FormatException exception)
            {
                throw new ArgumentException(
                    $"An upload operation has an invalid HTTP method: \"{operationMethod}\".",
                    parameterName,
                    exception);
            }
        }

        var headers = requestHeaders ?? Array.Empty<UploadOperationHeader>();

        foreach (var header in headers)
        {
            ValidateUploadHeader(header, parameterName);
        }

        return (url, method, headers);
    }

    /// <summary>
    /// Rejects an upload header whose name or value carries a control character. The headers come
    /// from the reservation response rather than from the caller, and they are written to the wire
    /// without validation, so a carriage return or line feed in a value would end the header and
    /// start another one — letting a tampered or proxied reservation response inject arbitrary
    /// headers into the upload request.
    /// </summary>
    /// <param name="header">The header to validate.</param>
    /// <param name="parameterName">The name of the public parameter the header arrived through.</param>
    /// <exception cref="ArgumentException">Thrown when the name or the value carries a control character.</exception>
    private static void ValidateUploadHeader(UploadOperationHeader? header, string parameterName)
    {
        if (header is null)
        {
            return;
        }

        if (ContainsControlCharacter(header.Name))
        {
            throw new ArgumentException(
                "An upload operation has a request header whose name carries a control character.",
                parameterName);
        }

        if (ContainsControlCharacter(header.Value))
        {
            throw new ArgumentException(
                $"The upload operation request header \"{header.Name}\" has a value that carries a control character.",
                parameterName);
        }
    }

    private static bool ContainsControlCharacter(string? value)
    {
        if (value is null)
        {
            return false;
        }

        foreach (var character in value)
        {
            if (char.IsControl(character) && character != '\t')
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Computes the checksum that commits the upload of an asset whose update request takes a
    /// <c>sourceFileChecksum</c>: the MD5 of the whole, unsplit asset file, as a lowercase
    /// hexadecimal string.
    /// </summary>
    /// <param name="fileData">The bytes of the whole, unsplit asset file.</param>
    /// <returns>The lowercase hexadecimal MD5 of the file.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the file data is <c>null</c>.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/uploading-assets-to-app-store-connect"/>
    public static string ComputeSourceFileChecksum(byte[] fileData)
    {
        if (fileData is null)
        {
            throw new ArgumentNullException(nameof(fileData));
        }

        return Convert.ToHexString(MD5.HashData(fileData)).ToLowerInvariant();
    }

    private HttpClient GetUploadHttpClient()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        return _uploadHttpClient ??= new HttpClient(new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        })
        {
            // Each request brings its own.
            Timeout = Timeout.InfiniteTimeSpan
        };
    }
}
