using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class BuildUploadTests
{
    [Fact]
    public async Task ListsTheUploadsOfAnApp()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"buildUploads","id":"upload-1","attributes":{"cfBundleShortVersionString":"1.4.0","cfBundleVersion":"57",
            "createdDate":"2026-12-01T09:30:00Z","uploadedDate":"2026-12-01T09:42:00Z","platform":"IOS","state":{"state":"FAILED",
            "errors":[{"code":"90062","description":"The version has to be higher."}],
            "warnings":[{"code":"90078","description":"Missing push entitlement."}],
            "infos":[{"code":"90000","description":"Processed."}]}},
            "relationships":{"build":{"data":{"type":"builds","id":"build-1"}},
            "assetFile":{"data":{"type":"buildUploadFiles","id":"file-1"}}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/1/buildUploads"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListBuildUploadsForAppAsync(
            "1",
            new AppStoreConnectQuery().Filter("cfBundleVersion", "57").Sort("-uploadedDate").Include("build", "assetFile").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/1/buildUploads?filter[cfBundleVersion]=57&sort=-uploadedDate&include=build,assetFile&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var upload = Assert.Single(response.Data);
        Assert.Equal("buildUploads", upload.Type);
        Assert.Equal("upload-1", upload.Id);
        Assert.Equal("build-1", upload.Relationships!["build"].ToOne()!.Id);

        var attributes = upload.Attributes!;
        Assert.Equal("1.4.0", attributes.CfBundleShortVersionString);
        Assert.Equal("57", attributes.CfBundleVersion);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:30:00Z"), attributes.CreatedDate);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:42:00Z"), attributes.UploadedDate);
        Assert.Equal(Platform.Ios, attributes.Platform);
        Assert.Equal(BuildUploadState.Failed, attributes.State!.State);

        var error = Assert.Single(attributes.State.Errors!);
        Assert.Equal("90062", error.Code);
        Assert.Equal("The version has to be higher.", error.Description);
        Assert.Equal("90078", Assert.Single(attributes.State.Warnings!).Code);
        Assert.Equal("90000", Assert.Single(attributes.State.Infos!).Code);
    }

    [Fact]
    public async Task StartsAnUpload()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"buildUploads","id":"upload-1","attributes":{"state":{"state":"AWAITING_UPLOAD"}}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateBuildUploadAsync(
            new BuildUploadCreateRequest
            {
                Data = new BuildUploadCreateRequestData
                {
                    Attributes = new BuildUploadCreateRequestDataAttributes
                    {
                        CfBundleShortVersionString = "1.4.0",
                        CfBundleVersion = "57",
                        Platform = Platform.MacOs
                    },
                    Relationships = new BuildUploadCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "app-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/buildUploads",
            """
            {"data":{"type":"buildUploads","attributes":{"cfBundleShortVersionString":"1.4.0","cfBundleVersion":"57","platform":"MAC_OS"},
            "relationships":{"app":{"data":{"type":"apps","id":"app-1"}}}}}
            """);
        Assert.Equal("upload-1", response.Data.Id);
        Assert.Equal(BuildUploadState.AwaitingUpload, response.Data.Attributes!.State!.State);
    }

    [Fact]
    public async Task ReservesAFileThatDoesNotFitAnInt()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"buildUploadFiles","id":"file-1","attributes":{"assetType":"ASSET","fileName":"Trails.pkg","fileSize":5000000000,
            "uti":"com.apple.pkg","assetToken":"token-1","assetDeliveryState":{"state":"AWAITING_UPLOAD"},
            "sourceFileChecksums":{"file":{"hash":"900150983cd24fb0d6963f7d28e17f72","algorithm":"MD5"},"composite":{"hash":"abc","algorithm":"MD5"}},
            "uploadOperations":[{"method":"PUT","url":"https://upload.example.com/one","length":4000000000,"offset":0,"partNumber":1},
            {"method":"PUT","url":"https://upload.example.com/two","length":1000000000,"offset":4000000000,"partNumber":2,
            "expiration":"2026-12-08T09:30:00Z","entityTag":"tag-2","requestHeaders":[{"name":"Content-Type","value":"application/octet-stream"}]}]}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateBuildUploadFileAsync(
            new BuildUploadFileCreateRequest
            {
                Data = new BuildUploadFileCreateRequestData
                {
                    Attributes = new BuildUploadFileCreateRequestDataAttributes
                    {
                        AssetType = BuildUploadFileAssetType.Asset,
                        FileName = "Trails.pkg",
                        FileSize = 5000000000,
                        Uti = BuildUploadFileUti.Pkg
                    },
                    Relationships = new BuildUploadFileCreateRequestDataRelationships
                    {
                        BuildUpload = RelationshipDeclaration.To("buildUploads", "upload-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/buildUploadFiles",
            """
            {"data":{"type":"buildUploadFiles","attributes":{"assetType":"ASSET","fileName":"Trails.pkg","fileSize":5000000000,"uti":"com.apple.pkg"},
            "relationships":{"buildUpload":{"data":{"type":"buildUploads","id":"upload-1"}}}}}
            """);

        var attributes = response.Data.Attributes!;
        Assert.Equal(BuildUploadFileAssetType.Asset, attributes.AssetType);
        Assert.Equal("Trails.pkg", attributes.FileName);
        Assert.Equal(5000000000, attributes.FileSize);
        Assert.Equal(BuildUploadFileUti.Pkg, attributes.Uti);
        Assert.Equal("token-1", attributes.AssetToken);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, attributes.AssetDeliveryState!.State);
        Assert.Equal("900150983cd24fb0d6963f7d28e17f72", attributes.SourceFileChecksums!.File!.Hash);
        Assert.Equal(ChecksumAlgorithm.Md5, attributes.SourceFileChecksums.File.Algorithm);
        Assert.Equal("abc", attributes.SourceFileChecksums.Composite!.Hash);
        Assert.Equal(ChecksumAlgorithm.Md5, attributes.SourceFileChecksums.Composite.Algorithm);

        var second = attributes.UploadOperations![1];
        Assert.Equal("PUT", second.Method);
        Assert.Equal("https://upload.example.com/two", second.Url);
        Assert.Equal(1000000000, second.Length);
        Assert.Equal(4000000000, second.Offset);
        Assert.Equal(2, second.PartNumber);
        Assert.Equal(DateTimeOffset.Parse("2026-12-08T09:30:00Z"), second.Expiration);
        Assert.Equal("tag-2", second.EntityTag);
        Assert.Equal("Content-Type", Assert.Single(second.RequestHeaders!).Name);
        Assert.Equal("application/octet-stream", second.RequestHeaders![0].Value);
    }

    [Fact]
    public async Task CommitsAFileAsApplesWalkthroughDoes()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"buildUploadFiles","id":"file-1","attributes":{"assetDeliveryState":{"state":"COMPLETE"}}}}""");

        var response = await client.UpdateBuildUploadFileAsync(
            "file-1",
            new BuildUploadFileUpdateRequest
            {
                Data = new BuildUploadFileUpdateRequestData
                {
                    Id = "file-1",
                    Attributes = new BuildUploadFileUpdateRequestDataAttributes { Uploaded = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/buildUploadFiles/file-1",
            """{"data":{"type":"buildUploadFiles","id":"file-1","attributes":{"uploaded":true}}}""");
        Assert.Equal(AppMediaAssetStateState.Complete, response.Data.Attributes!.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task CommitsAFileWithItsChecksum()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"buildUploadFiles","id":"file-1"}}""");

        await client.UpdateBuildUploadFileAsync(
            "file-1",
            new BuildUploadFileUpdateRequest
            {
                Data = new BuildUploadFileUpdateRequestData
                {
                    Id = "file-1",
                    Attributes = new BuildUploadFileUpdateRequestDataAttributes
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
            "/v1/buildUploadFiles/file-1",
            """
            {"data":{"type":"buildUploadFiles","id":"file-1","attributes":{"uploaded":true,
            "sourceFileChecksums":{"file":{"hash":"ba7816bf","algorithm":"SHA_256"}}}}}
            """);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/relationships/buildUploads", (client, token) => client.ListBuildUploadIdsForAppAsync("1", query, token));
        await AssertList("/v1/buildUploads/1/buildUploadFiles", (client, token) => client.ListFilesForBuildUploadAsync("1", query, token));
        await AssertList("/v1/buildUploads/1/relationships/buildUploadFiles", (client, token) => client.ListFileIdsForBuildUploadAsync("1", query, token));

        await AssertRead("/v1/buildUploads/1?include=build", (client, token) => client.GetBuildUploadAsync("1", new AppStoreConnectQuery().Include("build"), token));
        await AssertRead("/v1/buildUploadFiles/1?fields[buildUploadFiles]=assetDeliveryState", (client, token) => client.GetBuildUploadFileAsync("1", new AppStoreConnectQuery().Fields("buildUploadFiles", "assetDeliveryState"), token));
    }

    [Fact]
    public async Task DeletesAnUploadWithoutABody()
    {
        await AssertDelete("/v1/buildUploads/1", (client, token) => client.DeleteBuildUploadAsync("1", token));
    }
}
