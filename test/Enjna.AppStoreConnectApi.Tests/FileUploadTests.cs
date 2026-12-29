using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Xunit;

namespace Enjna.AppStoreConnectApi.Tests;

public class FileUploadTests
{
    private const long FileLength = 5_000_000_000;

    private static readonly FieldInfo UploadHttpClientField =
        typeof(AppStoreConnectAPIClient).GetField("_uploadHttpClient", BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException(
            "AppStoreConnectAPIClient no longer has an _uploadHttpClient field to redirect uploads with.");

    [Fact]
    public async Task SendsPartsWhoseOffsetsDoNotFitAnInt()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueEmpty(HttpStatusCode.OK)
            .EnqueueEmpty(HttpStatusCode.OK)
            .EnqueueEmpty(HttpStatusCode.OK);
        var file = new FakeFile(FileLength);

        await CreateClient(handler).UploadFileAsync(
            [
                Part("one", 0, 5),
                new DeliveryFileUploadOperation
                {
                    Method = "PUT",
                    Url = "https://upload.example.com/two",
                    Offset = int.MaxValue + 3L,
                    Length = 6,
                    RequestHeaders =
                    [
                        new UploadOperationHeader { Name = "Content-Type", Value = "application/octet-stream" },
                        new UploadOperationHeader { Name = "x-part", Value = "2" }
                    ]
                },
                Part("three", FileLength - 4, 4)
            ],
            file,
            TestContext.Current.CancellationToken);

        handler.AssertAllResponsesConsumed();
        Assert.Equal(
            ["https://upload.example.com/one", "https://upload.example.com/two", "https://upload.example.com/three"],
            handler.CapturedRequests.Select(request => request.RequestUri!.ToString()));
        Assert.Equal(
            [FakeFile.Text(0, 5), FakeFile.Text(int.MaxValue + 3L, 6), FakeFile.Text(FileLength - 4, 4)],
            handler.CapturedRequestBodies.Select(body => body!));
        Assert.Equal([5, 6, 4], handler.CapturedRequests.Select(request => request.Content!.Headers.ContentLength!.Value));

        var second = handler.CapturedRequests[1];
        Assert.Equal(HttpMethod.Put, second.Method);
        Assert.Equal("application/octet-stream", second.Content!.Headers.ContentType!.MediaType);
        Assert.Equal("2", Assert.Single(second.Headers.GetValues("x-part")));
        Assert.All(handler.CapturedRequests, request => Assert.Null(request.Headers.Authorization));
    }

    [Fact]
    public async Task SendsAPartThatDoesNotFitAnArrayWithoutBufferingIt()
    {
        const long length = int.MaxValue + 1000L;
        var handler = new CopyingHandler();

        await CreateClient(handler).UploadFileAsync(
            [Part("large", 10, length)],
            new FakeFile(FileLength, writesContent: false),
            TestContext.Current.CancellationToken);

        Assert.Equal(length, handler.ContentLength);
        Assert.Equal(length, handler.Received);
        Assert.InRange(handler.LargestWrite, 1, 1024 * 1024);
    }

    [Fact]
    public async Task SendsTheWholeFileWithPutWhenAnOperationOmitsItsMethodAndRange()
    {
        var handler = new TestHttpMessageHandler().EnqueueEmpty(HttpStatusCode.OK);
        var file = new FakeFile(12) { Position = 12 };

        await CreateClient(handler).UploadFileAsync(
            [new DeliveryFileUploadOperation { Url = "https://upload.example.com/whole" }],
            file,
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal(FakeFile.Text(0, 12), handler.CapturedRequestBody);
    }

    [Fact]
    public async Task SendsAFailedPartAgainFromTheSameStream()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueEmpty(HttpStatusCode.OK)
            .EnqueueJson("Try again.", HttpStatusCode.ServiceUnavailable)
            .EnqueueEmpty(HttpStatusCode.OK);
        var client = CreateClient(handler);
        var file = new FakeFile(20);
        DeliveryFileUploadOperation[] operations = [Part("one", 0, 10), Part("two", 10, 10)];

        var exception = await Assert.ThrowsAsync<APIException>(
            () => client.UploadFileAsync(operations, file, TestContext.Current.CancellationToken));
        Assert.Equal(503, exception.HttpStatusCode);
        Assert.Equal("Try again.", exception.ResponseBody);
        Assert.False(file.IsDisposed);

        await client.UploadFileAsync([operations[1]], file, TestContext.Current.CancellationToken);

        handler.AssertAllResponsesConsumed();
        Assert.Equal("https://upload.example.com/two", handler.CapturedRequest!.RequestUri!.ToString());
        Assert.Equal(FakeFile.Text(10, 10), handler.CapturedRequestBody);
        Assert.False(file.IsDisposed);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task RefusesAStreamItCannotUseBeforeSendingAnything(bool canSeek, bool canRead)
    {
        var handler = new TestHttpMessageHandler();
        var file = new FakeFile(20, canSeek: canSeek, canRead: canRead);

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => CreateClient(handler).UploadFileAsync([Part("one", 0, 10)], file, TestContext.Current.CancellationToken));

        Assert.Equal("file", exception.ParamName);
        Assert.Empty(handler.CapturedRequests);
    }

    [Theory]
    [InlineData(-1L, 5L)]
    [InlineData(0L, -5L)]
    [InlineData(16L, 5L)]
    [InlineData(21L, null)]
    [InlineData(1L, long.MaxValue)]
    public async Task SendsNothingWhenALaterPartFallsOutsideTheFile(long offset, long? length)
    {
        var handler = new TestHttpMessageHandler();

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => CreateClient(handler).UploadFileAsync(
            [Part("one", 0, 10), Part("two", offset, length)],
            new FakeFile(20),
            TestContext.Current.CancellationToken));

        Assert.Equal("uploadOperations", exception.ParamName);
        Assert.Empty(handler.CapturedRequests);
    }

    [Theory]
    [InlineData(null, "PUT", null)]
    [InlineData("ftp://upload.example.com/one", "PUT", null)]
    [InlineData("https://upload.example.com/one", "PU T", null)]
    [InlineData("https://upload.example.com/one", "PUT", "a\r\nX-Injected: yes")]
    public async Task RefusesAnUnusableOperation(string? url, string method, string? headerValue)
    {
        var handler = new TestHttpMessageHandler();
        var operation = new DeliveryFileUploadOperation
        {
            Url = url,
            Method = method,
            RequestHeaders = [new UploadOperationHeader { Name = "x-part", Value = headerValue }]
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateClient(handler).UploadFileAsync([operation], new FakeFile(20), TestContext.Current.CancellationToken));

        Assert.Empty(handler.CapturedRequests);
    }

    /// <summary>
    /// The part takes about 30 times 50 milliseconds, which is more than the limit of one second.
    /// </summary>
    [Fact]
    public async Task LetsAPartTakeLongerThanTheLimitWhileItMakesProgress()
    {
        var handler = new CopyingHandler { DelayOfEachWrite = TimeSpan.FromMilliseconds(50) };
        var client = CreateClient(handler);
        client.UploadStallTimeout = TimeSpan.FromSeconds(1);
        const long length = 30 * 1024 * 1024;

        await client.UploadFileAsync(
            [Part("slow", 0, length)],
            new FakeFile(length, writesContent: false, largestRead: 1024 * 1024 / 16),
            TestContext.Current.CancellationToken);

        Assert.Equal(length, handler.Received);
        Assert.True(handler.Elapsed > client.UploadStallTimeout);
    }

    [Fact]
    public async Task StopsAPartThatMakesNoProgress()
    {
        var client = CreateClient(new CopyingHandler { DelayOfEachWrite = Timeout.InfiniteTimeSpan });
        client.UploadStallTimeout = TimeSpan.FromMilliseconds(50);

        var exception = await Assert.ThrowsAsync<TaskCanceledException>(
            () => client.UploadFileAsync([Part("stuck", 0, 10)], new FakeFile(20), TestContext.Current.CancellationToken));

        Assert.IsType<TimeoutException>(exception.InnerException);
    }

    [Fact]
    public async Task StopsWhenTheCallerCancels()
    {
        var client = CreateClient(new CopyingHandler { DelayOfEachWrite = Timeout.InfiniteTimeSpan });
        using var source = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var upload = client.UploadFileAsync([Part("one", 0, 10)], new FakeFile(20), source.Token);

        await source.CancelAsync();

        var exception = await Assert.ThrowsAsync<TaskCanceledException>(() => upload);
        Assert.Equal(source.Token, exception.CancellationToken);
        Assert.IsNotType<TimeoutException>(exception.InnerException);
    }

    /// <summary>
    /// A connection can break while the part is still being read. If the read went on, it would move
    /// the position under the next call.
    /// </summary>
    [Fact]
    public async Task StopsReadingTheFileBeforeItThrows()
    {
        var handler = new CopyingHandler { DelayOfEachWrite = TimeSpan.FromMilliseconds(20), BreaksWhileCopying = true };
        var file = new FakeFile(FileLength) { DelayOfEachRead = TimeSpan.FromMilliseconds(500) };

        await Assert.ThrowsAsync<HttpRequestException>(
            () => CreateClient(handler).UploadFileAsync([Part("one", 0, FileLength)], file, TestContext.Current.CancellationToken));

        Assert.False(file.IsReading);
    }

    private static DeliveryFileUploadOperation Part(string name, long offset, long? length)
    {
        return new DeliveryFileUploadOperation
        {
            Method = "PUT",
            Url = "https://upload.example.com/" + name,
            Offset = offset,
            Length = length
        };
    }

    private static AppStoreConnectAPIClient CreateClient(HttpMessageHandler uploadHandler)
    {
        var client = TestUtilities.CreateClient(new TestHttpMessageHandler());

        // Redirect the library's own upload client, not the one API calls go through.
        UploadHttpClientField.SetValue(client, new HttpClient(uploadHandler) { Timeout = Timeout.InfiniteTimeSpan });

        return client;
    }

    /// <summary>
    /// A file of any length that takes no space. The letter at each offset follows from the offset.
    /// </summary>
    private sealed class FakeFile(
        long length,
        bool canSeek = true,
        bool canRead = true,
        bool writesContent = true,
        int largestRead = int.MaxValue) : Stream
    {
        public bool IsDisposed { get; private set; }

        /// <summary>
        /// How long a read takes. Like a read from a disk that is under way, it can't be canceled.
        /// </summary>
        public TimeSpan DelayOfEachRead { get; init; }

        public bool IsReading { get; private set; }

        public override bool CanRead => canRead;

        public override bool CanSeek => canSeek;

        public override bool CanWrite => false;

        public override long Length => length;

        public override long Position { get; set; }

        public static string Text(long offset, int count)
        {
            return string.Concat(Enumerable.Range(0, count).Select(index => LetterAt(offset + index)));
        }

        public override int Read(Span<byte> buffer)
        {
            var count = (int)Math.Min(Math.Min(buffer.Length, largestRead), length - Position);

            for (var index = 0; writesContent && index < count; index++)
            {
                buffer[index] = (byte)LetterAt(Position + index);
            }

            Position += count;
            return count;
        }

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            IsReading = true;

            if (DelayOfEachRead != TimeSpan.Zero)
            {
                await Task.Delay(DelayOfEachRead, CancellationToken.None);
            }

            var read = Read(buffer.Span);
            IsReading = false;

            return read;
        }

        public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override void Flush() => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            IsDisposed = true;
            base.Dispose(disposing);
        }

        private static char LetterAt(long offset) => (char)('a' + offset % 26);
    }

    /// <summary>
    /// Copies the content the way a connection does, without keeping it.
    /// </summary>
    private sealed class CopyingHandler : HttpMessageHandler
    {
        public TimeSpan DelayOfEachWrite { get; init; }

        public bool BreaksWhileCopying { get; init; }

        public long? ContentLength { get; private set; }

        public long Received { get; private set; }

        public int LargestWrite { get; private set; }

        public TimeSpan Elapsed { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var started = DateTime.UtcNow;
            ContentLength = request.Content!.Headers.ContentLength;
            var copying = request.Content.CopyToAsync(new Connection(this), cancellationToken);

            if (BreaksWhileCopying)
            {
                await Task.Delay(100, cancellationToken);
                throw new HttpRequestException("The connection broke.");
            }

            await copying;
            Elapsed = DateTime.UtcNow - started;

            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        private sealed class Connection(CopyingHandler handler) : MemoryStream
        {
            private int _writes;

            public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
            {
                // Waiting on every write of a large part would take the test too long.
                if (handler.DelayOfEachWrite != TimeSpan.Zero && _writes++ % 16 == 0)
                {
                    await Task.Delay(handler.DelayOfEachWrite, cancellationToken);
                }

                handler.Received += buffer.Length;
                handler.LargestWrite = Math.Max(handler.LargestWrite, buffer.Length);
            }
        }
    }
}
