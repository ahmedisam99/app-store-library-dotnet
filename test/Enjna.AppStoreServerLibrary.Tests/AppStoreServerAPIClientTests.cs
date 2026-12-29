using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreServerLibrary.Models;
using Enjna.AppStoreServerLibrary.Models.Enums;
using Xunit;

namespace Enjna.AppStoreServerLibrary.Tests;

public class AppStoreServerAPIClientTests
{
    private const string KeyId = "testKeyId";
    private const string IssuerId = "testIssuerId";
    private const string BundleId = "com.example";

    /// <summary>
    /// The expected <c>User-Agent</c>, built from the library assembly's own version. Asserting a
    /// literal version here would go stale the moment the package version is bumped, and pass
    /// anyway, which is how this library once shipped a wrong <c>User-Agent</c>.
    /// </summary>
    private static readonly string UserAgent =
        "enjna-app-store-server-library/dotnet/" + GetLibraryPackageVersion();

    private sealed class TestHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _statusCode;
        private readonly string? _responseBody;

        public HttpRequestMessage? CapturedRequest { get; private set; }
        public string? CapturedRequestBody { get; private set; }

        public string? RetryAfter { get; set; }

        public TestHttpMessageHandler(HttpStatusCode statusCode, string? responseBody)
        {
            _statusCode = statusCode;
            _responseBody = responseBody;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            CapturedRequest = request;
            if (request.Content is not null)
            {
                CapturedRequestBody = await request.Content.ReadAsStringAsync(cancellationToken);
            }

            var response = new HttpResponseMessage(_statusCode);
            if (_responseBody is not null)
            {
                response.Content = new StringContent(_responseBody, Encoding.UTF8, "application/json");
            }

            if (RetryAfter is not null)
            {
                response.Headers.TryAddWithoutValidation("Retry-After", RetryAfter);
            }

            return response;
        }
    }

    private static (AppStoreServerAPIClient Client, TestHttpMessageHandler Handler) GetClientWithBody(
        string? resourcePath, HttpStatusCode statusCode)
    {
        var body = resourcePath is not null ? TestUtilities.ReadResourceAsString(resourcePath) : null;
        var handler = new TestHttpMessageHandler(statusCode, body);
        var httpClient = new HttpClient(handler);
        var signingKey = TestUtilities.GetSigningKey();
        var client = new AppStoreServerAPIClient(signingKey, KeyId, IssuerId, AppStoreEnvironment.LocalTesting, httpClient);
        return (client, handler);
    }

    private static string GetLibraryPackageVersion()
    {
        var informationalVersion = typeof(AppStoreServerAPIClient).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion;

        Assert.False(string.IsNullOrEmpty(informationalVersion));

        var metadataIndex = informationalVersion.IndexOf('+', StringComparison.Ordinal);

        return metadataIndex < 0 ? informationalVersion : informationalVersion[..metadataIndex];
    }

    private static void AssertCommonHeaders(TestHttpMessageHandler handler)
    {
        var request = handler.CapturedRequest!;

        Assert.Contains(UserAgent, request.Headers.GetValues("User-Agent"));
        Assert.Contains("application/json", request.Headers.Accept.ToString());

        var auth = request.Headers.Authorization;
        Assert.NotNull(auth);
        Assert.Equal("Bearer", auth.Scheme);
        Assert.NotNull(auth.Parameter);

        // Decode and verify JWT structure
        var parts = auth.Parameter.Split('.');
        Assert.Equal(3, parts.Length);

        var headerJson = Base64UrlDecode(parts[0]);
        using var header = JsonDocument.Parse(headerJson);
        Assert.Equal("ES256", header.RootElement.GetProperty("alg").GetString());
        Assert.Equal(KeyId, header.RootElement.GetProperty("kid").GetString());

        var payloadJson = Base64UrlDecode(parts[1]);
        using var payload = JsonDocument.Parse(payloadJson);
        Assert.Equal(BundleId, payload.RootElement.GetProperty("bid").GetString());
        Assert.Equal("appstoreconnect-v1", payload.RootElement.GetProperty("aud").GetString());
        Assert.Equal(IssuerId, payload.RootElement.GetProperty("iss").GetString());
    }

    private static string GetBearerBundleId(TestHttpMessageHandler handler)
    {
        var auth = handler.CapturedRequest!.Headers.Authorization!;
        var parts = auth.Parameter!.Split('.');
        var payloadJson = Base64UrlDecode(parts[1]);
        using var payload = JsonDocument.Parse(payloadJson);
        return payload.RootElement.GetProperty("bid").GetString()!;
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var base64 = input.Replace('-', '+').Replace('_', '/');
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }

        return Convert.FromBase64String(base64);
    }

    // 1. ExtendRenewalDateForAllActiveSubscribersAsync
    [Fact]
    public async Task ExtendRenewalDateForAllActiveSubscribers()
    {
        var (client, handler) = GetClientWithBody(
            "models.extendRenewalDateForAllActiveSubscribersResponse.json", HttpStatusCode.OK);

        var request = new MassExtendRenewalDateRequest
        {
            RequestIdentifier = "test-request-id",
            ExtendByDays = 45,
            ExtendReasonCode = ExtendReasonCode.CustomerSatisfaction,
            ProductId = "com.example.product",
            StorefrontCountryCodes = ["USA", "MEX"]
        };

        var response = await client.ExtendRenewalDateForAllActiveSubscribersAsync(request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/subscriptions/extend/mass", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Equal("758883e8-151b-47b7-abd0-60c4d804c2f5", response.RequestIdentifier);
    }

    // 2. ExtendSubscriptionRenewalDateAsync
    [Fact]
    public async Task ExtendSubscriptionRenewalDate()
    {
        var (client, handler) = GetClientWithBody(
            "models.extendSubscriptionRenewalDateResponse.json", HttpStatusCode.OK);

        var request = new ExtendRenewalDateRequest
        {
            RequestIdentifier = "test-id",
            ExtendByDays = 45,
            ExtendReasonCode = ExtendReasonCode.CustomerSatisfaction
        };

        var response = await client.ExtendSubscriptionRenewalDateAsync("4124214", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/subscriptions/extend/4124214", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Equal("2312412", response.OriginalTransactionId);
        Assert.Equal("9993", response.WebOrderLineItemId);
        Assert.True(response.Success);
        Assert.Equal(1698148900000L, response.EffectiveDate);
    }

    // 3. GetAllSubscriptionStatusesAsync
    [Fact]
    public async Task GetAllSubscriptionStatuses()
    {
        var (client, handler) = GetClientWithBody(
            "models.getAllSubscriptionStatusesResponse.json", HttpStatusCode.OK);

        var response = await client.GetAllSubscriptionStatusesAsync("4321", BundleId, [Status.Active, Status.Revoked],
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/subscriptions/4321", handler.CapturedRequest.RequestUri!.AbsolutePath);
        var query = handler.CapturedRequest.RequestUri.Query;
        Assert.Contains("status=1", query);
        Assert.Contains("status=5", query);
        Assert.Equal(AppStoreEnvironment.LocalTesting, response.Environment);
        Assert.Equal("com.example", response.BundleId);
        Assert.Equal(5454545L, response.AppAppleId);
        Assert.NotNull(response.Data);
        Assert.Equal(2, response.Data.Length);
    }

    // 4. GetRefundHistoryAsync
    [Fact]
    public async Task GetRefundHistory()
    {
        var (client, handler) = GetClientWithBody(
            "models.getRefundHistoryResponse.json", HttpStatusCode.OK);

        var response = await client.GetRefundHistoryAsync("555555", BundleId, "revision_input",
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v2/refund/lookup/555555", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Contains("revision=revision_input", handler.CapturedRequest.RequestUri.Query);
        Assert.True(response.HasMore);
        Assert.Equal("revision_output", response.Revision);
        Assert.NotNull(response.SignedTransactions);
        Assert.Equal(2, response.SignedTransactions.Length);
    }

    // 5. GetStatusOfSubscriptionRenewalDateExtensionsAsync
    [Fact]
    public async Task GetStatusOfSubscriptionRenewalDateExtensions()
    {
        var (client, handler) = GetClientWithBody(
            "models.getStatusOfSubscriptionRenewalDateExtensionsResponse.json", HttpStatusCode.OK);

        var response = await client.GetStatusOfSubscriptionRenewalDateExtensionsAsync("com.example.product", "test-id", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Contains("/inApps/v1/subscriptions/extend/mass/", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Equal("20fba8a0-2b80-4a7d-a17f-85c1854727f8", response.RequestIdentifier);
        Assert.True(response.Complete);
        Assert.Equal(1698148900000L, response.CompleteDate);
        Assert.Equal(30L, response.SucceededCount);
        Assert.Equal(2L, response.FailedCount);
    }

    // 6. GetTestNotificationStatusAsync
    [Fact]
    public async Task GetTestNotificationStatus()
    {
        var (client, handler) = GetClientWithBody(
            "models.getTestNotificationStatusResponse.json", HttpStatusCode.OK);

        var response = await client.GetTestNotificationStatusAsync("test-token", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/notifications/test/test-token", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Equal("signed_payload", response.SignedPayload);
        Assert.NotNull(response.SendAttempts);
        Assert.Equal(2, response.SendAttempts.Length);
#pragma warning disable CS0618 // Apple deprecated the field; the library still decodes what it sends.
        Assert.Equal(SendAttemptResult.NoResponse, response.FirstSendAttemptResult);
#pragma warning restore CS0618
    }

    // 7. GetNotificationHistoryAsync
    [Fact]
    public async Task GetNotificationHistory()
    {
        var (client, handler) = GetClientWithBody(
            "models.getNotificationHistoryResponse.json", HttpStatusCode.OK);

#pragma warning disable CS0618 // Apple deprecated OriginalTransactionId; the library still sends what it is given.
        var request = new NotificationHistoryRequest
        {
            StartDate = 1698148800000,
            EndDate = 1698148900000,
            OriginalTransactionId = "12345"
        };
#pragma warning restore CS0618

        var response = await client.GetNotificationHistoryAsync(request, BundleId, "test-pagination-token",
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/notifications/history", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Contains("paginationToken=test-pagination-token", handler.CapturedRequest.RequestUri.Query);
        Assert.Equal("57715481-805a-4283-8499-1c19b5d6b20a", response.PaginationToken);
        Assert.True(response.HasMore);
        Assert.NotNull(response.NotificationHistory);
        Assert.Equal(2, response.NotificationHistory.Length);
        Assert.NotNull(handler.CapturedRequestBody);

        using var body = JsonDocument.Parse(handler.CapturedRequestBody);
        Assert.Equal("12345", body.RootElement.GetProperty("originalTransactionId").GetString());
#pragma warning disable CS0618 // Apple deprecated the field; the library still decodes what it sends.
        Assert.Equal(SendAttemptResult.NoResponse, response.NotificationHistory[0].FirstSendAttemptResult);
        Assert.Null(response.NotificationHistory[1].FirstSendAttemptResult);
#pragma warning restore CS0618
    }

    // 8. GetTransactionHistoryAsync
    [Fact]
    public async Task GetTransactionHistory()
    {
        var (client, handler) = GetClientWithBody(
            "models.transactionHistoryResponse.json", HttpStatusCode.OK);

        var request = new TransactionHistoryRequest
        {
            StartDate = 1698148800000,
            EndDate = 1698148900000,
            ProductIds = ["com.example.product"],
            ProductTypes = [ProductType.AutoRenewable],
            Sort = SortOrder.Ascending,
            SubscriptionGroupIdentifiers = ["sub_group_1"],
            InAppOwnershipType = InAppOwnershipType.Purchased,
            Revoked = false,
            Revision = "revision_input"
        };

        var response = await client.GetTransactionHistoryAsync("999999", BundleId, request,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v2/history/999999", handler.CapturedRequest.RequestUri!.AbsolutePath);
        var query = handler.CapturedRequest.RequestUri.Query;
        Assert.Contains("revision=revision_input", query);
        Assert.Contains("startDate=1698148800000", query);
        Assert.Contains("endDate=1698148900000", query);
        Assert.Equal("revision_output", response.Revision);
        Assert.True(response.HasMore);
        Assert.Equal("com.example", response.BundleId);
        Assert.Equal(323232L, response.AppAppleId);
        Assert.Equal(AppStoreEnvironment.LocalTesting, response.Environment);
        Assert.NotNull(response.SignedTransactions);
        Assert.Equal(2, response.SignedTransactions.Length);
    }

    // 9. GetTransactionInfoAsync
    [Fact]
    public async Task GetTransactionInfo()
    {
        var (client, handler) = GetClientWithBody(
            "models.transactionInfoResponse.json", HttpStatusCode.OK);

        var response =
            await client.GetTransactionInfoAsync("999999", BundleId, cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/transactions/999999", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Equal("signed_transaction_info_value", response.SignedTransactionInfo);
    }

    // 10. LookUpOrderIdAsync
    [Fact]
    public async Task LookUpOrderId()
    {
        var (client, handler) = GetClientWithBody(
            "models.lookupOrderIdResponse.json", HttpStatusCode.OK);

        var response =
            await client.LookUpOrderIdAsync("W002182", BundleId, cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/lookup/W002182", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Equal(OrderLookupStatus.Invalid, response.Status);
        Assert.NotNull(response.SignedTransactions);
        Assert.Equal(2, response.SignedTransactions.Length);
    }

    // 11. RequestTestNotificationAsync
    [Fact]
    public async Task RequestTestNotification()
    {
        var (client, handler) = GetClientWithBody(
            "models.requestTestNotificationResponse.json", HttpStatusCode.OK);

        var response =
            await client.RequestTestNotificationAsync(BundleId, cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/notifications/test", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Equal("ce3af791-365e-4c60-841b-1674b43c1609", response.TestNotificationToken);
    }

    // 12. SendConsumptionInformationAsync
    [Fact]
    public async Task SendConsumptionInformation()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        var request = new ConsumptionRequest
        {
            CustomerConsented = true,
            ConsumptionPercentage = 50000,
            DeliveryStatus = DeliveryStatus.Delivered,
            RefundPreference = RefundPreference.Decline,
            SampleContentProvided = false
        };

        await client.SendConsumptionInformationAsync("49571273", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v2/transactions/consumption/49571273", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(handler.CapturedRequestBody);

        using var body = JsonDocument.Parse(handler.CapturedRequestBody);
        var root = body.RootElement;
        Assert.True(root.GetProperty("customerConsented").GetBoolean());
        Assert.Equal(50000, root.GetProperty("consumptionPercentage").GetInt32());
        Assert.Equal("DELIVERED", root.GetProperty("deliveryStatus").GetString());
        Assert.Equal("DECLINE", root.GetProperty("refundPreference").GetString());
        Assert.False(root.GetProperty("sampleContentProvided").GetBoolean());
    }

    // 12b. SendConsumptionInformationAsync with only required fields
    [Fact]
    public async Task SendConsumptionInformation_OnlyRequiredFields()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        var request = new ConsumptionRequest
        {
            CustomerConsented = true,
            DeliveryStatus = DeliveryStatus.UndeliveredQualityIssue,
            SampleContentProvided = true
        };

        await client.SendConsumptionInformationAsync("49571273", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v2/transactions/consumption/49571273", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(handler.CapturedRequestBody);

        using var body = JsonDocument.Parse(handler.CapturedRequestBody);
        var root = body.RootElement;
        Assert.True(root.GetProperty("customerConsented").GetBoolean());
        Assert.Equal("UNDELIVERED_QUALITY_ISSUE", root.GetProperty("deliveryStatus").GetString());
        Assert.True(root.GetProperty("sampleContentProvided").GetBoolean());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("consumptionPercentage").ValueKind);
        Assert.Equal(JsonValueKind.Null, root.GetProperty("refundPreference").ValueKind);
    }

    // 13. SetAppAccountTokenAsync
    [Fact]
    public async Task SetAppAccountToken()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        var request = new UpdateAppAccountTokenRequest
        {
            AppAccountToken = "7e3fb20b-4cdb-47cc-936d-99d65f608138"
        };

        await client.SetAppAccountTokenAsync("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/transactions/12345/appAccountToken", handler.CapturedRequest.RequestUri!.AbsolutePath);
    }

    // 14. GetImageListAsync
    [Fact]
    public async Task GetImageList()
    {
        var (client, handler) = GetClientWithBody(
            "models.getImageListResponse.json", HttpStatusCode.OK);

        var response = await client.GetImageListAsync(BundleId, cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/image/list", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(response.ImageIdentifiers);
        Assert.Equal(2, response.ImageIdentifiers.Length);
        Assert.Equal("a1b2c3d4-e5f6-7890-a1b2-c3d4e5f67890", response.ImageIdentifiers[0].ImageIdentifier);
        Assert.Equal(ImageState.Approved, response.ImageIdentifiers[0].ImageState);
        Assert.Equal(ImageState.Pending, response.ImageIdentifiers[1].ImageState);
#pragma warning disable CS0618 // The former name is kept as the same value so existing comparisons still match.
        Assert.Equal(ImageState.PendingReview, response.ImageIdentifiers[1].ImageState);
#pragma warning restore CS0618
    }

    // 15. UploadImageAsync
    [Fact]
    public async Task UploadImage()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        await client.UploadImageAsync("test-image-id", [0x89, 0x50, 0x4E, 0x47], BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/image/test-image-id", handler.CapturedRequest.RequestUri!.AbsolutePath);
    }

    // 16. DeleteImageAsync
    [Fact]
    public async Task DeleteImage()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        await client.DeleteImageAsync("test-image-id", BundleId, cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Delete, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/image/test-image-id", handler.CapturedRequest.RequestUri!.AbsolutePath);
    }

    // 17. GetMessageListAsync
    [Fact]
    public async Task GetMessageList()
    {
        var (client, handler) = GetClientWithBody(
            "models.getMessageListResponse.json", HttpStatusCode.OK);

        var response = await client.GetMessageListAsync(BundleId, cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/message/list", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(response.MessageIdentifiers);
        Assert.Equal(2, response.MessageIdentifiers.Length);
        Assert.Equal("a1b2c3d4-e5f6-7890-a1b2-c3d4e5f67890", response.MessageIdentifiers[0].MessageIdentifier);
        Assert.Equal(MessageState.Approved, response.MessageIdentifiers[0].MessageState);
        Assert.Equal(MessageState.Pending, response.MessageIdentifiers[1].MessageState);
#pragma warning disable CS0618 // The former name is kept as the same value so existing comparisons still match.
        Assert.Equal(MessageState.PendingReview, response.MessageIdentifiers[1].MessageState);
#pragma warning restore CS0618
    }

    // 18. UploadMessageAsync
    [Fact]
    public async Task UploadMessage()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        var request = new UploadMessageRequestBody
        {
            Header = "Test Header",
            Body = "Test Body"
        };

        await client.UploadMessageAsync("test-message-id", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/message/test-message-id", handler.CapturedRequest.RequestUri!.AbsolutePath);
    }

    // 18b. UploadMessageAsync with image
    [Fact]
    public async Task UploadMessage_WithImage()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        var request = new UploadMessageRequestBody
        {
            Header = "Header text",
            Body = "Body text",
            Image = new UploadMessageImage
            {
                ImageIdentifier = "b2c3d4e5-f6a7-8901-b2c3-d4e5f6a78901",
                AltText = "Alt text"
            }
        };

        await client.UploadMessageAsync("a1b2c3d4-e5f6-7890-a1b2-c3d4e5f67890", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/message/a1b2c3d4-e5f6-7890-a1b2-c3d4e5f67890",
            handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(handler.CapturedRequestBody);

        using var body = JsonDocument.Parse(handler.CapturedRequestBody);
        var root = body.RootElement;
        Assert.Equal("Header text", root.GetProperty("header").GetString());
        Assert.Equal("Body text", root.GetProperty("body").GetString());
        var image = root.GetProperty("image");
        Assert.Equal("b2c3d4e5-f6a7-8901-b2c3-d4e5f6a78901", image.GetProperty("imageIdentifier").GetString());
        Assert.Equal("Alt text", image.GetProperty("altText").GetString());
    }

    // 19. DeleteMessageAsync
    [Fact]
    public async Task DeleteMessage()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        await client.DeleteMessageAsync("test-message-id", BundleId, cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Delete, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/message/test-message-id", handler.CapturedRequest.RequestUri!.AbsolutePath);
    }

    // 20. ConfigureDefaultMessageAsync
    [Fact]
    public async Task ConfigureDefaultMessage()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        var request = new DefaultConfigurationRequest
        {
            MessageIdentifier = "msg-id"
        };

        await client.ConfigureDefaultMessageAsync("com.example.product", "en-US", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/default/com.example.product/en-US",
            handler.CapturedRequest.RequestUri!.AbsolutePath);
    }

    // 21. DeleteDefaultMessageAsync
    [Fact]
    public async Task DeleteDefaultMessage()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        await client.DeleteDefaultMessageAsync("com.example.product", "en-US", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Delete, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/default/com.example.product/en-US",
            handler.CapturedRequest.RequestUri!.AbsolutePath);
    }

    // 22. GetAppTransactionInfoAsync
    [Fact]
    public async Task GetAppTransactionInfo()
    {
        var (client, handler) = GetClientWithBody(
            "models.appTransactionInfoResponse.json", HttpStatusCode.OK);

        var response =
            await client.GetAppTransactionInfoAsync("999999", BundleId, cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/transactions/appTransactions/999999",
            handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Equal("signed_app_transaction_info_value", response.SignedAppTransactionInfo);
    }

    // 23. Error: GeneralInternal (500)
    [Fact]
    public async Task ApiError_GeneralInternal()
    {
        var (client, _) = GetClientWithBody(
            "models.apiException.json", HttpStatusCode.InternalServerError);

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.GetTestNotificationStatusAsync("test-token", BundleId,
                cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(500, ex.HttpStatusCode);
        Assert.Equal(APIError.GeneralInternal, ex.ApiError);
        Assert.Equal("An unknown error occurred.", ex.ErrorMessage);
    }

    // 24. Error: RateLimitExceeded (429)
    [Fact]
    public async Task ApiError_RateLimitExceeded()
    {
        var (client, _) = GetClientWithBody(
            "models.apiTooManyRequestsException.json", (HttpStatusCode)429);

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.GetTestNotificationStatusAsync("test-token", BundleId,
                cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(429, ex.HttpStatusCode);
        Assert.Equal(APIError.RateLimitExceeded, ex.ApiError);
        Assert.Equal("Rate limit exceeded.", ex.ErrorMessage);
    }

    // Apple sends the time to retry at, as a UNIX time in milliseconds.
    [Theory]
    [InlineData(60_000, 50, 60)]
    [InlineData(-60_000, 0, 0)]
    public async Task ApiError_RateLimitExceeded_SaysHowLongToWait(int offset, int atLeast, int atMost)
    {
        var (client, handler) = GetClientWithBody("models.apiTooManyRequestsException.json", (HttpStatusCode)429);
        handler.RetryAfter = (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + offset).ToString(CultureInfo.InvariantCulture);

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.GetTestNotificationStatusAsync("test-token", BundleId,
                cancellationToken: TestContext.Current.CancellationToken));

        Assert.InRange(ex.RetryAfter!.Value, TimeSpan.FromSeconds(atLeast), TimeSpan.FromSeconds(atMost));
        Assert.Equal(APIError.RateLimitExceeded, ex.ApiError);
    }

    // A header that can't be read must not replace Apple's error.
    [Theory]
    [InlineData(null)]
    [InlineData("1798550000000000")]
    public async Task ApiError_WithoutAUsableRetryAfter(string? retryAfter)
    {
        var (client, handler) = GetClientWithBody("models.apiException.json", HttpStatusCode.InternalServerError);
        handler.RetryAfter = retryAfter;

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.GetTestNotificationStatusAsync("test-token", BundleId,
                cancellationToken: TestContext.Current.CancellationToken));

        Assert.Null(ex.RetryAfter);
        Assert.Equal(APIError.GeneralInternal, ex.ApiError);
    }

    // An ID often comes from a device, so it must not be able to choose the endpoint.
    [Theory]
    [InlineData("../notifications/test/abc", "/inApps/v1/transactions/..%2Fnotifications%2Ftest%2Fabc")]
    [InlineData(@"..\notifications\test", "/inApps/v1/transactions/..%5Cnotifications%5Ctest")]
    [InlineData(".. ", "/inApps/v1/transactions/..%20")]
    [InlineData("1?x=1#y%2F", "/inApps/v1/transactions/1%3Fx=1%23y%252F")]
    [InlineData("2000000123456789", "/inApps/v1/transactions/2000000123456789")]
    public async Task EscapesAnIdInThePath(string transactionId, string expected)
    {
        var (client, handler) = GetClientWithBody("models.transactionInfoResponse.json", HttpStatusCode.OK);

        await client.GetTransactionInfoAsync(transactionId, BundleId, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(expected, handler.CapturedRequest!.RequestUri!.PathAndQuery);
    }

    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    public async Task RefusesAnIdThatChangesThePath(string transactionId)
    {
        var (client, handler) = GetClientWithBody("models.transactionInfoResponse.json", HttpStatusCode.OK);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            client.GetTransactionInfoAsync(transactionId, BundleId, cancellationToken: TestContext.Current.CancellationToken));

        Assert.Null(handler.CapturedRequest);
    }

    // 25. Error: Unknown error code (ApiError is null)
    [Fact]
    public async Task ApiError_UnknownErrorCode()
    {
        var (client, _) = GetClientWithBody(
            "models.apiUnknownError.json", HttpStatusCode.BadRequest);

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.GetTestNotificationStatusAsync("test-token", BundleId,
                cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(400, ex.HttpStatusCode);
        Assert.Equal(9990000L, ex.RawApiError);
        Assert.Null(ex.ApiError);
        Assert.Equal("Testing error.", ex.ErrorMessage);
    }

    // 26. Malformed environment in response deserializes as _Unmapped
    [Fact]
    public async Task MalformedEnvironment_DeserializesAs_Unmapped()
    {
        var (client, _) = GetClientWithBody(
            "models.transactionHistoryResponseWithMalformedEnvironment.json", HttpStatusCode.OK);

        var request = new TransactionHistoryRequest();

        var response = await client.GetTransactionHistoryAsync("999999", BundleId, request,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(AppStoreEnvironment._Unmapped, response.Environment);
    }

    // 27. Malformed appAppleId in response throws
    [Fact]
    public async Task MalformedAppAppleId_ThrowsException()
    {
        var (client, _) = GetClientWithBody(
            "models.transactionHistoryResponseWithMalformedAppAppleId.json", HttpStatusCode.OK);

        var request = new TransactionHistoryRequest();

        await Assert.ThrowsAnyAsync<Exception>(() =>
            client.GetTransactionHistoryAsync("999999", BundleId, request,
                cancellationToken: TestContext.Current.CancellationToken));
    }

    // 28. Xcode environment throws ArgumentException
    [Fact]
    public void XcodeEnvironment_ThrowsArgumentException()
    {
        var signingKey = TestUtilities.GetSigningKey();

        Assert.Throws<ArgumentException>(() =>
            new AppStoreServerAPIClient(signingKey, KeyId, IssuerId, AppStoreEnvironment.Xcode));
    }

    // 29. SetAppAccountToken: InvalidAppAccountTokenUuid (4000183)
    [Fact]
    public async Task SetAppAccountToken_InvalidUuid()
    {
        var (client, _) = GetClientWithBody(
            "models.invalidAppAccountTokenUUIDError.json", HttpStatusCode.BadRequest);

        var request = new UpdateAppAccountTokenRequest
        {
            AppAccountToken = "invalid"
        };

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.SetAppAccountTokenAsync("12345", request, BundleId, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(400, ex.HttpStatusCode);
        Assert.Equal(APIError.InvalidAppAccountTokenUuid, ex.ApiError);
    }

    // 30. SetAppAccountToken: FamilyTransactionNotSupported (4000185)
    [Fact]
    public async Task SetAppAccountToken_FamilyTransactionNotSupported()
    {
        var (client, _) = GetClientWithBody(
            "models.familyTransactionNotSupportedError.json", HttpStatusCode.BadRequest);

        var request = new UpdateAppAccountTokenRequest
        {
            AppAccountToken = "7e3fb20b-4cdb-47cc-936d-99d65f608138"
        };

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.SetAppAccountTokenAsync("12345", request, BundleId, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(400, ex.HttpStatusCode);
        Assert.Equal(APIError.FamilyTransactionNotSupported, ex.ApiError);
    }

    // 31. SetAppAccountToken: TransactionIdIsNotOriginalTransactionId (4000187)
    [Fact]
    public async Task SetAppAccountToken_NotOriginalTransactionId()
    {
        var (client, _) = GetClientWithBody(
            "models.transactionIdNotOriginalTransactionId.json", HttpStatusCode.BadRequest);

        var request = new UpdateAppAccountTokenRequest
        {
            AppAccountToken = "7e3fb20b-4cdb-47cc-936d-99d65f608138"
        };

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.SetAppAccountTokenAsync("12345", request, BundleId, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(400, ex.HttpStatusCode);
        Assert.Equal(APIError.TransactionIdIsNotOriginalTransactionId, ex.ApiError);
    }

    // 32. GetAppTransactionInfo: InvalidTransactionId (4000006)
    [Fact]
    public async Task GetAppTransactionInfo_InvalidTransactionId()
    {
        var (client, _) = GetClientWithBody(
            "models.invalidTransactionIdError.json", HttpStatusCode.BadRequest);

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.GetAppTransactionInfoAsync("invalid", BundleId, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(400, ex.HttpStatusCode);
        Assert.Equal(APIError.InvalidTransactionId, ex.ApiError);
    }

    // 33. GetAppTransactionInfo: AppTransactionDoesNotExist (4040019)
    [Fact]
    public async Task GetAppTransactionInfo_DoesNotExist()
    {
        var (client, _) = GetClientWithBody("models.appTransactionDoesNotExistError.json", HttpStatusCode.NotFound);

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.GetAppTransactionInfoAsync("999999", BundleId, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(404, ex.HttpStatusCode);
        Assert.Equal(APIError.AppTransactionDoesNotExist, ex.ApiError);
    }

    // 34. GetAppTransactionInfo: TransactionIdNotFound (4040010)
    [Fact]
    public async Task GetAppTransactionInfo_TransactionIdNotFound()
    {
        var (client, _) = GetClientWithBody("models.transactionIdNotFoundError.json", HttpStatusCode.NotFound);

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.GetAppTransactionInfoAsync("999999", BundleId, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(404, ex.HttpStatusCode);
        Assert.Equal(APIError.TransactionIdNotFound, ex.ApiError);
    }

    // 35. SendConsumptionData (deprecated V1)
    [Fact]
    public async Task SendConsumptionData_V1()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

#pragma warning disable CS0618 // Type or member is obsolete
        var request = new ConsumptionRequestV1
        {
            CustomerConsented = true,
            ConsumptionStatus = ConsumptionStatus.NotConsumed,
            Platform = Platform.NonApple,
            SampleContentProvided = false,
            DeliveryStatus = DeliveryStatusV1.DidNotDeliverDueToServerOutage,
            AppAccountToken = "7389a31a-fb6d-4569-a2a6-db7d85d84813",
            AccountTenure = AccountTenure.ThirtyDaysToNinetyDays,
            PlayTime = PlayTime.OneDayToFourDays,
            LifetimeDollarsRefunded = LifetimeDollarsRefunded
                .OneThousandDollarsToOneThousandNineHundredNinetyNineDollarsAndNinetyNineCents,
            LifetimeDollarsPurchased = LifetimeDollarsPurchased.TwoThousandDollarsOrGreater,
            UserStatus = UserStatus.LimitedAccess,
            RefundPreference = RefundPreferenceV1.NoPreference
        };

        await client.SendConsumptionDataAsync("49571273", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);
#pragma warning restore CS0618

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/transactions/consumption/49571273", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(handler.CapturedRequestBody);

        using var body = JsonDocument.Parse(handler.CapturedRequestBody);
        var root = body.RootElement;
        Assert.True(root.GetProperty("customerConsented").GetBoolean());
        Assert.Equal(1, root.GetProperty("consumptionStatus").GetInt32());
        Assert.Equal(2, root.GetProperty("platform").GetInt32());
        Assert.False(root.GetProperty("sampleContentProvided").GetBoolean());
        Assert.Equal(3, root.GetProperty("deliveryStatus").GetInt32());
        Assert.Equal("7389a31a-fb6d-4569-a2a6-db7d85d84813", root.GetProperty("appAccountToken").GetString());
        Assert.Equal(4, root.GetProperty("accountTenure").GetInt32());
        Assert.Equal(5, root.GetProperty("playTime").GetInt32());
        Assert.Equal(6, root.GetProperty("lifetimeDollarsRefunded").GetInt32());
        Assert.Equal(7, root.GetProperty("lifetimeDollarsPurchased").GetInt32());
        Assert.Equal(4, root.GetProperty("userStatus").GetInt32());
        Assert.Equal(3, root.GetProperty("refundPreference").GetInt32());
    }

    // 36. GetTransactionHistory with V1 version
    [Fact]
    public async Task GetTransactionHistory_V1()
    {
        var (client, handler) = GetClientWithBody("models.transactionHistoryResponse.json", HttpStatusCode.OK);

        var request = new TransactionHistoryRequest();

#pragma warning disable CS0612 // Type or member is obsolete
        await client.GetTransactionHistoryAsync("999999", BundleId, request, version: GetTransactionHistoryVersion.V1,
            cancellationToken: TestContext.Current.CancellationToken);
#pragma warning restore CS0612 // Type or member is obsolete

        Assert.Equal("/inApps/v1/history/999999", handler.CapturedRequest!.RequestUri!.AbsolutePath);
    }

    // 37. GetAllSubscriptionStatuses without status filter
    [Fact]
    public async Task GetAllSubscriptionStatuses_NoFilter()
    {
        var (client, handler) = GetClientWithBody("models.getAllSubscriptionStatusesResponse.json", HttpStatusCode.OK);

        await client.GetAllSubscriptionStatusesAsync("4321", BundleId, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal("/inApps/v1/subscriptions/4321", handler.CapturedRequest!.RequestUri!.AbsolutePath);
        Assert.Equal("", handler.CapturedRequest.RequestUri.Query);
    }

    // 38. GetRefundHistory without revision
    [Fact]
    public async Task GetRefundHistory_NoRevision()
    {
        var (client, handler) = GetClientWithBody("models.getRefundHistoryResponse.json", HttpStatusCode.OK);

        await client.GetRefundHistoryAsync("555555", BundleId, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal("/inApps/v2/refund/lookup/555555", handler.CapturedRequest!.RequestUri!.AbsolutePath);
        Assert.Equal("", handler.CapturedRequest.RequestUri.Query);
    }

    [Fact]
    public async Task RequestTestNotification_SameClient_UsesPerCallBundleId()
    {
        var (client, handler) = GetClientWithBody("models.requestTestNotificationResponse.json", HttpStatusCode.OK);

        await client.RequestTestNotificationAsync("com.example.one",
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal("com.example.one", GetBearerBundleId(handler));

        await client.RequestTestNotificationAsync("com.example.two",
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal("com.example.two", GetBearerBundleId(handler));
    }

    // 39. FinishTransactionAsync
    [Fact]
    public async Task FinishTransaction()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        await client.FinishTransactionAsync("999999", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/transactions/999999/finish", handler.CapturedRequest.RequestUri!.AbsolutePath);
    }

    // 40. GetDefaultMessageAsync
    [Fact]
    public async Task GetDefaultMessage()
    {
        var (client, handler) = GetClientWithBody(
            "models.getDefaultMessageResponse.json", HttpStatusCode.OK);

        var response = await client.GetDefaultMessageAsync("com.example.product", "en-US", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/default/com.example.product/en-US",
            handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(response.MessageIdentifier);
    }

    // 41. ConfigureRealtimeUrlAsync
    [Fact]
    public async Task ConfigureRealtimeUrl()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        var request = new RealtimeUrlRequest
        {
            RealtimeUrl = "https://example.com/retention"
        };

        await client.ConfigureRealtimeUrlAsync(request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/realtime/url", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(handler.CapturedRequestBody);

        using var body = JsonDocument.Parse(handler.CapturedRequestBody);
        Assert.Equal("https://example.com/retention", body.RootElement.GetProperty("realtimeURL").GetString());
    }

    // 42. DeleteRealtimeUrlAsync
    [Fact]
    public async Task DeleteRealtimeUrl()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        await client.DeleteRealtimeUrlAsync(BundleId, cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Delete, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/realtime/url", handler.CapturedRequest.RequestUri!.AbsolutePath);
    }

    // 43. GetRealtimeUrlAsync
    [Fact]
    public async Task GetRealtimeUrl()
    {
        var (client, handler) = GetClientWithBody(
            "models.getRealtimeUrlResponse.json", HttpStatusCode.OK);

        var response = await client.GetRealtimeUrlAsync(BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/realtime/url", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(response.RealtimeUrl);
    }

    // 44. InitiatePerformanceTestAsync
    [Fact]
    public async Task InitiatePerformanceTest()
    {
        var (client, handler) = GetClientWithBody(
            "models.performanceTestResponse.json", HttpStatusCode.OK);

        var request = new PerformanceTestRequest
        {
            OriginalTransactionId = "999999"
        };

        var response = await client.InitiatePerformanceTestAsync(request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/performanceTest", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(response.RequestId);
        Assert.NotNull(response.Config);
    }

    // 45. GetPerformanceTestResultsAsync
    [Fact]
    public async Task GetPerformanceTestResults()
    {
        var (client, handler) = GetClientWithBody(
            "models.performanceTestResultResponse.json", HttpStatusCode.OK);

        var response = await client.GetPerformanceTestResultsAsync("test-request-id", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/performanceTest/result/test-request-id",
            handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.NotNull(response.Config);
        Assert.NotNull(response.ResponseTimes);
    }

    // 46. UploadImageAsync with imageSize
    [Fact]
    public async Task UploadImage_WithImageSize()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        await client.UploadImageAsync("test-image-id", [0x89, 0x50, 0x4E, 0x47], BundleId,
            imageSize: ImageSize.BulletPoint, cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Put, handler.CapturedRequest!.Method);
        Assert.Equal("/inApps/v1/messaging/image/test-image-id", handler.CapturedRequest.RequestUri!.AbsolutePath);
        Assert.Contains("imageSize=BULLET_POINT", handler.CapturedRequest.RequestUri.Query);
    }

    // 47. UploadMessageAsync with bullet points and headerPosition
    [Fact]
    public async Task UploadMessage_WithBulletPoints()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        var request = new UploadMessageRequestBody
        {
            Header = "Header text",
            Body = "Body text",
            HeaderPosition = HeaderPosition.AboveImage,
            BulletPoints =
            [
                new BulletPoint
                {
                    Text = "Point 1",
                    ImageIdentifier = "img-1",
                    AltText = "Bullet image 1"
                }
            ]
        };

        await client.UploadMessageAsync("msg-id", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.NotNull(handler.CapturedRequestBody);

        using var body = JsonDocument.Parse(handler.CapturedRequestBody);
        var root = body.RootElement;
        Assert.Equal("ABOVE_IMAGE", root.GetProperty("headerPosition").GetString());
        var bullets = root.GetProperty("bulletPoints");
        Assert.Equal(JsonValueKind.Array, bullets.ValueKind);
        Assert.Equal(1, bullets.GetArrayLength());
        Assert.Equal("Point 1", bullets[0].GetProperty("text").GetString());
        Assert.Equal("img-1", bullets[0].GetProperty("imageIdentifier").GetString());
        Assert.Equal("Bullet image 1", bullets[0].GetProperty("altText").GetString());
    }

    [Fact]
    public async Task GetCustomerGroups()
    {
        var (client, handler) = GetClientWithBody("models.getCustomerGroupsResponse.json", HttpStatusCode.OK);

        var response = await client.GetCustomerGroupsAsync("12345", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/groups/v1/currentGroups/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        Assert.Null(handler.CapturedRequestBody);
        Assert.NotNull(response.Groups);
        var group = Assert.Single(response.Groups);
        Assert.Equal("900000000000000000", group.GroupId);
        Assert.Equal(GroupType.Organization, group.GroupType);
        Assert.NotNull(group.Roles);
        Assert.Equal(2, group.Roles.Length);
        Assert.Equal("example.productId.one", group.Roles[0].ProductId);
        Assert.Equal(GroupRole.Admin, group.Roles[0].Role);
        Assert.Equal("example.productId.two", group.Roles[1].ProductId);
        Assert.Equal(GroupRole.None, group.Roles[1].Role);
    }

    [Fact]
    public async Task GetGroupMembers()
    {
        var (client, handler) = GetClientWithBody("models.getGroupMembersResponse.json", HttpStatusCode.OK);

        var response = await client.GetGroupMembersAsync("900000000000000000", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/groups/v1/group/900000000000000000", handler.CapturedRequest.RequestUri!.PathAndQuery);
        Assert.Null(handler.CapturedRequestBody);
        Assert.NotNull(response.Members);
        Assert.Equal("700000000000000000", Assert.Single(response.Members).AppTransactionId);
        Assert.Equal("57715481-805a-4283-8499-1c19b5d6b20a", response.PaginationToken);
        Assert.True(response.HasMore);
    }

    [Fact]
    public async Task GetGroupMembers_NextPage()
    {
        var (client, handler) = GetClientWithBody("models.getGroupMembersResponse.json", HttpStatusCode.OK);

        var response = await client.GetGroupMembersAsync("900000000000000000", BundleId, "a_token", 50,
            TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/groups/v1/group/900000000000000000?paginationToken=a_token&limit=50", handler.CapturedRequest.RequestUri!.PathAndQuery);
        Assert.Null(handler.CapturedRequestBody);
        Assert.NotNull(response.Members);
    }

    [Fact]
    public async Task GetSeatInfo()
    {
        var (client, handler) = GetClientWithBody("models.getSeatInfoResponse.json", HttpStatusCode.OK);

        var response = await client.GetSeatInfoAsync("12345", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/groups/v1/transactions/12345/seats", handler.CapturedRequest.RequestUri!.PathAndQuery);
        Assert.Null(handler.CapturedRequestBody);
        Assert.Equal(3, response.AvailableSeatCount);
        Assert.Equal(8, response.TotalSeatCount);
        Assert.NotNull(response.AssignedSeatClaimIds);
        Assert.Equal(["0b9a5a3e-7c1d-4c55-8a53-2f1f8f4e6d10", "6f2c1f0e-93b8-4b7c-9a0f-1d6f3f0a7c22"], response.AssignedSeatClaimIds);
    }

    [Fact]
    public async Task ClaimSeat()
    {
        var (client, handler) = GetClientWithBody("models.claimSeatResponse.json", HttpStatusCode.OK);

        var request = new ClaimSeatRequest { RequestIdentifier = "claim-1", AppTransactionId = "45678" };

        var response = await client.ClaimSeatAsync("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/groups/v1/transactions/12345/seats", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody("""{"requestIdentifier":"claim-1","appTransactionId":"45678"}""", handler);
        Assert.Equal("0b9a5a3e-7c1d-4c55-8a53-2f1f8f4e6d10", response.SeatClaimId);
    }

    [Fact]
    public async Task ClaimSeat_WithoutAppTransactionId()
    {
        var (client, handler) = GetClientWithBody("models.claimSeatResponse.json", HttpStatusCode.OK);

        var request = new ClaimSeatRequest { RequestIdentifier = "claim-1" };

        var response = await client.ClaimSeatAsync("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/groups/v1/transactions/12345/seats", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody("""{"requestIdentifier":"claim-1"}""", handler);
        Assert.NotNull(response.SeatClaimId);
    }

    [Fact]
    public async Task UnclaimSeat()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        await client.UnclaimSeatAsync("12345", "0b9a5a3e-7c1d-4c55-8a53-2f1f8f4e6d10", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Delete, handler.CapturedRequest!.Method);
        Assert.Equal("/groups/v1/transactions/12345/seats/0b9a5a3e-7c1d-4c55-8a53-2f1f8f4e6d10", handler.CapturedRequest.RequestUri!.PathAndQuery);
        Assert.Null(handler.CapturedRequestBody);
    }

    [Fact]
    public async Task AssociateSeat()
    {
        var (client, handler) = GetClientWithBody(null, HttpStatusCode.OK);

        var request = new AssociateSeatRequest { AppTransactionId = "45678" };

        await client.AssociateSeatAsync("12345", "0b9a5a3e-7c1d-4c55-8a53-2f1f8f4e6d10", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/groups/v1/transactions/12345/seats/0b9a5a3e-7c1d-4c55-8a53-2f1f8f4e6d10/associate", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody("""{"appTransactionId":"45678"}""", handler);
    }

    [Fact]
    public async Task CancelSubscription()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = new AdvancedCommerceSubscriptionCancelRequest
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "932c6903-0ab8-4469-9f21-015f6fab013c" },
            Storefront = "USA"
        };

        var response = await client.CancelSubscriptionAsync("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v1/subscription/cancel/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody("""{"requestInfo":{"requestReferenceId":"932c6903-0ab8-4469-9f21-015f6fab013c"},"storefront":"USA"}""", handler);
        Assert.Equal("signed_renewal_info", response.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", response.SignedTransactionInfo);
        Assert.NotNull(response.Transactions);
        Assert.Equal(2, response.Transactions.Length);
        Assert.Equal("item_signed_renewal_info", response.Transactions[0].SignedRenewalInfo);
        Assert.Equal("item_signed_transaction_info", response.Transactions[0].SignedTransactionInfo);
        Assert.Null(response.Transactions[1].SignedRenewalInfo);
    }

    [Fact]
    public async Task RevokeSubscription()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = new AdvancedCommerceSubscriptionRevokeRequest
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "912c6903-0ab8-4469-9f21-015f6fab013c" },
            RefundReason = AdvancedCommerceRefundReason.FulfillmentIssue,
            RefundRiskingPreference = true,
            RefundType = AdvancedCommerceRefundType.Full,
            Storefront = "USA"
        };

        var response = await client.RevokeSubscriptionAsync("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v1/subscription/revoke/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody("""
                   {
                     "requestInfo": { "requestReferenceId": "912c6903-0ab8-4469-9f21-015f6fab013c" },
                     "refundReason": "FULFILLMENT_ISSUE",
                     "refundRiskingPreference": true,
                     "refundType": "FULL",
                     "storefront": "USA"
                   }
                   """, handler);
        Assert.Equal("signed_renewal_info", response.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", response.SignedTransactionInfo);
        Assert.NotNull(response.Transactions);
        Assert.Equal(2, response.Transactions.Length);
        Assert.Equal("item_signed_renewal_info", response.Transactions[0].SignedRenewalInfo);
        Assert.Equal("item_signed_transaction_info", response.Transactions[0].SignedTransactionInfo);
        Assert.Null(response.Transactions[1].SignedRenewalInfo);
    }

    [Fact]
    public async Task RevokeSubscription_Seats()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = new AdvancedCommerceSubscriptionRevokeRequest
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "1c80bb86-f892-4b21-a919-1357811d6c4f" },
            RefundReason = AdvancedCommerceRefundReason.Other,
            RefundRiskingPreference = false,
            RefundType = AdvancedCommerceRefundType.Prorated,
            RevokeSeatQuantity = 2
        };

        var response = await client.RevokeSubscriptionAsync("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v1/subscription/revoke/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        using var body = JsonDocument.Parse(handler.CapturedRequestBody!);
        Assert.Equal(2, body.RootElement.GetProperty("revokeSeatQuantity").GetInt32());
        Assert.NotNull(response.SignedTransactionInfo);
    }

    [Fact]
    public async Task ChangeSubscriptionMetadataV2()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = new AdvancedCommerceSubscriptionChangeMetadataRequestV2
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "1c80bb86-f892-4b21-a919-1357811d6c4f" },
            Effective = AdvancedCommerceEffective.Immediately,
            Items =
            [
                new AdvancedCommerceSubscriptionChangeMetadataItemV2
                {
                    CurrentSku = "BASIC_TIER_1M",
                    Sku = "BASIC_PLAN_1M",
                    DisplayName = "Basic Plan"
                }
            ]
        };

        var response = await client.ChangeSubscriptionMetadataV2Async("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v2/subscription/changeMetadata/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody(TestUtilities.ReadResourceAsString("models.advancedCommerceSubscriptionChangeMetadataRequestV2.json"), handler);
        Assert.Equal("signed_renewal_info", response.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", response.SignedTransactionInfo);
        Assert.NotNull(response.Transactions);
        Assert.Equal(2, response.Transactions.Length);
        Assert.Equal("item_signed_renewal_info", response.Transactions[0].SignedRenewalInfo);
        Assert.Equal("item_signed_transaction_info", response.Transactions[0].SignedTransactionInfo);
        Assert.Null(response.Transactions[1].SignedRenewalInfo);
    }

    [Fact]
    public async Task ChangeSubscriptionPriceV2()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = new AdvancedCommerceSubscriptionPriceChangeRequestV2
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "4b6e9d1f-2a7c-4e3b-8f5a-6c1d0e9b2a47" },
            Currency = "USD",
            Storefront = "USA",
            Items =
            [
                new AdvancedCommerceSubscriptionPriceChangeItemV2
                {
                    Sku = "GROUP_PRO_1M",
                    SeatPriceTiers =
                    [
                        new AdvancedCommerceSeatPriceTier { MaximumSeatQuantity = 5, Price = 9990 },
                        new AdvancedCommerceSeatPriceTier { MaximumSeatQuantity = 5, Price = 6990 },
                        new AdvancedCommerceSeatPriceTier { Price = 4990 }
                    ]
                }
            ]
        };

        var response = await client.ChangeSubscriptionPriceV2Async("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v2/subscription/changePrice/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody(TestUtilities.ReadResourceAsString("models.advancedCommerceSubscriptionPriceChangeRequestV2.json"), handler);
        Assert.Equal("signed_renewal_info", response.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", response.SignedTransactionInfo);
        Assert.NotNull(response.Transactions);
        Assert.Equal(2, response.Transactions.Length);
        Assert.Equal("item_signed_renewal_info", response.Transactions[0].SignedRenewalInfo);
        Assert.Equal("item_signed_transaction_info", response.Transactions[0].SignedTransactionInfo);
        Assert.Null(response.Transactions[1].SignedRenewalInfo);
    }

    [Fact]
    public async Task MigrateSubscriptionToAdvancedCommerceV2()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = new AdvancedCommerceSubscriptionMigrateRequestV2
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "1c80bb86-f892-4b21-a919-1357811d6c4f" },
            TargetProductId = "com.example.genericsku",
            TaxCode = "C003-00-1",
            Items =
            [
                new AdvancedCommerceSubscriptionMigrateItemV2
                {
                    Sku = "ANNES_GOLD_TIER_1M",
                    DisplayName = "Gold Tier",
                    Description = "Access to Anne's Game Stream"
                }
            ]
        };

        var response = await client.MigrateSubscriptionToAdvancedCommerceV2Async("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v2/subscription/migrate/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody("""
                   {
                     "requestInfo": { "requestReferenceId": "1c80bb86-f892-4b21-a919-1357811d6c4f" },
                     "targetProductId": "com.example.genericsku",
                     "taxCode": "C003-00-1",
                     "items": [
                       {
                         "SKU": "ANNES_GOLD_TIER_1M",
                         "displayName": "Gold Tier",
                         "description": "Access to Anne's Game Stream"
                       }
                     ]
                   }
                   """, handler);
        Assert.Equal("signed_renewal_info", response.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", response.SignedTransactionInfo);
        Assert.NotNull(response.Transactions);
        Assert.Equal(2, response.Transactions.Length);
        Assert.Equal("item_signed_renewal_info", response.Transactions[0].SignedRenewalInfo);
        Assert.Equal("item_signed_transaction_info", response.Transactions[0].SignedTransactionInfo);
        Assert.Null(response.Transactions[1].SignedRenewalInfo);
    }

    [Fact]
    public async Task RequestTransactionRefundV2()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = new AdvancedCommerceRequestRefundRequestV2
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "1c80bb86-f892-4b21-a919-1357811d6c4f" },
            Currency = "USD",
            RefundItem = new AdvancedCommerceRequestRefundItem
            {
                Sku = "GROUP_PRO_1M",
                RefundAmount = 1990,
                RefundReason = AdvancedCommerceRefundReason.Other,
                RefundType = AdvancedCommerceRefundType.Custom,
                Revoke = false
            },
            RefundRiskingPreference = false
        };

        var response = await client.RequestTransactionRefundV2Async("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v2/transaction/requestRefund/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody("""
                   {
                     "requestInfo": { "requestReferenceId": "1c80bb86-f892-4b21-a919-1357811d6c4f" },
                     "currency": "USD",
                     "refundItem": {
                       "SKU": "GROUP_PRO_1M",
                       "refundAmount": 1990,
                       "refundReason": "OTHER",
                       "refundType": "CUSTOM",
                       "revoke": false
                     },
                     "refundRiskingPreference": false
                   }
                   """, handler);
        Assert.Equal("signed_renewal_info", response.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", response.SignedTransactionInfo);
        Assert.NotNull(response.Transactions);
        Assert.Equal(2, response.Transactions.Length);
        Assert.Equal("item_signed_renewal_info", response.Transactions[0].SignedRenewalInfo);
        Assert.Equal("item_signed_transaction_info", response.Transactions[0].SignedTransactionInfo);
        Assert.Null(response.Transactions[1].SignedRenewalInfo);
    }

    [Fact]
    public async Task ChangeSubscriptionMetadata()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = JsonSerializer.Deserialize<AdvancedCommerceSubscriptionChangeMetadataRequest>(
            TestUtilities.ReadResourceAsString("models.advancedCommerceSubscriptionChangeMetadataRequest.json"))!;

        var response = await client.ChangeSubscriptionMetadataAsync("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v1/subscription/changeMetadata/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody(TestUtilities.ReadResourceAsString("models.advancedCommerceSubscriptionChangeMetadataRequest.json"), handler);
        Assert.Equal("signed_renewal_info", response.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", response.SignedTransactionInfo);
    }

    [Fact]
    public async Task ChangeSubscriptionPrice()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = JsonSerializer.Deserialize<AdvancedCommerceSubscriptionPriceChangeRequest>(
            TestUtilities.ReadResourceAsString("models.advancedCommerceSubscriptionPriceChangeRequest.json"))!;

        var response = await client.ChangeSubscriptionPriceAsync("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v1/subscription/changePrice/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody(TestUtilities.ReadResourceAsString("models.advancedCommerceSubscriptionPriceChangeRequest.json"), handler);
        Assert.Equal("signed_renewal_info", response.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", response.SignedTransactionInfo);
    }

    [Fact]
    public async Task MigrateSubscriptionToAdvancedCommerce()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = JsonSerializer.Deserialize<AdvancedCommerceSubscriptionMigrateRequest>(
            TestUtilities.ReadResourceAsString("models.advancedCommerceSubscriptionMigrateRequest.json"))!;

        var response = await client.MigrateSubscriptionToAdvancedCommerceAsync("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v1/subscription/migrate/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody(TestUtilities.ReadResourceAsString("models.advancedCommerceSubscriptionMigrateRequest.json"), handler);
        Assert.Equal("signed_renewal_info", response.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", response.SignedTransactionInfo);
    }

    [Fact]
    public async Task RequestTransactionRefund()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceTransactionsResponse.json", HttpStatusCode.OK);

        var request = JsonSerializer.Deserialize<AdvancedCommerceRequestRefundRequest>(
            TestUtilities.ReadResourceAsString("models.advancedCommerceRequestRefundRequest.json"))!;

        var response = await client.RequestTransactionRefundAsync("12345", request, BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v1/transaction/requestRefund/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        AssertBody(TestUtilities.ReadResourceAsString("models.advancedCommerceRequestRefundRequest.json"), handler);
        Assert.Equal("signed_renewal_info", response.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", response.SignedTransactionInfo);
    }

    [Fact]
    public async Task GetBundleItemsDetails()
    {
        var (client, handler) = GetClientWithBody("models.advancedCommerceBundleItemsDetailsResponse.json", HttpStatusCode.OK);

        var response = await client.GetBundleItemsDetailsAsync("12345", BundleId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertCommonHeaders(handler);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal("/advancedCommerce/v2/bundleItems/details/12345", handler.CapturedRequest.RequestUri!.PathAndQuery);
        Assert.Null(handler.CapturedRequestBody);
        Assert.NotNull(response.Items);
        var bundle = Assert.Single(response.Items);
        Assert.Equal("BUNDLE_1M", bundle.Sku);
        Assert.True(bundle.IsUnbundleable);
        Assert.NotNull(bundle.BundleItems);
        Assert.Equal(2, bundle.BundleItems.Length);
        var item = bundle.BundleItems[0];
        Assert.Equal("MUSIC_1M", item.Sku);
        Assert.Equal(41234L, item.AppAppleId);
        Assert.Equal("com.example.music", item.AppleProductId);
        Assert.Equal("Music streaming", item.Description);
        Assert.Equal("Music", item.DisplayName);
        Assert.Equal(4990L, item.Price);
        Assert.Equal("C003-00-1", item.TaxCode);
        Assert.Null(bundle.BundleItems[1].AppAppleId);
    }

    // Codes that only the Advanced Commerce, group and Retention Messaging endpoints return.
    [Theory]
    [InlineData(4000298, APIError.SubsForGroupsRequiresLatestVersion)]
    [InlineData(4000105, APIError.NullSku)]
    [InlineData(4000251, APIError.NoAvailableSeats)]
    [InlineData(4030036, APIError.ForbiddenAppNotBundlePrincipalApp)]
    public async Task ApiError_NewCodes(long code, APIError expected)
    {
        var handler = new TestHttpMessageHandler(HttpStatusCode.BadRequest, $$"""{"errorCode":{{code}},"errorMessage":"Message."}""");
        var client = new AppStoreServerAPIClient(TestUtilities.GetSigningKey(), KeyId, IssuerId,
            AppStoreEnvironment.LocalTesting, new HttpClient(handler));

        var ex = await Assert.ThrowsAsync<APIException>(() =>
            client.GetSeatInfoAsync("12345", BundleId, cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal(expected, ex.ApiError);
        Assert.Equal(code, ex.RawApiError);
    }

    private static void AssertBody(string expectedJson, TestHttpMessageHandler handler)
    {
        Assert.NotNull(handler.CapturedRequestBody);
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expectedJson), JsonNode.Parse(handler.CapturedRequestBody)),
            $"Expected {expectedJson}, but the client sent {handler.CapturedRequestBody}");
    }
}
