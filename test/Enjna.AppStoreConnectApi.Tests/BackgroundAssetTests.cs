using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The request bodies are the ones in Apple's guide to Apple-hosted background assets.
/// </summary>
public class BackgroundAssetTests
{
    private const string AssetId = "1930fc63-0466-4a4a-bcfd-e0a3cc7a341a";

    private const string VersionId = "5934fd14-5123-gbgb-9090-01a2GYhg213z";

    [Fact]
    public async Task ListsTheAssetPacksOfAnApp()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"backgroundAssets","id":"1930fc63-0466-4a4a-bcfd-e0a3cc7a341a","attributes":{"archived":false,
            "assetPackIdentifier":"Tutorial","createdDate":"2026-12-01T09:30:00Z","usedBytes":5000000000},
            "relationships":{"appStoreVersion":{"data":{"type":"backgroundAssetVersions","id":"version-1"}}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/123456789/backgroundAssets"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListBackgroundAssetsForAppAsync(
            "123456789",
            new AppStoreConnectQuery().Filter("assetPackIdentifier", "Tutorial").Include("appStoreVersion").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/123456789/backgroundAssets?filter[assetPackIdentifier]=Tutorial&include=appStoreVersion&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var asset = Assert.Single(response.Data);
        Assert.Equal("backgroundAssets", asset.Type);
        Assert.Equal(AssetId, asset.Id);
        Assert.Equal("version-1", asset.Relationships!["appStoreVersion"].ToOne()!.Id);
        Assert.Equal("Tutorial", asset.Attributes!.AssetPackIdentifier);
        Assert.False(asset.Attributes.Archived);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:30:00Z"), asset.Attributes.CreatedDate);
        Assert.Equal(5000000000, asset.Attributes.UsedBytes);
    }

    [Fact]
    public async Task CreatesAnAssetPack()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"backgroundAssets","id":"1930fc63-0466-4a4a-bcfd-e0a3cc7a341a","attributes":{"assetPackIdentifier":"Tutorial"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateBackgroundAssetAsync(
            new BackgroundAssetCreateRequest
            {
                Data = new BackgroundAssetCreateRequestData
                {
                    Attributes = new BackgroundAssetCreateRequestDataAttributes { AssetPackIdentifier = "Tutorial" },
                    Relationships = new BackgroundAssetCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "123456789")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/backgroundAssets",
            """
            {"data":{"type":"backgroundAssets","attributes":{"assetPackIdentifier":"Tutorial"},
            "relationships":{"app":{"data":{"type":"apps","id":"123456789"}}}}}
            """);
        Assert.Equal(AssetId, response.Data.Id);
        Assert.Equal("Tutorial", response.Data.Attributes!.AssetPackIdentifier);
    }

    [Fact]
    public async Task ArchivesAnAssetPack()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"backgroundAssets","id":"1930fc63-0466-4a4a-bcfd-e0a3cc7a341a","attributes":{"archived":true}}}""");

        var response = await client.UpdateBackgroundAssetAsync(
            AssetId,
            new BackgroundAssetUpdateRequest
            {
                Data = new BackgroundAssetUpdateRequestData
                {
                    Id = AssetId,
                    Attributes = new BackgroundAssetUpdateRequestDataAttributes { Archived = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/backgroundAssets/" + AssetId,
            """{"data":{"type":"backgroundAssets","id":"1930fc63-0466-4a4a-bcfd-e0a3cc7a341a","attributes":{"archived":true}}}""");
        Assert.True(response.Data.Attributes!.Archived);
    }

    [Fact]
    public async Task ListsTheVersionsOfAnAssetPack()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"backgroundAssetVersions","id":"version-2","attributes":{"createdDate":"2026-12-02T09:30:00Z",
            "platforms":["IOS","VISION_OS"],"state":"FAILED","version":"2","locale":"zh-Hans-CN","stateDetails":{
            "errors":[{"code":"BAD_MANIFEST","description":"The manifest has no platforms."}],
            "warnings":[{"code":"LARGE_FILE","description":"A file is large."}],
            "infos":[{"code":"RECEIVED","description":"The file arrived."}]}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/backgroundAssets/1/versions"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListVersionsForBackgroundAssetAsync(
            AssetId,
            new AppStoreConnectQuery().Filter("state", "FAILED").Sort("-version").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/backgroundAssets/" + AssetId + "/versions?filter[state]=FAILED&sort=-version&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var version = Assert.Single(response.Data);
        Assert.Equal("backgroundAssetVersions", version.Type);
        Assert.Equal("version-2", version.Id);

        var attributes = version.Attributes!;
        Assert.Equal("2", attributes.Version);
        Assert.Equal(BackgroundAssetVersionState.Failed, attributes.State);
        Assert.Equal([Platform.Ios, Platform.VisionOs], attributes.Platforms!);
        Assert.Equal("zh-Hans-CN", attributes.Locale);
        Assert.Equal(DateTimeOffset.Parse("2026-12-02T09:30:00Z"), attributes.CreatedDate);

        var error = Assert.Single(attributes.StateDetails!.Errors!);
        Assert.Equal("BAD_MANIFEST", error.Code);
        Assert.Equal("The manifest has no platforms.", error.Description);
        Assert.Equal("LARGE_FILE", Assert.Single(attributes.StateDetails.Warnings!).Code);
        Assert.Equal("RECEIVED", Assert.Single(attributes.StateDetails.Infos!).Code);
    }

    [Fact]
    public async Task CreatesAVersion()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"backgroundAssetVersions","id":"5934fd14-5123-gbgb-9090-01a2GYhg213z",
            "attributes":{"state":"AWAITING_UPLOAD","version":"1"}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateBackgroundAssetVersionAsync(
            new BackgroundAssetVersionCreateRequest
            {
                Data = new BackgroundAssetVersionCreateRequestData
                {
                    Relationships = new BackgroundAssetVersionCreateRequestDataRelationships
                    {
                        BackgroundAsset = RelationshipDeclaration.To("backgroundAssets", AssetId)
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/backgroundAssetVersions",
            """
            {"data":{"type":"backgroundAssetVersions","relationships":{"backgroundAsset":{"data":{"type":"backgroundAssets",
            "id":"1930fc63-0466-4a4a-bcfd-e0a3cc7a341a"}}}}}
            """);
        Assert.Equal(VersionId, response.Data.Id);
        Assert.Equal("1", response.Data.Attributes!.Version);
        Assert.Equal(BackgroundAssetVersionState.AwaitingUpload, response.Data.Attributes.State);
    }

    [Fact]
    public async Task ReservesAnAssetPackFile()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"backgroundAssetUploadFiles","id":"file-1","attributes":{"assetType":"ASSET","fileName":"Tutorial.aar","fileSize":59587,
            "assetToken":"token-1","assetDeliveryState":{"state":"AWAITING_UPLOAD"},
            "sourceFileChecksums":{"file":{"hash":"900150983cd24fb0d6963f7d28e17f72","algorithm":"MD5"}},
            "uploadOperations":[{"method":"PUT","url":"https://upload.example.com/one","length":59587,"offset":0,"partNumber":1}]}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateBackgroundAssetUploadFileAsync(
            new BackgroundAssetUploadFileCreateRequest
            {
                Data = new BackgroundAssetUploadFileCreateRequestData
                {
                    Attributes = new BackgroundAssetUploadFileCreateRequestDataAttributes
                    {
                        AssetType = BackgroundAssetUploadFileAssetType.Asset,
                        FileName = "Tutorial.aar",
                        FileSize = 59587
                    },
                    Relationships = new BackgroundAssetUploadFileCreateRequestDataRelationships
                    {
                        BackgroundAssetVersion = RelationshipDeclaration.To("backgroundAssetVersions", VersionId)
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/backgroundAssetUploadFiles",
            """
            {"data":{"type":"backgroundAssetUploadFiles","attributes":{"assetType":"ASSET","fileName":"Tutorial.aar","fileSize":59587},
            "relationships":{"backgroundAssetVersion":{"data":{"type":"backgroundAssetVersions","id":"5934fd14-5123-gbgb-9090-01a2GYhg213z"}}}}}
            """);

        Assert.Equal("file-1", response.Data.Id);
        var attributes = response.Data.Attributes!;
        Assert.Equal(BackgroundAssetUploadFileAssetType.Asset, attributes.AssetType);
        Assert.Equal("Tutorial.aar", attributes.FileName);
        Assert.Equal(59587, attributes.FileSize);
        Assert.Equal("token-1", attributes.AssetToken);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, attributes.AssetDeliveryState!.State);
        Assert.Equal(ChecksumAlgorithm.Md5, attributes.SourceFileChecksums!.File!.Algorithm);
        Assert.Equal("https://upload.example.com/one", Assert.Single(attributes.UploadOperations!).Url);
    }

    [Fact]
    public async Task CommitsAFile()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"backgroundAssetUploadFiles","id":"file-1","attributes":{"assetDeliveryState":{"state":"COMPLETE"}}}}""");

        var response = await client.UpdateBackgroundAssetUploadFileAsync(
            "file-1",
            new BackgroundAssetUploadFileUpdateRequest
            {
                Data = new BackgroundAssetUploadFileUpdateRequestData
                {
                    Id = "file-1",
                    Attributes = new BackgroundAssetUploadFileUpdateRequestDataAttributes { Uploaded = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/backgroundAssetUploadFiles/file-1",
            """{"data":{"type":"backgroundAssetUploadFiles","id":"file-1","attributes":{"uploaded":true}}}""");
        Assert.Equal(AppMediaAssetStateState.Complete, response.Data.Attributes!.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task CommitsAFileWithItsChecksum()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"backgroundAssetUploadFiles","id":"file-1"}}""");

        await client.UpdateBackgroundAssetUploadFileAsync(
            "file-1",
            new BackgroundAssetUploadFileUpdateRequest
            {
                Data = new BackgroundAssetUploadFileUpdateRequestData
                {
                    Id = "file-1",
                    Attributes = new BackgroundAssetUploadFileUpdateRequestDataAttributes
                    {
                        Uploaded = true,
                        SourceFileChecksums = new Checksums
                        {
                            File = new ChecksumsFile { Hash = "ba7816bf", Algorithm = ChecksumAlgorithm.Sha256 }
                        }
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/backgroundAssetUploadFiles/file-1",
            """
            {"data":{"type":"backgroundAssetUploadFiles","id":"file-1","attributes":{"uploaded":true,
            "sourceFileChecksums":{"file":{"hash":"ba7816bf","algorithm":"SHA_256"}}}}}
            """);
    }

    [Fact]
    public async Task ReadsWhereAVersionIsReleased()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"backgroundAssetVersionInternalBetaReleases","id":"release-1","attributes":{"state":"READY_FOR_TESTING"}}}""");
        var internalBeta = await client.GetBackgroundAssetVersionInternalBetaReleaseAsync("release-1", null, TestContext.Current.CancellationToken);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/backgroundAssetVersionInternalBetaReleases/release-1", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(BackgroundAssetVersionInternalBetaReleaseState.ReadyForTesting, internalBeta.Data.Attributes!.State);

        (client, handler) = GetClientWithBody(
            """{"data":{"type":"backgroundAssetVersionExternalBetaReleases","id":"release-2","attributes":{"state":"READY_FOR_BETA_SUBMISSION"}}}""");
        var externalBeta = await client.GetBackgroundAssetVersionExternalBetaReleaseAsync("release-2", null, TestContext.Current.CancellationToken);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/backgroundAssetVersionExternalBetaReleases/release-2", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(BackgroundAssetVersionExternalBetaReleaseState.ReadyForBetaSubmission, externalBeta.Data.Attributes!.State);

        (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"backgroundAssetVersionAppStoreReleases","id":"release-3","attributes":{"state":"PROCESSING_FOR_DISTRIBUTION"},
            "relationships":{"backgroundAssetVersion":{"data":{"type":"backgroundAssetVersions","id":"version-1"}}}}}
            """);
        var appStore = await client.GetBackgroundAssetVersionAppStoreReleaseAsync(
            "release-3",
            new AppStoreConnectQuery().Include("backgroundAssetVersion"),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/backgroundAssetVersionAppStoreReleases/release-3?include=backgroundAssetVersion",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(BackgroundAssetVersionAppStoreReleaseState.ProcessingForDistribution, appStore.Data.Attributes!.State);
        Assert.Equal("version-1", appStore.Data.Relationships!["backgroundAssetVersion"].ToOne()!.Id);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/relationships/backgroundAssets", (client, token) => client.ListBackgroundAssetIdsForAppAsync("1", query, token));
        await AssertList("/v1/backgroundAssets/1/relationships/versions", (client, token) => client.ListVersionIdsForBackgroundAssetAsync("1", query, token));
        await AssertList("/v1/backgroundAssetVersions/1/backgroundAssetUploadFiles", (client, token) => client.ListUploadFilesForBackgroundAssetVersionAsync("1", query, token));
        await AssertList("/v1/backgroundAssetVersions/1/relationships/backgroundAssetUploadFiles", (client, token) => client.ListUploadFileIdsForBackgroundAssetVersionAsync("1", query, token));

        await AssertRead("/v1/backgroundAssets/1?include=appStoreVersion", (client, token) => client.GetBackgroundAssetAsync("1", new AppStoreConnectQuery().Include("appStoreVersion"), token));
        await AssertRead("/v1/backgroundAssetVersions/1?include=internalBetaRelease", (client, token) => client.GetBackgroundAssetVersionAsync("1", new AppStoreConnectQuery().Include("internalBetaRelease"), token));
        await AssertRead("/v1/backgroundAssetUploadFiles/1?fields[backgroundAssetUploadFiles]=assetDeliveryState", (client, token) => client.GetBackgroundAssetUploadFileAsync("1", new AppStoreConnectQuery().Fields("backgroundAssetUploadFiles", "assetDeliveryState"), token));
    }
}
