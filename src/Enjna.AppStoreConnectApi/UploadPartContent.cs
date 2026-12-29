using System;
using System.Buffers;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Enjna.AppStoreConnectApi;

/// <summary>
/// One part of a file, copied from the stream to the request a chunk at a time.
/// </summary>
internal sealed class UploadPartContent : HttpContent
{
    private const int ChunkSize = 81920;

    private readonly Stream _file;
    private readonly long _offset;
    private readonly long _length;
    private readonly Action _onProgress;
    private readonly CancellationToken _stop;

    public UploadPartContent(Stream file, long offset, long length, Action onProgress, CancellationToken stop)
    {
        _file = file;
        _offset = offset;
        _length = length;
        _onProgress = onProgress;
        _stop = stop;
    }

    /// <summary>
    /// Completes once nothing reads the file any more.
    /// </summary>
    public Task Copying { get; private set; } = Task.CompletedTask;

    // Without a length, HttpClient would send the part in chunked encoding.
    protected override bool TryComputeLength(out long length)
    {
        length = _length;
        return true;
    }

    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
        SerializeToStreamAsync(stream, context, CancellationToken.None);

    protected override Task SerializeToStreamAsync(
        Stream stream,
        TransportContext? context,
        CancellationToken cancellationToken) => Copying = CopyAsync(stream, cancellationToken);

    private async Task CopyAsync(Stream stream, CancellationToken cancellationToken)
    {
        // The token HttpClient passes no longer follows ours once the request has failed.
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _stop);
        var buffer = ArrayPool<byte>.Shared.Rent(ChunkSize);

        try
        {
            // HttpClient can ask for the content again, after a redirect for example.
            _file.Position = _offset;

            for (var remaining = _length; remaining > 0;)
            {
                var chunk = buffer.AsMemory(0, (int)Math.Min(buffer.Length, remaining));
                var read = await _file.ReadAsync(chunk, stop.Token).ConfigureAwait(false);

                if (read == 0)
                {
                    throw new EndOfStreamException("The file ended before the part did.");
                }

                await stream.WriteAsync(chunk[..read], stop.Token).ConfigureAwait(false);
                remaining -= read;
                _onProgress();
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
}
