using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Xunit;

namespace Enjna.AppStoreConnectApi.Tests;

internal static class TestUtilities
{
    private const string ResourcePrefix = "Enjna.AppStoreConnectApi.Tests.Resources.";

    public const string BaseUrl = "https://api.appstoreconnect.apple.com";

    private const string ListResponse =
        """{"data":[{"type":"things","id":"first"}],"links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}""";

    public const string KeyId = "testKeyId";

    public const string IssuerId = "99b16628-15e4-4668-972b-eeff55eeff55";

    public static string ReadResourceAsString(string path)
    {
        var resourceName = ResourcePrefix + path;
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            throw new FileNotFoundException($"Embedded resource not found: {resourceName}");
        }

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public static byte[] ReadResourceAsBytes(string path)
    {
        var resourceName = ResourcePrefix + path;
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            throw new FileNotFoundException($"Embedded resource not found: {resourceName}");
        }

        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return ms.ToArray();
    }

    public static string GetSigningKey()
    {
        return ReadResourceAsString("certs.testSigningKey.p8");
    }

    public static (AppStoreConnectAPIClient Client, TestHttpMessageHandler Handler) GetClientWithJson(
        string? resourcePath,
        HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var handler = new TestHttpMessageHandler();
        if (resourcePath is not null)
        {
            handler.EnqueueJson(ReadResourceAsString(resourcePath), statusCode);
        }
        else
        {
            handler.EnqueueEmpty(statusCode);
        }

        return (CreateClient(handler), handler);
    }

    public static (AppStoreConnectAPIClient Client, TestHttpMessageHandler Handler) GetClientWithBody(
        string body,
        HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var handler = new TestHttpMessageHandler();
        handler.EnqueueJson(body, statusCode);
        return (CreateClient(handler), handler);
    }

    public static AppStoreConnectAPIClient CreateClient(TestHttpMessageHandler handler)
    {
        return new AppStoreConnectAPIClient(
            GetSigningKey(),
            KeyId,
            IssuerId,
            new HttpClient(handler));
    }

    /// <summary>
    /// Asserts that a captured request body is the same JSON as the expected one, ignoring member
    /// order and whitespace, so a test can compare against Apple's example payloads verbatim.
    /// </summary>
    public static void AssertJsonEquivalent(string expected, string? actual)
    {
        Assert.NotNull(actual);

        var expectedNode = JsonNode.Parse(expected);
        var actualNode = JsonNode.Parse(actual);

        Assert.True(
            JsonNode.DeepEquals(expectedNode, actualNode),
            $"Expected {expectedNode!.ToJsonString()} but the request sent {actualNode!.ToJsonString()}.");
    }

    /// <summary>
    /// Asserts the method and path of the last request, and that its body is the JSON of a fixture.
    /// </summary>
    public static void AssertSent(TestHttpMessageHandler handler, HttpMethod method, string path, string expectedBodyResource)
    {
        AssertSentJson(handler, method, path, ReadResourceAsString(expectedBodyResource));
    }

    /// <summary>
    /// Asserts the method, the path and the JSON body of the last request.
    /// </summary>
    public static void AssertSentJson(TestHttpMessageHandler handler, HttpMethod method, string path, string expectedBody)
    {
        Assert.Equal(method, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path, handler.CapturedRequest.RequestUri!.ToString());
        AssertJsonEquivalent(expectedBody, handler.CapturedRequestBody);
    }

    /// <summary>
    /// Asserts that a method reads a list from a route, and sends the paging limit of 5 that the
    /// test puts in its query.
    /// </summary>
    public static async Task AssertList<T>(
        string path,
        Func<AppStoreConnectAPIClient, CancellationToken, Task<ResourceListResponse<T>>> call) where T : class
    {
        var (client, handler) = GetClientWithBody(ListResponse);

        var response = await call(client, TestContext.Current.CancellationToken);

        Assert.Single(response.Data);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path + "?limit=5", handler.CapturedRequest.RequestUri!.ToString());
    }

    /// <summary>
    /// Asserts that a method reads one resource from a route.
    /// </summary>
    public static async Task AssertRead<T>(
        string path,
        Func<AppStoreConnectAPIClient, CancellationToken, Task<ResourceResponse<T>>> call) where T : class
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"things","id":"first"}}""");

        var response = await call(client, TestContext.Current.CancellationToken);

        Assert.NotNull(response.Data);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path, handler.CapturedRequest.RequestUri!.ToString());
    }

    /// <summary>
    /// Asserts that a method changes the relationship at a route, and which resources it names.
    /// </summary>
    public static async Task AssertLinkage(
        HttpMethod method,
        string path,
        string expectedBody,
        Func<AppStoreConnectAPIClient, CancellationToken, Task> call)
    {
        var (client, handler) = GetClientWithJson(null, HttpStatusCode.NoContent);

        await call(client, TestContext.Current.CancellationToken);

        AssertSentJson(handler, method, path, expectedBody);
    }

    /// <summary>
    /// Asserts that a method deletes the resource at a route, and sends no body.
    /// </summary>
    public static async Task AssertDelete(string path, Func<AppStoreConnectAPIClient, CancellationToken, Task> call)
    {
        var (client, handler) = GetClientWithJson(null, HttpStatusCode.NoContent);

        await call(client, TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Delete, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path, handler.CapturedRequest.RequestUri!.ToString());
        Assert.Null(handler.CapturedRequestBody);
    }
}
