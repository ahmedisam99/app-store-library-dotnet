using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AppEncryptionDeclarationTests
{
    private const string DeclarationId = "69ab60b8-2f7a-91d4-e053-5b8c7c110c82";

    private const string DocumentId = "e55c4bbe-a1b9-427c-99cf-fd8db5050fc9";

    [Fact]
    public async Task ListsApplesExampleOfDeclarations()
    {
        var (client, handler) = GetClientWithJson("models.appEncryptionDeclarationsResponse.json");

        var response = await client.ListAppEncryptionDeclarationsAsync(
            new AppStoreConnectQuery().Filter("app", "1234567890"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/appEncryptionDeclarations?filter[app]=1234567890", handler.CapturedRequest.RequestUri!.ToString());

        var declaration = Assert.Single(response.Data);
        Assert.Equal("appEncryptionDeclarations", declaration.Type);
        Assert.Equal(DeclarationId, declaration.Id);
        Assert.Equal(AppEncryptionDeclarationState.Approved, declaration.Attributes!.AppEncryptionDeclarationState);
    }

    [Fact]
    public async Task ReadsApplesExampleOfADeclaration()
    {
        var (client, handler) = GetClientWithJson("models.appEncryptionDeclarationResponse.json");

        var response = await client.GetAppEncryptionDeclarationAsync(
            DeclarationId,
            new AppStoreConnectQuery().Include("appEncryptionDeclarationDocument"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appEncryptionDeclarations/" + DeclarationId + "?include=appEncryptionDeclarationDocument",
            handler.CapturedRequest.RequestUri!.ToString());

        var declaration = response.Data.Attributes!;
        Assert.False(declaration.Exempt);
        Assert.True(declaration.ContainsProprietaryCryptography);
        Assert.False(declaration.ContainsThirdPartyCryptography);
        Assert.True(declaration.AvailableOnFrenchStore);
        Assert.Equal(AppEncryptionDeclarationState.Approved, declaration.AppEncryptionDeclarationState);
        Assert.Equal("1c9a2aa8-d0f6-466a-b5dd-d87d881c18c6", declaration.CodeValue);
    }

    [Fact]
    public async Task CreatesADeclaration()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appEncryptionDeclarations","id":"declaration-1","attributes":{"appDescription":"Maps for hikers.",
            "createdDate":"2026-12-01T09:30:00-08:00","exempt":false,"containsProprietaryCryptography":true,"containsThirdPartyCryptography":false,
            "availableOnFrenchStore":true,"appEncryptionDeclarationState":"CREATED","codeValue":null}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateAppEncryptionDeclarationAsync(
            new AppEncryptionDeclarationCreateRequest
            {
                Data = new AppEncryptionDeclarationCreateRequestData
                {
                    Attributes = new AppEncryptionDeclarationCreateRequestDataAttributes
                    {
                        AppDescription = "Maps for hikers.",
                        ContainsProprietaryCryptography = true,
                        ContainsThirdPartyCryptography = false,
                        AvailableOnFrenchStore = true
                    },
                    Relationships = new AppEncryptionDeclarationCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "1234567890")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appEncryptionDeclarations",
            """
            {"data":{"type":"appEncryptionDeclarations","attributes":{"appDescription":"Maps for hikers.","containsProprietaryCryptography":true,
            "containsThirdPartyCryptography":false,"availableOnFrenchStore":true},"relationships":{"app":{"data":{"type":"apps","id":"1234567890"}}}}}
            """);
        Assert.Equal("Maps for hikers.", response.Data.Attributes!.AppDescription);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 9, 30, 0, TimeSpan.FromHours(-8)), response.Data.Attributes.CreatedDate);
        Assert.Equal(AppEncryptionDeclarationState.Created, response.Data.Attributes.AppEncryptionDeclarationState);
        Assert.Null(response.Data.Attributes.CodeValue);
    }

    [Fact]
    public async Task ReadsApplesExampleOfADocument()
    {
        var (client, handler) = GetClientWithJson("models.appEncryptionDeclarationDocumentResponse.json");

        var response = await client.GetAppEncryptionDeclarationDocumentAsync(
            DocumentId,
            new AppStoreConnectQuery().Fields("appEncryptionDeclarationDocuments", "assetDeliveryState"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appEncryptionDeclarationDocuments/" + DocumentId + "?fields[appEncryptionDeclarationDocuments]=assetDeliveryState",
            handler.CapturedRequest.RequestUri!.ToString());

        var document = response.Data.Attributes!;
        Assert.Equal(186110, document.FileSize);
        Assert.Equal("EncryptionDocumentation.pdf", document.FileName);
        Assert.EndsWith("_EncryptionDocumentation.pdf", document.AssetToken);
        Assert.Equal("https://example.com/EncryptionDocumentation.pdf", document.DownloadUrl);
        Assert.Equal("d228e04d46284ca195ad1ac7d13e269b", document.SourceFileChecksum);
        Assert.Null(document.UploadOperations);
        Assert.Equal(AppMediaAssetStateState.Complete, document.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task ReservesAndCommitsADocument()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson(
                """
                {"data":{"type":"appEncryptionDeclarationDocuments","id":"document-1","attributes":{"fileSize":2048,"fileName":"ccats.pdf",
                "uploadOperations":[{"method":"PUT","url":"https://upload.example.com/part-1","length":2048,"offset":0,
                "requestHeaders":[{"name":"Content-Type","value":"application/pdf"}]}],"assetDeliveryState":{"state":"AWAITING_UPLOAD"}}}}
                """,
                HttpStatusCode.Created)
            .EnqueueJson(
                """
                {"data":{"type":"appEncryptionDeclarationDocuments","id":"document-1","attributes":{"sourceFileChecksum":"1a79a4d60de6718e8e5b326e338ae533",
                "assetDeliveryState":{"state":"UPLOAD_COMPLETE"}}}}
                """);
        var client = CreateClient(handler);

        var reserved = await client.CreateAppEncryptionDeclarationDocumentAsync(
            new AppEncryptionDeclarationDocumentCreateRequest
            {
                Data = new AppEncryptionDeclarationDocumentCreateRequestData
                {
                    Attributes = new AppEncryptionDeclarationDocumentCreateRequestDataAttributes { FileSize = 2048, FileName = "ccats.pdf" },
                    Relationships = new AppEncryptionDeclarationDocumentCreateRequestDataRelationships
                    {
                        AppEncryptionDeclaration = RelationshipDeclaration.To("appEncryptionDeclarations", "declaration-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appEncryptionDeclarationDocuments",
            """
            {"data":{"type":"appEncryptionDeclarationDocuments","attributes":{"fileSize":2048,"fileName":"ccats.pdf"},
            "relationships":{"appEncryptionDeclaration":{"data":{"type":"appEncryptionDeclarations","id":"declaration-1"}}}}}
            """);
        Assert.Equal("https://upload.example.com/part-1", Assert.Single(reserved.Data.Attributes!.UploadOperations!).Url);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, reserved.Data.Attributes.AssetDeliveryState!.State);

        var committed = await client.UpdateAppEncryptionDeclarationDocumentAsync(
            "document-1",
            new AppEncryptionDeclarationDocumentUpdateRequest
            {
                Data = new AppEncryptionDeclarationDocumentUpdateRequestData
                {
                    Id = "document-1",
                    Attributes = new AppEncryptionDeclarationDocumentUpdateRequestDataAttributes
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
            "/v1/appEncryptionDeclarationDocuments/document-1",
            """
            {"data":{"type":"appEncryptionDeclarationDocuments","id":"document-1",
            "attributes":{"sourceFileChecksum":"1a79a4d60de6718e8e5b326e338ae533","uploaded":true}}}
            """);
        Assert.Equal(AppMediaAssetStateState.UploadComplete, committed.Data.Attributes!.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task AttachesTheDeclarationOfApplesExampleToABuild()
    {
        const string buildId = "932eff64-a144-4350-8d10-9e54d5834aee";
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"builds","id":"932eff64-a144-4350-8d10-9e54d5834aee","attributes":{"usesNonExemptEncryption":true}}}""");

        var response = await client.UpdateBuildAsync(
            buildId,
            new BuildUpdateRequest
            {
                Data = new BuildUpdateRequestData
                {
                    Id = buildId,
                    Attributes = new BuildUpdateRequestDataAttributes { UsesNonExemptEncryption = true },
                    Relationships = new BuildUpdateRequestDataRelationships
                    {
                        AppEncryptionDeclaration = RelationshipDeclaration.To("appEncryptionDeclarations", "51f19f70-ccd2-4ab9-986b-d7c38ee3e60c")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/builds/" + buildId,
            """
            {"data":{"type":"builds","id":"932eff64-a144-4350-8d10-9e54d5834aee","attributes":{"usesNonExemptEncryption":true},
            "relationships":{"appEncryptionDeclaration":{"data":{"type":"appEncryptionDeclarations","id":"51f19f70-ccd2-4ab9-986b-d7c38ee3e60c"}}}}}
            """);
        Assert.True(response.Data.Attributes!.UsesNonExemptEncryption);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/appEncryptionDeclarations", (client, token) => client.ListAppEncryptionDeclarationsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/appEncryptionDeclarations", (client, token) => client.ListAppEncryptionDeclarationIdsForAppAsync("1", query, token));

        await AssertRead("/v1/builds/1/appEncryptionDeclaration?fields[appEncryptionDeclarations]=codeValue", (client, token) => client.GetAppEncryptionDeclarationForBuildAsync("1", new AppStoreConnectQuery().Fields("appEncryptionDeclarations", "codeValue"), token));
        await AssertRead("/v1/builds/1/relationships/appEncryptionDeclaration", (client, token) => client.GetAppEncryptionDeclarationIdForBuildAsync("1", token));
        await AssertRead("/v1/appEncryptionDeclarations/1/appEncryptionDeclarationDocument?fields[appEncryptionDeclarationDocuments]=fileName", (client, token) => client.GetDocumentForAppEncryptionDeclarationAsync("1", new AppStoreConnectQuery().Fields("appEncryptionDeclarationDocuments", "fileName"), token));
        await AssertRead("/v1/appEncryptionDeclarations/1/relationships/appEncryptionDeclarationDocument", (client, token) => client.GetDocumentIdForAppEncryptionDeclarationAsync("1", token));
    }
}
