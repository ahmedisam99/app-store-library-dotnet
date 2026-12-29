using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AppStoreReviewDetailTests
{
    [Fact]
    public async Task CreatesAReviewDetail()
    {
        const string attributes =
            """
            {"contactFirstName":"Sam","contactLastName":"Lee","contactPhone":"+1 555 0100","contactEmail":"sam@example.com",
            "demoAccountName":"reviewer","demoAccountPassword":"not-a-real-password","demoAccountRequired":true,
            "notes":"Order any drink to reach the payment screen."}
            """;
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appStoreReviewDetails","id":"detail-1","attributes":""" + attributes + "}}",
            HttpStatusCode.Created);

        var response = await client.CreateAppStoreReviewDetailAsync(
            new AppStoreReviewDetailCreateRequest
            {
                Data = new AppStoreReviewDetailCreateRequestData
                {
                    Attributes = new AppStoreReviewDetailCreateRequestDataAttributes
                    {
                        ContactFirstName = "Sam",
                        ContactLastName = "Lee",
                        ContactPhone = "+1 555 0100",
                        ContactEmail = "sam@example.com",
                        DemoAccountName = "reviewer",
                        DemoAccountPassword = "not-a-real-password",
                        DemoAccountRequired = true,
                        Notes = "Order any drink to reach the payment screen."
                    },
                    Relationships = new AppStoreReviewDetailCreateRequestDataRelationships
                    {
                        AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "version-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appStoreReviewDetails",
            """{"data":{"type":"appStoreReviewDetails","attributes":""" + attributes
                + ""","relationships":{"appStoreVersion":{"data":{"type":"appStoreVersions","id":"version-1"}}}}}""");
        Assert.Equal("detail-1", response.Data.Id);

        var detail = response.Data.Attributes!;
        Assert.Equal("Sam", detail.ContactFirstName);
        Assert.Equal("Lee", detail.ContactLastName);
        Assert.Equal("+1 555 0100", detail.ContactPhone);
        Assert.Equal("sam@example.com", detail.ContactEmail);
        Assert.Equal("reviewer", detail.DemoAccountName);
        Assert.Equal("not-a-real-password", detail.DemoAccountPassword);
        Assert.True(detail.DemoAccountRequired);
        Assert.Equal("Order any drink to reach the payment screen.", detail.Notes);
    }

    [Fact]
    public async Task ChangesAReviewDetailAndClearsTheDemoAccount()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appStoreReviewDetails","id":"detail-1","attributes":{"contactFirstName":"Kim","demoAccountRequired":false}}}""");

        var response = await client.UpdateAppStoreReviewDetailAsync(
            "detail-1",
            new AppStoreReviewDetailUpdateRequest
            {
                Data = new AppStoreReviewDetailUpdateRequestData
                {
                    Id = "detail-1",
                    Attributes = new AppStoreReviewDetailUpdateRequestDataAttributes
                    {
                        ContactFirstName = "Kim",
                        ContactLastName = "Park",
                        ContactPhone = "+1 555 0101",
                        ContactEmail = "kim@example.com",
                        DemoAccountName = null,
                        DemoAccountPassword = null,
                        DemoAccountRequired = false,
                        Notes = "No sign-in needed."
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appStoreReviewDetails/detail-1",
            """
            {"data":{"type":"appStoreReviewDetails","id":"detail-1","attributes":{"contactFirstName":"Kim","contactLastName":"Park",
            "contactPhone":"+1 555 0101","contactEmail":"kim@example.com","demoAccountName":null,"demoAccountPassword":null,
            "demoAccountRequired":false,"notes":"No sign-in needed."}}}
            """);
        Assert.Equal("Kim", response.Data.Attributes!.ContactFirstName);
        Assert.False(response.Data.Attributes.DemoAccountRequired);
        Assert.Null(response.Data.Attributes.DemoAccountName);
    }

    [Fact]
    public async Task ReservesAndCommitsAnAttachment()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson(
                """
                {"data":{"type":"appStoreReviewAttachments","id":"attachment-1","attributes":{"fileSize":2048,"fileName":"demo.mov",
                "sourceFileChecksum":null,"uploadOperations":[{"method":"PUT","url":"https://upload.example.com/part-1","length":2048,"offset":0,
                "requestHeaders":[{"name":"Content-Type","value":"video/quicktime"}]}],
                "assetDeliveryState":{"state":"AWAITING_UPLOAD","errors":[],"warnings":null}}}}
                """,
                HttpStatusCode.Created)
            .EnqueueJson(
                """
                {"data":{"type":"appStoreReviewAttachments","id":"attachment-1","attributes":{"sourceFileChecksum":"1a79a4d60de6718e8e5b326e338ae533",
                "uploadOperations":null,"assetDeliveryState":{"state":"UPLOAD_COMPLETE"}}}}
                """);
        var client = CreateClient(handler);

        var reserved = await client.CreateAppStoreReviewAttachmentAsync(
            new AppStoreReviewAttachmentCreateRequest
            {
                Data = new AppStoreReviewAttachmentCreateRequestData
                {
                    Attributes = new AppStoreReviewAttachmentCreateRequestDataAttributes { FileSize = 2048, FileName = "demo.mov" },
                    Relationships = new AppStoreReviewAttachmentCreateRequestDataRelationships
                    {
                        AppStoreReviewDetail = RelationshipDeclaration.To("appStoreReviewDetails", "detail-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appStoreReviewAttachments",
            """
            {"data":{"type":"appStoreReviewAttachments","attributes":{"fileSize":2048,"fileName":"demo.mov"},
            "relationships":{"appStoreReviewDetail":{"data":{"type":"appStoreReviewDetails","id":"detail-1"}}}}}
            """);
        Assert.Equal(2048, reserved.Data.Attributes!.FileSize);
        Assert.Equal("demo.mov", reserved.Data.Attributes.FileName);
        Assert.Equal("https://upload.example.com/part-1", Assert.Single(reserved.Data.Attributes.UploadOperations!).Url);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, reserved.Data.Attributes.AssetDeliveryState!.State);

        var committed = await client.UpdateAppStoreReviewAttachmentAsync(
            "attachment-1",
            new AppStoreReviewAttachmentUpdateRequest
            {
                Data = new AppStoreReviewAttachmentUpdateRequestData
                {
                    Id = "attachment-1",
                    Attributes = new AppStoreReviewAttachmentUpdateRequestDataAttributes
                    {
                        SourceFileChecksum = "1a79a4d60de6718e8e5b326e338ae533",
                        Uploaded = true
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appStoreReviewAttachments/attachment-1",
            """
            {"data":{"type":"appStoreReviewAttachments","id":"attachment-1",
            "attributes":{"sourceFileChecksum":"1a79a4d60de6718e8e5b326e338ae533","uploaded":true}}}
            """);
        Assert.Equal("1a79a4d60de6718e8e5b326e338ae533", committed.Data.Attributes!.SourceFileChecksum);
        Assert.Equal(AppMediaAssetStateState.UploadComplete, committed.Data.Attributes.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/appStoreReviewDetails/1/appStoreReviewAttachments", (client, token) => client.ListAttachmentsForAppStoreReviewDetailAsync("1", query, token));
        await AssertList("/v1/appStoreReviewDetails/1/relationships/appStoreReviewAttachments", (client, token) => client.ListAttachmentIdsForAppStoreReviewDetailAsync("1", query, token));

        await AssertRead("/v1/appStoreVersions/1/appStoreReviewDetail?include=appStoreReviewAttachments", (client, token) => client.GetAppStoreReviewDetailForAppStoreVersionAsync("1", new AppStoreConnectQuery().Include("appStoreReviewAttachments"), token));
        await AssertRead("/v1/appStoreVersions/1/relationships/appStoreReviewDetail", (client, token) => client.GetAppStoreReviewDetailIdForAppStoreVersionAsync("1", token));
        await AssertRead("/v1/appStoreReviewDetails/1?fields[appStoreReviewDetails]=notes", (client, token) => client.GetAppStoreReviewDetailAsync("1", new AppStoreConnectQuery().Fields("appStoreReviewDetails", "notes"), token));
        await AssertRead("/v1/appStoreReviewAttachments/1?fields[appStoreReviewAttachments]=assetDeliveryState", (client, token) => client.GetAppStoreReviewAttachmentAsync("1", new AppStoreConnectQuery().Fields("appStoreReviewAttachments", "assetDeliveryState"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/appStoreReviewAttachments/1", (client, token) => client.DeleteAppStoreReviewAttachmentAsync("1", token));
    }
}
