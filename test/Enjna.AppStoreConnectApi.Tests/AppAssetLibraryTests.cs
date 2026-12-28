using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The fixtures are the example requests and responses in Apple's documentation of each endpoint.
/// </summary>
public class AppAssetLibraryTests
{
    private const string BaseUrl = "https://api.appstoreconnect.apple.com";

    private const string ImageId = "f4000005-e036-8f0b-8018-d259974bee61";

    private const string VideoId = "3b100005-e036-8f0b-8021-77aa41c6b502";

    private const string PlacementId = "2e000005-e036-8f0b-8f25-6dbc2baa784a";

    private const string PlacementGroup = "IPHONE_DYNAMIC_ISLAND_LARGE_PROFILE";

    private const string ImageSpecId = "f56c777c-99ea-5760-97ae-27c5f8cbb884";

    private const string VideoSpecId = "1861fdcb-eb99-59e6-8c6c-5a07479d9a84";

    [Fact]
    public async Task ReadsTheLibraryOfAnApp()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryResponse.json");

        var response = await client.GetAppAssetLibraryForAppAsync("1234567890", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/apps/1234567890/assetLibrary", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("appAssetLibraries", response.Data.Type);
        Assert.Equal("1234567890", response.Data.Id);
        Assert.Equal(BaseUrl + "/v1/appAssetLibraries/1234567890/images", response.Data.Relationships!["images"].Links!.Related);
        Assert.Equal(BaseUrl + "/v1/appAssetLibraries/1234567890/videos", response.Data.Relationships["videos"].Links!.Related);
    }

    [Fact]
    public async Task ReservesAnImage()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryImageReserved.json", HttpStatusCode.Created);

        var response = await client.CreateAppAssetLibraryImageAsync(
            new AppAssetLibraryImageCreateRequest
            {
                Data = new AppAssetLibraryImageCreateRequestData
                {
                    Attributes = new AppAssetLibraryImageCreateRequestDataAttributes
                    {
                        FileName = "menu-screen-6-9.png",
                        FileSize = 1284736,
                        Category = AppAssetLibraryAssetCategory.AppScreenshotsAndPreviews,
                        ReferenceName = "Menu screen"
                    },
                    Relationships = new AppAssetLibraryImageCreateRequestDataRelationships
                    {
                        AssetLibrary = RelationshipDeclaration.To("appAssetLibraries", "1234567890")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/appAssetLibraryImages", "models.assetlibraryImageCreateRequest.json");
        Assert.Equal(ImageId, response.Data.Id);

        var image = response.Data.Attributes!;
        Assert.Equal(AppAssetLibraryAssetState.AwaitingUpload, image.State);
        Assert.Null(image.ImageAsset);
        Assert.Null(image.SpecId);
        Assert.Null(image.StateDetails);

        var operation = Assert.Single(image.UploadOperations!);
        Assert.Equal("PUT", operation.Method);
        Assert.StartsWith("https://store-030.blobstore.apple.com/", operation.Url);
        Assert.Equal(1284736, operation.Length);
        Assert.Equal(0, operation.Offset);

        var header = Assert.Single(operation.RequestHeaders!);
        Assert.Equal("Content-Type", header.Name);
        Assert.Equal("image/png", header.Value);
    }

    [Fact]
    public async Task ReadsAProcessedImage()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryImage.json");

        var response = await client.GetAppAssetLibraryImageAsync(ImageId, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/appAssetLibraryImages/" + ImageId, handler.CapturedRequest!.RequestUri!.ToString());

        var image = response.Data.Attributes!;
        Assert.Equal(AppAssetLibraryAssetCategory.AppScreenshotsAndPreviews, image.Category);
        Assert.Equal(DateTimeOffset.Parse("2026-08-11T22:44:12Z"), image.CreatedDate);
        Assert.Equal(DateTimeOffset.Parse("2026-08-11T22:44:31Z"), image.LastModifiedDate);
        Assert.Equal("menu-screen-6-9.png", image.FileName);
        Assert.Equal(1284736, image.FileSize);
        Assert.Equal("https://is1.mzstatic.com/image/thumb/AOsFKpK1JfF_vrxSCSbIew/{w}x{h}bb.{f}", image.ImageAsset!.TemplateUrl);
        Assert.Equal(1290, image.ImageAsset.Width);
        Assert.Equal(2796, image.ImageAsset.Height);
        Assert.Equal("Menu screen", image.ReferenceName);
        Assert.Equal(ImageSpecId, image.SpecId);
        Assert.Equal(AppAssetLibraryAssetState.PrepareForSubmission, image.State);
        Assert.Null(image.StateDetails);
        Assert.Null(image.UploadOperations);
    }

    [Fact]
    public async Task ListsImagesWithAFilterAndASort()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryImages.json");

        var response = await client.ListImagesForAppAssetLibraryAsync(
            "1234567890",
            new AppStoreConnectQuery().Filter("state", "PREPARE_FOR_SUBMISSION").Sort("-createdDate").Limit(2),
            TestContext.Current.CancellationToken);

        Assert.Equal(
            BaseUrl + "/v1/appAssetLibraries/1234567890/images?filter[state]=PREPARE_FOR_SUBMISSION&sort=-createdDate&limit=2",
            handler.CapturedRequest!.RequestUri!.ToString());
        Assert.Equal(["Order screen", "Menu screen"], response.Data.Select(image => image.Attributes!.ReferenceName));
        Assert.Equal(2, response.Meta!.Paging.Total);
    }

    [Fact]
    public async Task SaysWhyAFileFailedToProcess()
    {
        var (client, _) = TestUtilities.GetClientWithBody(
            """
            {"data":{"type":"appAssetLibraryImages","id":"1","attributes":{"state":"FAILED",
            "stateDetails":[{"code":"IMAGE_INCORRECT_DIMENSIONS","description":"No specification matches."}]}}}
            """);

        var response = await client.GetAppAssetLibraryImageAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(AppAssetLibraryAssetState.Failed, response.Data.Attributes!.State);

        var detail = Assert.Single(response.Data.Attributes.StateDetails!);
        Assert.Equal("IMAGE_INCORRECT_DIMENSIONS", detail.Code);
        Assert.Equal("No specification matches.", detail.Description);
    }

    [Fact]
    public async Task ArchivesAnImageAndClearsItsName()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryImage.json");

        await client.UpdateAppAssetLibraryImageAsync(
            ImageId,
            new AppAssetLibraryImageUpdateRequest
            {
                Data = new AppAssetLibraryImageUpdateRequestData
                {
                    Id = ImageId,
                    Attributes = new AppAssetLibraryImageUpdateRequestDataAttributes { Archived = true, ReferenceName = null }
                }
            },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Patch, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/appAssetLibraryImages/" + ImageId, handler.CapturedRequest.RequestUri!.ToString());
        TestUtilities.AssertJsonEquivalent(
            """
            {"data":{"type":"appAssetLibraryImages","id":"f4000005-e036-8f0b-8018-d259974bee61",
            "attributes":{"archived":true,"referenceName":null}}}
            """,
            handler.CapturedRequestBody);
    }

    [Fact]
    public async Task ReservesAVideo()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryVideoReserved.json", HttpStatusCode.Created);

        var response = await client.CreateAppAssetLibraryVideoAsync(
            new AppAssetLibraryVideoCreateRequest
            {
                Data = new AppAssetLibraryVideoCreateRequestData
                {
                    Attributes = new AppAssetLibraryVideoCreateRequestDataAttributes
                    {
                        FileName = "app-preview-6-9.mp4",
                        FileSize = 31457280,
                        Category = AppAssetLibraryAssetCategory.AppScreenshotsAndPreviews,
                        PreviewFrameTimeCode = "00:00:03:00",
                        ReferenceName = "Fall campaign preview"
                    },
                    Relationships = new AppAssetLibraryVideoCreateRequestDataRelationships
                    {
                        AssetLibrary = RelationshipDeclaration.To("appAssetLibraries", "1234567890")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/appAssetLibraryVideos", "models.assetlibraryVideoCreateRequest.json");
        Assert.Equal(VideoId, response.Data.Id);
        Assert.Equal(AppAssetLibraryAssetState.AwaitingUpload, response.Data.Attributes!.State);
        Assert.Null(response.Data.Attributes.PreviewFrameImage);
        Assert.Null(response.Data.Attributes.VideoAsset);
        Assert.Equal(31457280, Assert.Single(response.Data.Attributes.UploadOperations!).Length);
    }

    [Fact]
    public async Task ReadsAProcessedVideo()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryVideo.json");

        var response = await client.GetAppAssetLibraryVideoAsync(VideoId, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/appAssetLibraryVideos/" + VideoId, handler.CapturedRequest!.RequestUri!.ToString());

        var video = response.Data.Attributes!;
        Assert.Equal(AppAssetLibraryAssetCategory.AppScreenshotsAndPreviews, video.Category);
        Assert.Equal(DateTimeOffset.Parse("2026-08-11T22:51:04Z"), video.CreatedDate);
        Assert.Equal(DateTimeOffset.Parse("2026-08-11T22:53:22Z"), video.LastModifiedDate);
        Assert.Equal("app-preview-6-9.mp4", video.FileName);
        Assert.Equal(31457280, video.FileSize);
        Assert.Equal(886, video.PreviewFrameImage!.Image!.Width);
        Assert.Equal(1920, video.PreviewFrameImage.Image.Height);
        Assert.Equal(AppMediaPreviewFrameImageStateState.Complete, video.PreviewFrameImage.State!.State);
        Assert.Equal("00:00:03:00", video.PreviewFrameTimeCode);
        Assert.Equal("Fall campaign preview", video.ReferenceName);
        Assert.Equal(VideoSpecId, video.SpecId);
        Assert.Equal(AppAssetLibraryAssetState.PrepareForSubmission, video.State);
        Assert.Equal("https://video-ssl.itunes.apple.com/itunes-assets/Video/v4/preview.m3u8", video.VideoAsset);
    }

    [Fact]
    public async Task ChangesThePreviewFrameOfAVideo()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryVideoUpdated.json");

        var response = await client.UpdateAppAssetLibraryVideoAsync(
            VideoId,
            new AppAssetLibraryVideoUpdateRequest
            {
                Data = new AppAssetLibraryVideoUpdateRequestData
                {
                    Id = VideoId,
                    Attributes = new AppAssetLibraryVideoUpdateRequestDataAttributes { PreviewFrameTimeCode = "00:00:05:00" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Patch, "/v1/appAssetLibraryVideos/" + VideoId, "models.assetlibraryVideoUpdateRequest.json");
        Assert.Equal("00:00:05:00", response.Data.Attributes!.PreviewFrameTimeCode);
        Assert.Equal(AppMediaPreviewFrameImageStateState.Processing, response.Data.Attributes.PreviewFrameImage!.State!.State);
    }

    [Fact]
    public async Task SendsEveryAttributeOfAVideoUpdate()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryVideo.json");

        await client.UpdateAppAssetLibraryVideoAsync(
            VideoId,
            new AppAssetLibraryVideoUpdateRequest
            {
                Data = new AppAssetLibraryVideoUpdateRequestData
                {
                    Id = VideoId,
                    Attributes = new AppAssetLibraryVideoUpdateRequestDataAttributes
                    {
                        Archived = false,
                        ReferenceName = "Fall",
                        Uploaded = true
                    }
                }
            },
            TestContext.Current.CancellationToken);

        TestUtilities.AssertJsonEquivalent(
            """
            {"data":{"type":"appAssetLibraryVideos","id":"3b100005-e036-8f0b-8021-77aa41c6b502",
            "attributes":{"archived":false,"referenceName":"Fall","uploaded":true}}}
            """,
            handler.CapturedRequestBody);
    }

    /// <summary>
    /// Apple's schema describes the state as an object, and its example responses carry a string.
    /// </summary>
    [Fact]
    public async Task ReadsThePreviewFrameStateAsApplesSchemaHasIt()
    {
        var (client, _) = TestUtilities.GetClientWithBody(
            """
            {"data":{"type":"appAssetLibraryVideos","id":"1","attributes":{"state":"PREPARE_FOR_SUBMISSION","previewFrameImage":{
            "state":{"state":"FAILED","errors":[{"code":"E","description":"Too late."}],"warnings":[{"code":"W","description":"Dark."}]}}}}}
            """);

        var response = await client.GetAppAssetLibraryVideoAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        var state = response.Data.Attributes!.PreviewFrameImage!.State!;
        Assert.Equal(AppMediaPreviewFrameImageStateState.Failed, state.State);
        Assert.Equal("Too late.", Assert.Single(state.Errors!).Description);
        Assert.Equal("W", Assert.Single(state.Warnings!).Code);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("\"SOMETHING_NEW\"")]
    [InlineData("""{"state":"SOMETHING_NEW"}""")]
    public async Task ReadsAPreviewFrameStateItDoesNotKnow(string state)
    {
        var (client, _) = TestUtilities.GetClientWithBody(
            """{"data":{"type":"appAssetLibraryVideos","id":"1","attributes":{"previewFrameImage":{"state":STATE}}}}""".Replace("STATE", state));

        var response = await client.GetAppAssetLibraryVideoAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        var expected = state.Contains("SOMETHING_NEW") ? AppMediaPreviewFrameImageStateState._Unmapped : (AppMediaPreviewFrameImageStateState?)null;
        Assert.Equal(expected, response.Data.Attributes!.PreviewFrameImage!.State?.State);
    }

    [Fact]
    public async Task PlacesAnImage()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryPlacementCreated.json", HttpStatusCode.Created);

        var response = await client.CreateAppAssetLibraryPlacementAsync(
            new AppAssetLibraryPlacementCreateRequest
            {
                Data = new AppAssetLibraryPlacementCreateRequestData
                {
                    Attributes = new AppAssetLibraryPlacementCreateRequestDataAttributes
                    {
                        PlacementType = AppAssetLibraryPlacementType.AppScreenshot,
                        PlacementGroup = PlacementGroup
                    },
                    Relationships = new AppAssetLibraryPlacementCreateRequestDataRelationships
                    {
                        Image = RelationshipDeclaration.To("appAssetLibraryImages", ImageId),
                        AppStoreVersionLocalization = RelationshipDeclaration.To("appStoreVersionLocalizations", "b3a9b4c2-d2de-43f4-ad8c-71c5ebe301d1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/appAssetLibraryPlacements", "models.assetlibraryPlacementCreateRequest.json");
        Assert.Equal(PlacementId, response.Data.Id);
        Assert.Equal(ImageId, response.Data.Relationships!["image"].ToOne()!.Id);

        var placement = response.Data.Attributes!;
        Assert.Equal(AppAssetLibraryMediaType.Image, placement.MediaType);
        Assert.Equal(AppAssetLibraryPlacementType.AppScreenshot, placement.PlacementType);
        Assert.Equal(PlacementGroup, placement.PlacementGroup);
        Assert.Equal(DateTimeOffset.Parse("2026-08-11T22:45:27Z"), placement.CreatedDate);
        Assert.Equal(DateTimeOffset.Parse("2026-08-11T22:45:27Z"), placement.LastModifiedDate);
        Assert.Equal(AppAssetLibraryPlacementState.ParentPrepareForSubmission, placement.State);
        Assert.Null(placement.StateDetails);
    }

    // The request Apple's "Placing assets on your App Store surfaces" guide sends for an app preview.
    [Fact]
    public async Task PlacesAVideo()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryPlacementCreated.json", HttpStatusCode.Created);

        await client.CreateAppAssetLibraryPlacementAsync(
            new AppAssetLibraryPlacementCreateRequest
            {
                Data = new AppAssetLibraryPlacementCreateRequestData
                {
                    Attributes = new AppAssetLibraryPlacementCreateRequestDataAttributes
                    {
                        PlacementType = AppAssetLibraryPlacementType.AppPreview,
                        PlacementGroup = PlacementGroup
                    },
                    Relationships = new AppAssetLibraryPlacementCreateRequestDataRelationships
                    {
                        Video = RelationshipDeclaration.To("appAssetLibraryVideos", "c2d3e4f5-6789-01ab-cdef-234567890abc"),
                        AppStoreVersionLocalization = RelationshipDeclaration.To("appStoreVersionLocalizations", "b3a9b4c2-d2de-43f4-ad8c-71c5ebe301d1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        TestUtilities.AssertJsonEquivalent(
            """
            {
              "data": {
                "type": "appAssetLibraryPlacements",
                "attributes": { "placementType": "APP_PREVIEW", "placementGroup": "IPHONE_DYNAMIC_ISLAND_LARGE_PROFILE" },
                "relationships": {
                  "video": { "data": { "type": "appAssetLibraryVideos", "id": "c2d3e4f5-6789-01ab-cdef-234567890abc" } },
                  "appStoreVersionLocalization": { "data": { "type": "appStoreVersionLocalizations", "id": "b3a9b4c2-d2de-43f4-ad8c-71c5ebe301d1" } }
                }
              }
            }
            """,
            handler.CapturedRequestBody);
    }

    [Fact]
    public async Task ReadsAPlacementWithItsImage()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryPlacementWithImage.json");

        var response = await client.GetAppAssetLibraryPlacementAsync(
            PlacementId,
            new AppStoreConnectQuery().Include("image").Fields("appAssetLibraryImages", "referenceName", "state"),
            TestContext.Current.CancellationToken);

        Assert.Equal(
            BaseUrl + "/v1/appAssetLibraryPlacements/" + PlacementId + "?include=image&fields[appAssetLibraryImages]=referenceName,state",
            handler.CapturedRequest!.RequestUri!.ToString());
        Assert.True(response.TryGetIncluded<AppAssetLibraryImage>("appAssetLibraryImages", ImageId, out var image));
        Assert.Equal("Menu screen", image.Attributes!.ReferenceName);
        Assert.Equal(AppAssetLibraryAssetState.PrepareForSubmission, image.Attributes.State);
    }

    [Fact]
    public async Task OrdersThePlacementsOfAGroup()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryPlacementOrderingRequestCreated.json", HttpStatusCode.Created);
        string[] order = ["1e800005-e036-8f0b-8f37-9c5cc67e23a1", PlacementId];

        var response = await client.CreateAppAssetLibraryPlacementOrderingRequestAsync(
            new AppAssetLibraryPlacementOrderingRequestCreateRequest
            {
                Data = new AppAssetLibraryPlacementOrderingRequestCreateRequestData
                {
                    Attributes = new AppAssetLibraryPlacementOrderingRequestCreateRequestDataAttributes { PlacementGroup = PlacementGroup },
                    Relationships = new AppAssetLibraryPlacementOrderingRequestCreateRequestDataRelationships
                    {
                        OrderedPlacements = RelationshipDeclarationList.To("appAssetLibraryPlacements", order),
                        AppStoreVersionLocalization = RelationshipDeclaration.To("appStoreVersionLocalizations", "b3a9b4c2-d2de-43f4-ad8c-71c5ebe301d1")
                    }
                }
            },
            new AppStoreConnectQuery().Include("orderedPlacements"),
            TestContext.Current.CancellationToken);

        AssertSent(
            handler,
            HttpMethod.Post,
            "/v1/appAssetLibraryPlacementOrderingRequests?include=orderedPlacements",
            "models.assetlibraryPlacementOrderingRequestCreateRequest.json");
        Assert.Equal("24f44809-07db-497e-8ea9-153baedd0771", response.Data.Id);
        Assert.Equal(order, response.Data.Relationships!["orderedPlacements"].ToMany().Select(placement => placement.Id));
    }

    [Fact]
    public async Task ReadsTheReferenceData()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.assetlibraryRefData.json");

        var response = await client.ListAppAssetLibraryRefDataAsync(
            new AppStoreConnectQuery().Filter("features", "APP_STORE_VERSIONS"),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/appAssetLibraryRefData?filter[features]=APP_STORE_VERSIONS", handler.CapturedRequest!.RequestUri!.ToString());

        var catalog = Assert.Single(response.Data).Attributes!;

        var feature = Assert.Single(catalog.Features!);
        Assert.Equal(AppAssetLibraryFeature.AppStoreVersions, feature.FeatureId);
        var policy = Assert.Single(feature.PlacementPolicies!);
        Assert.Equal(AppAssetLibraryPlacementType.AppScreenshot, policy.PlacementType);
        var limit = Assert.Single(policy.GroupLimits!);
        Assert.Equal([PlacementGroup, "MAC_PROFILE"], limit.GroupIds!);
        Assert.Equal(10, limit.MaxCount);

        var group = Assert.Single(catalog.PlacementProfileGroups!);
        Assert.Equal(PlacementGroup, group.PlacementProfileGroupId);
        Assert.Equal(AppAssetLibraryPlacementPlatform.IphoneAppStore, group.Platform);
        Assert.Equal(AppAssetLibraryDisplayClass.IphoneDynamicIslandLargeDisplay, group.DisplayClassId);

        var image = Assert.Single(catalog.ImageSpecs!);
        Assert.Equal(ImageSpecId, image.SpecId);
        Assert.Equal("i1290x2796a0", image.ShortName);
        Assert.Equal(1290, image.Dimensions!.MinWidth);
        Assert.Equal(1290, image.Dimensions.MaxWidth);
        Assert.Equal(2796, image.Dimensions.MinHeight);
        Assert.Equal(2796, image.Dimensions.MaxHeight);
        Assert.Equal("6:13", image.AspectRatio);
        Assert.Equal([AppAssetLibraryPlacementType.AppScreenshot, AppAssetLibraryPlacementType.ImessageAppScreenshot], image.CompatiblePlacementTypes!);
        Assert.False(image.AlphaAllowed);
        Assert.Equal([".jpg", ".jpeg", ".png"], image.FileExtensions!);
        Assert.Equal(524288000, image.MaxFileSize);
        Assert.Equal(["image/jpeg", "image/png"], image.MimeTypes!);
        Assert.False(image.UniversalAsset);

        var video = Assert.Single(catalog.VideoSpecs!);
        Assert.Equal(VideoSpecId, video.SpecId);
        Assert.Equal("v886x1920f23~30t15~30u1", video.ShortName);
        Assert.Equal(886, video.Dimensions!.MinWidth);
        Assert.Equal(886, video.Dimensions.MaxWidth);
        Assert.Equal(1920, video.Dimensions.MinHeight);
        Assert.Equal(1920, video.Dimensions.MaxHeight);
        Assert.Equal("6:13", video.AspectRatio);
        Assert.Equal([AppAssetLibraryPlacementType.AppPreview], video.CompatiblePlacementTypes!);
        var frameRate = Assert.Single(video.FrameRates!);
        Assert.Equal(23, frameRate.MinFps);
        Assert.Equal(30, frameRate.MaxFps);
        Assert.Equal("PT15S", video.Duration!.Min);
        Assert.Equal("PT30S", video.Duration.Max);
        Assert.True(video.AudioRequired);
        Assert.Equal([".mp4", ".m4v", ".mov"], video.FileExtensions!);
        Assert.Equal(524288000, video.MaxFileSize);
        Assert.Equal(["video/quicktime", "video/mp4", "video/x-m4v"], video.MimeTypes!);
        Assert.False(video.UniversalAsset);

        var type = Assert.Single(catalog.PlacementTypes!);
        Assert.Equal(AppAssetLibraryPlacementType.AppScreenshot, type.PlacementTypeId);
        Assert.Equal([AppAssetLibraryAssetCategory.AppScreenshotsAndPreviews], type.AcceptsAssetCategories!);
        var mapping = Assert.Single(type.SpecMappings!);
        Assert.Equal(PlacementGroup, mapping.PlacementGroupId);
        Assert.Equal([ImageSpecId], mapping.Specs!);

        var displayClass = Assert.Single(catalog.DisplayClasses!);
        Assert.Equal(AppAssetLibraryDisplayClass.IphoneDynamicIslandLargeDisplay, displayClass.DisplayClassId);
        Assert.Equal(DeviceFamily.Iphone, displayClass.DeviceFamily);
        Assert.Equal(["6.9"], displayClass.ScreenDimensions!);
    }

    [Fact]
    public async Task DecodesReferenceDataForADeviceItDoesNotKnow()
    {
        var (client, _) = TestUtilities.GetClientWithBody(
            """
            {"data":{"type":"appAssetLibraryRefData","id":"1","attributes":{
            "imageSpecs":[{"compatiblePlacementTypes":["NEW_TYPE","APP_SCREENSHOT"]}],
            "displayClasses":[{"displayClassId":"NEW_CLASS","deviceFamily":"NEW_FAMILY"}]}}}
            """);

        var response = await client.GetAppAssetLibraryRefDatumAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(
            [AppAssetLibraryPlacementType._Unmapped, AppAssetLibraryPlacementType.AppScreenshot],
            response.Data.Attributes!.ImageSpecs![0].CompatiblePlacementTypes!);
        Assert.Equal(AppAssetLibraryDisplayClass._Unmapped, response.Data.Attributes.DisplayClasses![0].DisplayClassId);
        Assert.Equal(DeviceFamily._Unmapped, response.Data.Attributes.DisplayClasses[0].DeviceFamily);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/appAssetLibraries/1/images", (client, token) => client.ListImagesForAppAssetLibraryAsync("1", query, token));
        await AssertList("/v1/appAssetLibraries/1/relationships/images", (client, token) => client.ListImageIdsForAppAssetLibraryAsync("1", query, token));
        await AssertList("/v1/appAssetLibraries/1/videos", (client, token) => client.ListVideosForAppAssetLibraryAsync("1", query, token));
        await AssertList("/v1/appAssetLibraries/1/relationships/videos", (client, token) => client.ListVideoIdsForAppAssetLibraryAsync("1", query, token));
        await AssertList("/v1/appAssetLibraryImages/1/placements", (client, token) => client.ListPlacementsForAppAssetLibraryImageAsync("1", query, token));
        await AssertList("/v1/appAssetLibraryImages/1/relationships/placements", (client, token) => client.ListPlacementIdsForAppAssetLibraryImageAsync("1", query, token));
        await AssertList("/v1/appAssetLibraryVideos/1/placements", (client, token) => client.ListPlacementsForAppAssetLibraryVideoAsync("1", query, token));
        await AssertList("/v1/appAssetLibraryVideos/1/relationships/placements", (client, token) => client.ListPlacementIdsForAppAssetLibraryVideoAsync("1", query, token));
        await AssertList("/v1/appAssetLibraryRefData", (client, token) => client.ListAppAssetLibraryRefDataAsync(query, token));
        await AssertList("/v1/appStoreVersionLocalizations/1/placements", (client, token) => client.ListPlacementsForAppStoreVersionLocalizationAsync("1", query, token));
        await AssertList("/v1/appStoreVersionLocalizations/1/relationships/placements", (client, token) => client.ListPlacementIdsForAppStoreVersionLocalizationAsync("1", query, token));
        await AssertList("/v1/appCustomProductPageLocalizations/1/placements", (client, token) => client.ListPlacementsForAppCustomProductPageLocalizationAsync("1", query, token));
        await AssertList("/v1/appCustomProductPageLocalizations/1/relationships/placements", (client, token) => client.ListPlacementIdsForAppCustomProductPageLocalizationAsync("1", query, token));
        await AssertList("/v1/appStoreVersionExperimentTreatmentLocalizations/1/placements", (client, token) => client.ListPlacementsForAppStoreVersionExperimentTreatmentLocalizationAsync("1", query, token));
        await AssertList("/v1/appStoreVersionExperimentTreatmentLocalizations/1/relationships/placements", (client, token) => client.ListPlacementIdsForAppStoreVersionExperimentTreatmentLocalizationAsync("1", query, token));
        await AssertList("/v1/appEventLocalizations/1/placements", (client, token) => client.ListPlacementsForAppEventLocalizationAsync("1", query, token));
        await AssertList("/v1/appEventLocalizations/1/relationships/placements", (client, token) => client.ListPlacementIdsForAppEventLocalizationAsync("1", query, token));

        await AssertRead("/v1/apps/1/assetLibrary?fields[appAssetLibraries]=images", (client, token) => client.GetAppAssetLibraryForAppAsync("1", new AppStoreConnectQuery().Fields("appAssetLibraries", "images"), token));
        await AssertRead("/v1/apps/1/relationships/assetLibrary", (client, token) => client.GetAppAssetLibraryIdForAppAsync("1", token));
        await AssertRead("/v1/appAssetLibraries/1?fields[appAssetLibraries]=images", (client, token) => client.GetAppAssetLibraryAsync("1", new AppStoreConnectQuery().Fields("appAssetLibraries", "images"), token));
        await AssertRead("/v1/appAssetLibraryImages/1?fields[appAssetLibraryImages]=category", (client, token) => client.GetAppAssetLibraryImageAsync("1", new AppStoreConnectQuery().Fields("appAssetLibraryImages", "category"), token));
        await AssertRead("/v1/appAssetLibraryVideos/1?fields[appAssetLibraryVideos]=category", (client, token) => client.GetAppAssetLibraryVideoAsync("1", new AppStoreConnectQuery().Fields("appAssetLibraryVideos", "category"), token));
        await AssertRead("/v1/appAssetLibraryPlacements/1?fields[appAssetLibraryPlacements]=mediaType", (client, token) => client.GetAppAssetLibraryPlacementAsync("1", new AppStoreConnectQuery().Fields("appAssetLibraryPlacements", "mediaType"), token));
        await AssertRead("/v1/appAssetLibraryRefData/1?fields[appAssetLibraryRefData]=features", (client, token) => client.GetAppAssetLibraryRefDatumAsync("1", new AppStoreConnectQuery().Fields("appAssetLibraryRefData", "features"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/appAssetLibraryImages/1", (client, token) => client.DeleteAppAssetLibraryImageAsync("1", token));
        await AssertDelete("/v1/appAssetLibraryVideos/1", (client, token) => client.DeleteAppAssetLibraryVideoAsync("1", token));
        await AssertDelete("/v1/appAssetLibraryPlacements/1", (client, token) => client.DeleteAppAssetLibraryPlacementAsync("1", token));
    }

    private static void AssertSent(TestHttpMessageHandler handler, HttpMethod method, string path, string expectedBody)
    {
        Assert.Equal(method, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path, handler.CapturedRequest.RequestUri!.ToString());
        TestUtilities.AssertJsonEquivalent(TestUtilities.ReadResourceAsString(expectedBody), handler.CapturedRequestBody);
    }

    private static async Task AssertList<T>(
        string path,
        Func<AppStoreConnectAPIClient, CancellationToken, Task<ResourceListResponse<T>>> call) where T : class
    {
        var (client, handler) = TestUtilities.GetClientWithBody("""{"data":[{"type":"things","id":"first"}],"links":{"self":"https://example.com"}}""");

        var response = await call(client, TestContext.Current.CancellationToken);

        Assert.Single(response.Data);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path + "?limit=5", handler.CapturedRequest.RequestUri!.ToString());
    }

    private static async Task AssertRead<T>(
        string path,
        Func<AppStoreConnectAPIClient, CancellationToken, Task<ResourceResponse<T>>> call) where T : class
    {
        var (client, handler) = TestUtilities.GetClientWithBody("""{"data":{"type":"things","id":"first"}}""");

        var response = await call(client, TestContext.Current.CancellationToken);

        Assert.NotNull(response.Data);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path, handler.CapturedRequest.RequestUri!.ToString());
    }

    private static async Task AssertDelete(string path, Func<AppStoreConnectAPIClient, CancellationToken, Task> call)
    {
        var (client, handler) = TestUtilities.GetClientWithJson(null, HttpStatusCode.NoContent);

        await call(client, TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Delete, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path, handler.CapturedRequest.RequestUri!.ToString());
        Assert.Null(handler.CapturedRequestBody);
    }
}
