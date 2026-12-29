using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AppClipAdvancedExperienceTests
{
    private const string Experience =
        """
        {"data":{"type":"appClipAdvancedExperiences","id":"experience-1","attributes":{
        "link":"https://example.com/stores/1","version":1793204321770,"status":"RECEIVED","action":"OPEN","isPoweredBy":true,
        "place":{"placeId":"place-1","names":["Main Street Coffee"],
        "mainAddress":{"fullAddress":"1 Main Street, Springfield","structuredAddress":{"streetAddress":["1 Main Street"],"floor":"2",
        "neighborhood":"Center","locality":"Springfield","stateProvince":"IL","postalCode":"62701","countryCode":"US"}},
        "displayPoint":{"coordinates":{"latitude":39.7817,"longitude":-89.6501},"source":"MANUALLY_PLACED"},
        "mapAction":"RESTAURANT_ORDER_FOOD","relationship":"AUTHORIZED",
        "phoneNumber":{"number":"+12175550100","type":"LANDLINE","intent":"Customer Service"},
        "homePage":"https://example.com","categories":["coffee"]},
        "placeStatus":"MATCHED","businessCategory":"FOOD_AND_DRINK","defaultLanguage":"EN"},
        "relationships":{"localizations":{"data":[{"type":"appClipAdvancedExperienceLocalizations","id":"localization-1"}]}}},
        "included":[{"type":"appClipAdvancedExperienceLocalizations","id":"localization-1",
        "attributes":{"language":"EN","title":"Order at Main Street","subtitle":"Skip the line."}}]}
        """;

    /// <summary>
    /// The attributes of the first one are those of a real response, with other values.
    /// </summary>
    [Fact]
    public async Task ListsTheAdvancedExperiencesOfAnAppClip()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"appClipAdvancedExperiences","id":"experience-1","attributes":{"link":"https://example.com/t",
            "version":1793204321770,"status":"RECEIVED","action":"OPEN","isPoweredBy":false,"place":null,"placeStatus":null,
            "businessCategory":null,"defaultLanguage":"EN"}},
            {"type":"appClipAdvancedExperiences","id":"experience-2","attributes":{"status":"SOMETHING_NEW","action":"NEW",
            "placeStatus":"NEW","businessCategory":"NEW","defaultLanguage":"XX","place":{"mapAction":"NEW","relationship":"NEW",
            "phoneNumber":{"type":"NEW"},"displayPoint":{"source":"NEW"}}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListAdvancedExperiencesForAppClipAsync(
            "clip-1",
            new AppStoreConnectQuery().Filter("status", "RECEIVED").Include("localizations").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClips/clip-1/appClipAdvancedExperiences?filter[status]=RECEIVED&include=localizations&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var attributes = response.Data[0].Attributes!;
        Assert.Equal("https://example.com/t", attributes.Link);
        Assert.Equal(1793204321770, attributes.Version);
        Assert.False(attributes.IsPoweredBy);
        Assert.Null(attributes.Place);
        Assert.Null(attributes.PlaceStatus);
        Assert.Null(attributes.BusinessCategory);

        var unknown = response.Data[1].Attributes!;
        Assert.Equal(AppClipAdvancedExperienceStatus._Unmapped, unknown.Status);
        Assert.Equal(AppClipAction._Unmapped, unknown.Action);
        Assert.Equal(AppClipAdvancedExperiencePlaceStatus._Unmapped, unknown.PlaceStatus);
        Assert.Equal(AppClipAdvancedExperienceBusinessCategory._Unmapped, unknown.BusinessCategory);
        Assert.Equal(AppClipAdvancedExperienceLanguage._Unmapped, unknown.DefaultLanguage);
        Assert.Equal(AppClipAdvancedExperiencePlaceMapAction._Unmapped, unknown.Place!.MapAction);
        Assert.Equal(AppClipAdvancedExperiencePlaceRelationship._Unmapped, unknown.Place.Relationship);
        Assert.Equal(AppClipAdvancedExperiencePlacePhoneNumberType._Unmapped, unknown.Place.PhoneNumber!.Type);
        Assert.Equal(AppClipAdvancedExperiencePlaceDisplayPointSource._Unmapped, unknown.Place.DisplayPoint!.Source);
    }

    [Fact]
    public async Task ReadsAnAdvancedExperienceWithItsPlaceAndItsText()
    {
        var (client, handler) = GetClientWithBody(Experience);

        var response = await client.GetAppClipAdvancedExperienceAsync(
            "experience-1",
            new AppStoreConnectQuery().Include("localizations").Limit("localizations", 50),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClipAdvancedExperiences/experience-1?include=localizations&limit[localizations]=50",
            handler.CapturedRequest.RequestUri!.ToString());

        var attributes = response.Data.Attributes!;
        Assert.Equal("https://example.com/stores/1", attributes.Link);
        Assert.Equal(1793204321770, attributes.Version);
        Assert.Equal(AppClipAdvancedExperienceStatus.Received, attributes.Status);
        Assert.Equal(AppClipAction.Open, attributes.Action);
        Assert.True(attributes.IsPoweredBy);
        Assert.Equal(AppClipAdvancedExperiencePlaceStatus.Matched, attributes.PlaceStatus);
        Assert.Equal(AppClipAdvancedExperienceBusinessCategory.FoodAndDrink, attributes.BusinessCategory);
        Assert.Equal(AppClipAdvancedExperienceLanguage.En, attributes.DefaultLanguage);

        var place = attributes.Place!;
        Assert.Equal("place-1", place.PlaceId);
        Assert.Equal(["Main Street Coffee"], place.Names!);
        Assert.Equal(AppClipAdvancedExperiencePlaceMapAction.RestaurantOrderFood, place.MapAction);
        Assert.Equal(AppClipAdvancedExperiencePlaceRelationship.Authorized, place.Relationship);
        Assert.Equal("https://example.com", place.HomePage);
        Assert.Equal(["coffee"], place.Categories!);
        Assert.Equal("+12175550100", place.PhoneNumber!.Number);
        Assert.Equal(AppClipAdvancedExperiencePlacePhoneNumberType.Landline, place.PhoneNumber.Type);
        Assert.Equal("Customer Service", place.PhoneNumber.Intent);
        Assert.Equal(39.7817, place.DisplayPoint!.Coordinates!.Latitude);
        Assert.Equal(-89.6501, place.DisplayPoint.Coordinates.Longitude);
        Assert.Equal(AppClipAdvancedExperiencePlaceDisplayPointSource.ManuallyPlaced, place.DisplayPoint.Source);
        Assert.Equal("1 Main Street, Springfield", place.MainAddress!.FullAddress);

        var address = place.MainAddress.StructuredAddress!;
        Assert.Equal(["1 Main Street"], address.StreetAddress!);
        Assert.Equal("2", address.Floor);
        Assert.Equal("Center", address.Neighborhood);
        Assert.Equal("Springfield", address.Locality);
        Assert.Equal("IL", address.StateProvince);
        Assert.Equal("62701", address.PostalCode);
        Assert.Equal("US", address.CountryCode);

        var identifier = Assert.Single(response.Data.Relationships!["localizations"].ToMany());
        Assert.True(response.TryGetIncluded<AppClipAdvancedExperienceLocalization>(identifier.Type, identifier.Id, out var localization));
        Assert.Equal(AppClipAdvancedExperienceLanguage.En, localization.Attributes!.Language);
        Assert.Equal("Order at Main Street", localization.Attributes.Title);
        Assert.Equal("Skip the line.", localization.Attributes.Subtitle);
    }

    [Fact]
    public async Task CreatesAnAdvancedExperienceWithItsLanguages()
    {
        var (client, handler) = GetClientWithBody(Experience, HttpStatusCode.Created);

        var response = await client.CreateAppClipAdvancedExperienceAsync(
            new AppClipAdvancedExperienceCreateRequest
            {
                Data = new AppClipAdvancedExperienceCreateRequestData
                {
                    Attributes = new AppClipAdvancedExperienceCreateRequestDataAttributes
                    {
                        Link = "https://example.com/stores/1",
                        DefaultLanguage = AppClipAdvancedExperienceLanguage.En,
                        IsPoweredBy = false,
                        Action = AppClipAction.Open,
                        BusinessCategory = AppClipAdvancedExperienceBusinessCategory.FinancialUsd,
                        Place = new AppClipAdvancedExperienceCreateRequestDataAttributesPlace
                        {
                            PlaceId = "place-1",
                            Names = ["Main Street Coffee"],
                            MainAddress = new AppClipAdvancedExperienceCreateRequestDataAttributesPlaceMainAddress
                            {
                                FullAddress = "1 Main Street, Springfield",
                                StructuredAddress = new AppClipAdvancedExperienceCreateRequestDataAttributesPlaceMainAddressStructuredAddress
                                {
                                    StreetAddress = ["1 Main Street"],
                                    Floor = "2",
                                    Neighborhood = "Center",
                                    Locality = "Springfield",
                                    StateProvince = "IL",
                                    PostalCode = "62701",
                                    CountryCode = "US"
                                }
                            },
                            DisplayPoint = new AppClipAdvancedExperienceCreateRequestDataAttributesPlaceDisplayPoint
                            {
                                Coordinates = new AppClipAdvancedExperienceCreateRequestDataAttributesPlaceDisplayPointCoordinates
                                {
                                    Latitude = 0,
                                    Longitude = -89.6501
                                },
                                Source = AppClipAdvancedExperiencePlaceDisplayPointSource.Calculated
                            },
                            MapAction = AppClipAdvancedExperiencePlaceMapAction.PayToPark,
                            Relationship = AppClipAdvancedExperiencePlaceRelationship.Owner,
                            PhoneNumber = new AppClipAdvancedExperienceCreateRequestDataAttributesPlacePhoneNumber
                            {
                                Number = "+12175550100",
                                Type = AppClipAdvancedExperiencePlacePhoneNumberType.Tollfree,
                                Intent = "Help Desk"
                            },
                            HomePage = "https://example.com",
                            Categories = ["coffee"]
                        }
                    },
                    Relationships = new AppClipAdvancedExperienceCreateRequestDataRelationships
                    {
                        AppClip = RelationshipDeclaration.To("appClips", "clip-1"),
                        HeaderImage = RelationshipDeclaration.To("appClipAdvancedExperienceImages", "image-1"),
                        Localizations = RelationshipDeclarationList.To("appClipAdvancedExperienceLocalizations", "${EN}", "${FR}")
                    }
                },
                Included =
                [
                    InlineLocalization("${EN}", AppClipAdvancedExperienceLanguage.En, "Order", "Skip the line."),
                    InlineLocalization("${FR}", AppClipAdvancedExperienceLanguage.Fr, "Commander", "Sans attendre.")
                ]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appClipAdvancedExperiences",
            """
            {"data":{"type":"appClipAdvancedExperiences","attributes":{"link":"https://example.com/stores/1","defaultLanguage":"EN",
            "isPoweredBy":false,"action":"OPEN","businessCategory":"FINANCIAL_USD","place":{"placeId":"place-1",
            "names":["Main Street Coffee"],"mainAddress":{"fullAddress":"1 Main Street, Springfield","structuredAddress":{
            "streetAddress":["1 Main Street"],"floor":"2","neighborhood":"Center","locality":"Springfield","stateProvince":"IL",
            "postalCode":"62701","countryCode":"US"}},"displayPoint":{"coordinates":{"latitude":0,"longitude":-89.6501},
            "source":"CALCULATED"},"mapAction":"PAY_TO_PARK","relationship":"OWNER","phoneNumber":{"number":"+12175550100",
            "type":"TOLLFREE","intent":"Help Desk"},"homePage":"https://example.com","categories":["coffee"]}},
            "relationships":{"appClip":{"data":{"type":"appClips","id":"clip-1"}},
            "headerImage":{"data":{"type":"appClipAdvancedExperienceImages","id":"image-1"}},
            "localizations":{"data":[{"type":"appClipAdvancedExperienceLocalizations","id":"${EN}"},
            {"type":"appClipAdvancedExperienceLocalizations","id":"${FR}"}]}}},
            "included":[{"type":"appClipAdvancedExperienceLocalizations","id":"${EN}",
            "attributes":{"language":"EN","title":"Order","subtitle":"Skip the line."}},
            {"type":"appClipAdvancedExperienceLocalizations","id":"${FR}",
            "attributes":{"language":"FR","title":"Commander","subtitle":"Sans attendre."}}]}
            """);
        Assert.Equal("experience-1", response.Data.Id);
    }

    [Fact]
    public async Task ChangesAnAdvancedExperience()
    {
        var (client, handler) = GetClientWithBody(Experience);

        var response = await client.UpdateAppClipAdvancedExperienceAsync(
            "experience-1",
            new AppClipAdvancedExperienceUpdateRequest
            {
                Data = new AppClipAdvancedExperienceUpdateRequestData
                {
                    Id = "experience-1",
                    Attributes = new AppClipAdvancedExperienceUpdateRequestDataAttributes
                    {
                        Action = AppClipAction.View,
                        IsPoweredBy = true,
                        BusinessCategory = null,
                        DefaultLanguage = AppClipAdvancedExperienceLanguage.En,
                        Place = new AppClipAdvancedExperienceUpdateRequestDataAttributesPlace
                        {
                            PlaceId = "place-1",
                            Names = ["Main Street Coffee"],
                            MainAddress = new AppClipAdvancedExperienceUpdateRequestDataAttributesPlaceMainAddress
                            {
                                StructuredAddress = new AppClipAdvancedExperienceUpdateRequestDataAttributesPlaceMainAddressStructuredAddress { Locality = "Springfield" }
                            },
                            DisplayPoint = new AppClipAdvancedExperienceUpdateRequestDataAttributesPlaceDisplayPoint
                            {
                                Coordinates = new AppClipAdvancedExperienceUpdateRequestDataAttributesPlaceDisplayPointCoordinates
                                {
                                    Latitude = 39.7817,
                                    Longitude = -89.6501
                                }
                            },
                            PhoneNumber = new AppClipAdvancedExperienceUpdateRequestDataAttributesPlacePhoneNumber { Number = "+12175550100" },
                            Relationship = AppClipAdvancedExperiencePlaceRelationship.Other
                        }
                    },
                    Relationships = new AppClipAdvancedExperienceUpdateRequestDataRelationships
                    {
                        AppClip = RelationshipDeclaration.To("appClips", "clip-1"),
                        HeaderImage = RelationshipDeclaration.To("appClipAdvancedExperienceImages", "image-2"),
                        Localizations = RelationshipDeclarationList.To("appClipAdvancedExperienceLocalizations", "${EN}")
                    }
                },
                Included = [InlineLocalization("${EN}", AppClipAdvancedExperienceLanguage.En, "Order", "Skip the line.")]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appClipAdvancedExperiences/experience-1",
            """
            {"data":{"type":"appClipAdvancedExperiences","id":"experience-1","attributes":{"action":"VIEW","isPoweredBy":true,
            "businessCategory":null,"defaultLanguage":"EN","place":{"placeId":"place-1","names":["Main Street Coffee"],
            "mainAddress":{"structuredAddress":{"locality":"Springfield"}},
            "displayPoint":{"coordinates":{"latitude":39.7817,"longitude":-89.6501}},
            "phoneNumber":{"number":"+12175550100"},"relationship":"OTHER"}},
            "relationships":{"appClip":{"data":{"type":"appClips","id":"clip-1"}},
            "headerImage":{"data":{"type":"appClipAdvancedExperienceImages","id":"image-2"}},
            "localizations":{"data":[{"type":"appClipAdvancedExperienceLocalizations","id":"${EN}"}]}}},
            "included":[{"type":"appClipAdvancedExperienceLocalizations","id":"${EN}",
            "attributes":{"language":"EN","title":"Order","subtitle":"Skip the line."}}]}
            """);
        Assert.Equal("experience-1", response.Data.Id);
    }

    [Fact]
    public async Task RemovesAnAdvancedExperienceAndSendsNothingElse()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appClipAdvancedExperiences","id":"experience-1","attributes":{"status":"DEACTIVATED"}}}""");

        var response = await client.UpdateAppClipAdvancedExperienceAsync(
            "experience-1",
            new AppClipAdvancedExperienceUpdateRequest
            {
                Data = new AppClipAdvancedExperienceUpdateRequestData
                {
                    Id = "experience-1",
                    Attributes = new AppClipAdvancedExperienceUpdateRequestDataAttributes { Removed = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appClipAdvancedExperiences/experience-1",
            """{"data":{"type":"appClipAdvancedExperiences","id":"experience-1","attributes":{"removed":true}}}""");
        Assert.Equal(AppClipAdvancedExperienceStatus.Deactivated, response.Data.Attributes!.Status);
    }

    [Fact]
    public async Task ReservesReadsAndCommitsAnImage()
    {
        var token = TestContext.Current.CancellationToken;
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appClipAdvancedExperienceImages","id":"image-1","attributes":{"fileSize":2048,"fileName":"store.png",
            "uploadOperations":[{"method":"PUT","url":"https://upload.example.apple.com/1","length":2048,"offset":0}],
            "assetDeliveryState":{"state":"AWAITING_UPLOAD"}}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateAppClipAdvancedExperienceImageAsync(
            new AppClipAdvancedExperienceImageCreateRequest
            {
                Data = new AppClipAdvancedExperienceImageCreateRequestData
                {
                    Attributes = new AppClipAdvancedExperienceImageCreateRequestDataAttributes { FileSize = 2048, FileName = "store.png" }
                }
            },
            token);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appClipAdvancedExperienceImages",
            """{"data":{"type":"appClipAdvancedExperienceImages","attributes":{"fileSize":2048,"fileName":"store.png"}}}""");
        Assert.Equal("image-1", response.Data.Id);
        Assert.Equal(2048, response.Data.Attributes!.FileSize);
        Assert.Equal("store.png", response.Data.Attributes.FileName);
        Assert.Equal(2048, Assert.Single(response.Data.Attributes.UploadOperations!).Length);

        const string complete =
            """
            {"data":{"type":"appClipAdvancedExperienceImages","id":"image-1","attributes":{
            "sourceFileChecksum":"1a79a4d60de6718e8e5b326e338ae533",
            "imageAsset":{"templateUrl":"https://example.com/{w}x{h}bb.{f}","width":1800,"height":1200},
            "assetDeliveryState":{"state":"COMPLETE"}}}}
            """;

        (client, handler) = GetClientWithBody(complete);
        await client.UpdateAppClipAdvancedExperienceImageAsync(
            "image-1",
            new AppClipAdvancedExperienceImageUpdateRequest
            {
                Data = new AppClipAdvancedExperienceImageUpdateRequestData
                {
                    Id = "image-1",
                    Attributes = new AppClipAdvancedExperienceImageUpdateRequestDataAttributes
                    {
                        SourceFileChecksum = "1a79a4d60de6718e8e5b326e338ae533",
                        Uploaded = true
                    }
                }
            },
            token);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appClipAdvancedExperienceImages/image-1",
            """
            {"data":{"type":"appClipAdvancedExperienceImages","id":"image-1",
            "attributes":{"sourceFileChecksum":"1a79a4d60de6718e8e5b326e338ae533","uploaded":true}}}
            """);

        (client, handler) = GetClientWithBody(complete);
        response = await client.GetAppClipAdvancedExperienceImageAsync(
            "image-1",
            new AppStoreConnectQuery().Fields("appClipAdvancedExperienceImages", "assetDeliveryState"),
            token);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClipAdvancedExperienceImages/image-1?fields[appClipAdvancedExperienceImages]=assetDeliveryState",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("1a79a4d60de6718e8e5b326e338ae533", response.Data.Attributes!.SourceFileChecksum);
        Assert.Equal(1200, response.Data.Attributes.ImageAsset!.Height);
        Assert.Equal(AppMediaAssetStateState.Complete, response.Data.Attributes.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task ReadsTheCachedAndTheCurrentDomainStatusOfAnAppClip()
    {
        const string status =
            """
            {"data":{"type":"appClipDomainStatuses","id":"status-1","attributes":{"lastUpdatedDate":"2026-12-01T09:30:00Z","domains":[
            {"domain":"example.com","isValid":true,"lastUpdatedDate":"2026-12-01T09:00:00Z"},
            {"domain":"clip.example.com","isValid":false,"errorCode":"CANNOT_REACH_AASA_FILE"},
            {"domain":"new.example.com","isValid":false,"errorCode":"SOMETHING_NEW"}]}}}
            """;
        var query = new AppStoreConnectQuery().Fields("appClipDomainStatuses", "domains");
        var token = TestContext.Current.CancellationToken;

        var (client, handler) = GetClientWithBody(status);
        var response = await client.GetAppClipDomainCacheStatusForBuildBundleAsync("bundle-1", query, token);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/buildBundles/bundle-1/appClipDomainCacheStatus?fields[appClipDomainStatuses]=domains",
            handler.CapturedRequest.RequestUri!.ToString());

        var attributes = response.Data.Attributes!;
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:30:00Z"), attributes.LastUpdatedDate);
        Assert.Equal("example.com", attributes.Domains![0].Domain);
        Assert.True(attributes.Domains[0].IsValid);
        Assert.Null(attributes.Domains[0].ErrorCode);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:00:00Z"), attributes.Domains[0].LastUpdatedDate);
        Assert.False(attributes.Domains[1].IsValid);
        Assert.Equal(AppClipDomainStatusErrorCode.CannotReachAasaFile, attributes.Domains[1].ErrorCode);
        Assert.Equal(AppClipDomainStatusErrorCode._Unmapped, attributes.Domains[2].ErrorCode);

        (client, handler) = GetClientWithBody(status);
        response = await client.GetAppClipDomainDebugStatusForBuildBundleAsync("bundle-1", query, token);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/buildBundles/bundle-1/appClipDomainDebugStatus?fields[appClipDomainStatuses]=domains",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("status-1", response.Data.Id);
    }

    private static AppClipAdvancedExperienceLocalizationInlineCreate InlineLocalization(
        string id,
        AppClipAdvancedExperienceLanguage language,
        string title,
        string subtitle) =>
        new()
        {
            Id = id,
            Attributes = new AppClipAdvancedExperienceLocalizationInlineCreateAttributes
            {
                Language = language,
                Title = title,
                Subtitle = subtitle
            }
        };
}
