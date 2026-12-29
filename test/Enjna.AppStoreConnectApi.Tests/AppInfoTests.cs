using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AppInfoTests
{
    private const string AppInfoId = "61d77dc2-9313-4330-b169-d179277ccfc4";

    private const string DeclarationId = "26b5c300-1814-4b7a-8ec9-5411ecf36305";

    [Fact]
    public async Task ListsApplesExampleOfAppInformation()
    {
        var (client, handler) = GetClientWithJson("models.appInfosResponse.json");

        var response = await client.ListAppInfosForAppAsync(
            "1234567890",
            new AppStoreConnectQuery().Include("primaryCategory").Limit(2),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/apps/1234567890/appInfos?include=primaryCategory&limit=2", handler.CapturedRequest.RequestUri!.ToString());

        var appInfo = Assert.Single(response.Data);
        Assert.Equal("appInfos", appInfo.Type);
        Assert.Equal("726ad1bb-3e1e-40eb-a986-d8a9897e4f1d", appInfo.Id);
        Assert.Equal(
            BaseUrl + "/v1/appInfos/726ad1bb-3e1e-40eb-a986-d8a9897e4f1d/appInfoLocalizations",
            appInfo.Relationships!["appInfoLocalizations"].Links!.Related);
        Assert.Equal(1, response.Meta!.Paging.Total);
    }

    [Fact]
    public async Task TellsTheLiveAppInformationFromTheOneForTheNextVersion()
    {
        var (client, _) = GetClientWithBody(
            """
            {"data":[{"type":"appInfos","id":"live","attributes":{"state":"READY_FOR_DISTRIBUTION"}},
            {"type":"appInfos","id":"next","attributes":{"state":"PREPARE_FOR_SUBMISSION"}},
            {"type":"appInfos","id":"new","attributes":{"state":"SOMETHING_NEW"}}]}
            """);

        var response = await client.ListAppInfosForAppAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(AppInfoState.ReadyForDistribution, response.Data[0].Attributes!.State);
        Assert.Equal(AppInfoState.PrepareForSubmission, response.Data[1].Attributes!.State);
        Assert.Equal(AppInfoState._Unmapped, response.Data[2].Attributes!.State);
    }

    [Fact]
    public async Task ChangesTheCategoriesOfApplesExample()
    {
        var (client, handler) = GetClientWithJson("models.appInfoUpdated.json");

        var response = await client.UpdateAppInfoAsync(
            AppInfoId,
            new AppInfoUpdateRequest
            {
                Data = new AppInfoUpdateRequestData
                {
                    Id = AppInfoId,
                    Relationships = new AppInfoUpdateRequestDataRelationships
                    {
                        PrimaryCategory = RelationshipDeclaration.To("appCategories", "GAMES"),
                        PrimarySubcategoryOne = RelationshipDeclaration.To("appCategories", "GAMES_SPORTS"),
                        PrimarySubcategoryTwo = RelationshipDeclaration.To("appCategories", "GAMES_ROLE_PLAYING")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Patch, "/v1/appInfos/" + AppInfoId, "models.appInfoUpdateRequest.json");
        Assert.Equal(AppInfoId, response.Data.Id);
    }

    [Fact]
    public async Task ChangesTheSecondaryCategories()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"appInfos","id":"info-1"}}""");

        await client.UpdateAppInfoAsync(
            "info-1",
            new AppInfoUpdateRequest
            {
                Data = new AppInfoUpdateRequestData
                {
                    Id = "info-1",
                    Relationships = new AppInfoUpdateRequestDataRelationships
                    {
                        SecondaryCategory = RelationshipDeclaration.To("appCategories", "GAMES"),
                        SecondarySubcategoryOne = RelationshipDeclaration.To("appCategories", "GAMES_PUZZLE"),
                        SecondarySubcategoryTwo = RelationshipDeclaration.To("appCategories", "GAMES_STRATEGY")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appInfos/info-1",
            """
            {"data":{"type":"appInfos","id":"info-1","relationships":{
            "secondaryCategory":{"data":{"type":"appCategories","id":"GAMES"}},
            "secondarySubcategoryOne":{"data":{"type":"appCategories","id":"GAMES_PUZZLE"}},
            "secondarySubcategoryTwo":{"data":{"type":"appCategories","id":"GAMES_STRATEGY"}}}}}
            """);
    }

    [Fact]
    public async Task AddsTheLanguageOfApplesExample()
    {
        var (client, handler) = GetClientWithJson("models.appInfoLocalizationCreated.json", HttpStatusCode.Created);

        var response = await client.CreateAppInfoLocalizationAsync(
            new AppInfoLocalizationCreateRequest
            {
                Data = new AppInfoLocalizationCreateRequestData
                {
                    Attributes = new AppInfoLocalizationCreateRequestDataAttributes
                    {
                        Locale = "en-US",
                        Name = "Forest Explorer",
                        Subtitle = "Hikes, trails, and maps",
                        PrivacyPolicyUrl = "https://forestexplorer.apple.com/privacy-simple"
                    },
                    Relationships = new AppInfoLocalizationCreateRequestDataRelationships
                    {
                        AppInfo = RelationshipDeclaration.To("appInfos", "9c8e7e2b-07a8-45d9-8951-948507275bc6")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/appInfoLocalizations", "models.appInfoLocalizationCreateRequest.json");

        // Apple's example answers a request for en-US with en-GB.
        var localization = response.Data.Attributes!;
        Assert.Equal("en-GB", localization.Locale);
        Assert.Equal("Forest Explorer", localization.Name);
        Assert.Equal("Hikes, trails, and maps", localization.Subtitle);
        Assert.Equal("https://forestexplorer.apple.com/privacy-simple", localization.PrivacyPolicyUrl);
        Assert.Null(localization.PrivacyPolicyText);
    }

    [Fact]
    public async Task ChangesALocalizationAndClearsItsSubtitle()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appInfoLocalizations","id":"localization-1","attributes":{"locale":"fr-FR","name":"Lait parfait","subtitle":null,
            "privacyPolicyUrl":"https://example.com/privacy","privacyChoicesUrl":"https://example.com/choices","privacyPolicyText":"We keep nothing."}}}
            """);

        var response = await client.UpdateAppInfoLocalizationAsync(
            "localization-1",
            new AppInfoLocalizationUpdateRequest
            {
                Data = new AppInfoLocalizationUpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new AppInfoLocalizationUpdateRequestDataAttributes
                    {
                        Name = "Lait parfait",
                        Subtitle = null,
                        PrivacyPolicyUrl = "https://example.com/privacy",
                        PrivacyChoicesUrl = "https://example.com/choices",
                        PrivacyPolicyText = "We keep nothing."
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appInfoLocalizations/localization-1",
            """
            {"data":{"type":"appInfoLocalizations","id":"localization-1","attributes":{"name":"Lait parfait","subtitle":null,
            "privacyPolicyUrl":"https://example.com/privacy","privacyChoicesUrl":"https://example.com/choices","privacyPolicyText":"We keep nothing."}}}
            """);
        Assert.Equal("https://example.com/choices", response.Data.Attributes!.PrivacyChoicesUrl);
        Assert.Equal("We keep nothing.", response.Data.Attributes.PrivacyPolicyText);
    }

    [Fact]
    public async Task ReadsApplesExampleOfAnOlderDeclaration()
    {
        var (client, handler) = GetClientWithJson("models.ageRatingDeclarationResponse.json");

        var response = await client.GetAgeRatingDeclarationForAppInfoAsync(
            "info-1",
            new AppStoreConnectQuery().Fields("ageRatingDeclarations", "contests", "gambling", "kidsAgeBand", "violenceRealistic"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appInfos/info-1/ageRatingDeclaration?fields[ageRatingDeclarations]=contests,gambling,kidsAgeBand,violenceRealistic",
            handler.CapturedRequest.RequestUri!.ToString());

        var answers = response.Data.Attributes!;
#pragma warning disable CS0618 // Apple deprecated this value in 4.1, and its example still returns it.
        Assert.Equal(AgeRatingDeclarationFrequency.FrequentOrIntense, answers.Contests);
#pragma warning restore CS0618
        Assert.Equal(AgeRatingDeclarationFrequency.None, answers.ViolenceRealistic);
        Assert.False(answers.Gambling);
        Assert.Null(answers.KidsAgeBand);
    }

    [Fact]
    public async Task SendsApplesExampleOfAnAgeRatingUpdate()
    {
        var (client, handler) = GetClientWithJson("models.ageRatingDeclarationUpdated.json");

        var response = await client.UpdateAgeRatingDeclarationAsync(
            DeclarationId,
            new AgeRatingDeclarationUpdateRequest
            {
                Data = new AgeRatingDeclarationUpdateRequestData
                {
                    Id = DeclarationId,
                    Attributes = new AgeRatingDeclarationUpdateRequestDataAttributes
                    {
                        AlcoholTobaccoOrDrugUseOrReferences = AgeRatingDeclarationFrequency.None,
                        Contests = AgeRatingDeclarationFrequency.None,
                        Gambling = true,
                        GamblingSimulated = AgeRatingDeclarationFrequency.None,
                        MedicalOrTreatmentInformation = AgeRatingDeclarationFrequency.None,
                        ProfanityOrCrudeHumor = AgeRatingDeclarationFrequency.None,
                        SexualContentGraphicAndNudity = AgeRatingDeclarationFrequency.None,
                        SexualContentOrNudity = AgeRatingDeclarationFrequency.None,
                        HorrorOrFearThemes = AgeRatingDeclarationFrequency.None,
                        MatureOrSuggestiveThemes = AgeRatingDeclarationFrequency.None,
                        UnrestrictedWebAccess = true,
                        ViolenceCartoonOrFantasy = AgeRatingDeclarationFrequency.None,
                        ViolenceRealisticProlongedGraphicOrSadistic = AgeRatingDeclarationFrequency.None,
                        ViolenceRealistic = AgeRatingDeclarationFrequency.None,
                        KidsAgeBand = null
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Patch, "/v1/ageRatingDeclarations/" + DeclarationId, "models.ageRatingDeclarationUpdateRequest.json");
        Assert.True(response.Data.Attributes!.Gambling);
        Assert.True(response.Data.Attributes.UnrestrictedWebAccess);
    }

    [Fact]
    public async Task SendsAndReadsEveryAnswerOfAnAgeRatingDeclaration()
    {
        const string body =
            """
            {"data":{"type":"ageRatingDeclarations","id":"declaration-1","attributes":{"advertising":true,"alcoholTobaccoOrDrugUseOrReferences":"INFREQUENT",
            "contests":"FREQUENT","gambling":false,"gamblingSimulated":"INFREQUENT","gunsOrOtherWeapons":"FREQUENT","healthOrWellnessTopics":true,
            "kidsAgeBand":"SIX_TO_EIGHT","lootBox":true,"medicalOrTreatmentInformation":"INFREQUENT","messagingAndChat":true,"parentalControls":true,
            "profanityOrCrudeHumor":"FREQUENT","ageAssurance":true,"sexualContentGraphicAndNudity":"NONE","sexualContentOrNudity":"INFREQUENT",
            "socialMedia":true,"socialMediaAgeRestricted":false,"sharedLocation":true,"datingAndRelationships":false,"horrorOrFearThemes":"FREQUENT",
            "matureOrSuggestiveThemes":"INFREQUENT","unrestrictedWebAccess":false,"userGeneratedContent":true,"violenceCartoonOrFantasy":"FREQUENT",
            "violenceRealisticProlongedGraphicOrSadistic":"NONE","violenceRealistic":"INFREQUENT","ageRatingOverrideV2":"EIGHTEEN_PLUS",
            "koreaAgeRatingOverride":"FIFTEEN_PLUS","gracRatingClassificationNumber":"CC-OM-000000-000","developerAgeRatingInfoUrl":"https://example.com/ages"}}}
            """;
        var (client, handler) = GetClientWithBody(body);

        var response = await client.UpdateAgeRatingDeclarationAsync(
            "declaration-1",
            new AgeRatingDeclarationUpdateRequest
            {
                Data = new AgeRatingDeclarationUpdateRequestData
                {
                    Id = "declaration-1",
                    Attributes = new AgeRatingDeclarationUpdateRequestDataAttributes
                    {
                        Advertising = true,
                        AlcoholTobaccoOrDrugUseOrReferences = AgeRatingDeclarationFrequency.Infrequent,
                        Contests = AgeRatingDeclarationFrequency.Frequent,
                        Gambling = false,
                        GamblingSimulated = AgeRatingDeclarationFrequency.Infrequent,
                        GunsOrOtherWeapons = AgeRatingDeclarationFrequency.Frequent,
                        HealthOrWellnessTopics = true,
                        KidsAgeBand = KidsAgeBand.SixToEight,
                        LootBox = true,
                        MedicalOrTreatmentInformation = AgeRatingDeclarationFrequency.Infrequent,
                        MessagingAndChat = true,
                        ParentalControls = true,
                        ProfanityOrCrudeHumor = AgeRatingDeclarationFrequency.Frequent,
                        AgeAssurance = true,
                        SexualContentGraphicAndNudity = AgeRatingDeclarationFrequency.None,
                        SexualContentOrNudity = AgeRatingDeclarationFrequency.Infrequent,
                        SocialMedia = true,
                        SocialMediaAgeRestricted = false,
                        SharedLocation = true,
                        DatingAndRelationships = false,
                        HorrorOrFearThemes = AgeRatingDeclarationFrequency.Frequent,
                        MatureOrSuggestiveThemes = AgeRatingDeclarationFrequency.Infrequent,
                        UnrestrictedWebAccess = false,
                        UserGeneratedContent = true,
                        ViolenceCartoonOrFantasy = AgeRatingDeclarationFrequency.Frequent,
                        ViolenceRealisticProlongedGraphicOrSadistic = AgeRatingDeclarationFrequency.None,
                        ViolenceRealistic = AgeRatingDeclarationFrequency.Infrequent,
                        AgeRatingOverrideV2 = AgeRatingOverrideV2.EighteenPlus,
                        KoreaAgeRatingOverride = KoreaAgeRatingOverride.FifteenPlus,
                        GracRatingClassificationNumber = "CC-OM-000000-000",
                        DeveloperAgeRatingInfoUrl = "https://example.com/ages"
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(handler, HttpMethod.Patch, "/v1/ageRatingDeclarations/declaration-1", body);

        var answers = response.Data.Attributes!;
        Assert.True(answers.Advertising);
        Assert.Equal(AgeRatingDeclarationFrequency.Infrequent, answers.AlcoholTobaccoOrDrugUseOrReferences);
        Assert.Equal(AgeRatingDeclarationFrequency.Frequent, answers.Contests);
        Assert.False(answers.Gambling);
        Assert.Equal(AgeRatingDeclarationFrequency.Infrequent, answers.GamblingSimulated);
        Assert.Equal(AgeRatingDeclarationFrequency.Frequent, answers.GunsOrOtherWeapons);
        Assert.True(answers.HealthOrWellnessTopics);
        Assert.Equal(KidsAgeBand.SixToEight, answers.KidsAgeBand);
        Assert.True(answers.LootBox);
        Assert.Equal(AgeRatingDeclarationFrequency.Infrequent, answers.MedicalOrTreatmentInformation);
        Assert.True(answers.MessagingAndChat);
        Assert.True(answers.ParentalControls);
        Assert.Equal(AgeRatingDeclarationFrequency.Frequent, answers.ProfanityOrCrudeHumor);
        Assert.True(answers.AgeAssurance);
        Assert.Equal(AgeRatingDeclarationFrequency.None, answers.SexualContentGraphicAndNudity);
        Assert.Equal(AgeRatingDeclarationFrequency.Infrequent, answers.SexualContentOrNudity);
        Assert.True(answers.SocialMedia);
        Assert.False(answers.SocialMediaAgeRestricted);
        Assert.True(answers.SharedLocation);
        Assert.False(answers.DatingAndRelationships);
        Assert.Equal(AgeRatingDeclarationFrequency.Frequent, answers.HorrorOrFearThemes);
        Assert.Equal(AgeRatingDeclarationFrequency.Infrequent, answers.MatureOrSuggestiveThemes);
        Assert.False(answers.UnrestrictedWebAccess);
        Assert.True(answers.UserGeneratedContent);
        Assert.Equal(AgeRatingDeclarationFrequency.Frequent, answers.ViolenceCartoonOrFantasy);
        Assert.Equal(AgeRatingDeclarationFrequency.None, answers.ViolenceRealisticProlongedGraphicOrSadistic);
        Assert.Equal(AgeRatingDeclarationFrequency.Infrequent, answers.ViolenceRealistic);
        Assert.Equal(AgeRatingOverrideV2.EighteenPlus, answers.AgeRatingOverrideV2);
        Assert.Equal(KoreaAgeRatingOverride.FifteenPlus, answers.KoreaAgeRatingOverride);
        Assert.Equal("CC-OM-000000-000", answers.GracRatingClassificationNumber);
        Assert.Equal("https://example.com/ages", answers.DeveloperAgeRatingInfoUrl);
    }

    [Fact]
    public async Task ReadsTheAgeRatingOfEachTerritory()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"territoryAgeRatings","id":"rating-1","attributes":{"appStoreAgeRating":"ZERO_ZERO"},
            "relationships":{"territory":{"data":{"type":"territories","id":"VNM"}}}},
            {"type":"territoryAgeRatings","id":"rating-2","attributes":{"appStoreAgeRating":"FOUR_PLUS"},
            "relationships":{"territory":{"data":{"type":"territories","id":"USA"}}}}]}
            """);

        var response = await client.ListTerritoryAgeRatingsForAppInfoAsync(
            "info-1",
            new AppStoreConnectQuery().Include("territory").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/appInfos/info-1/territoryAgeRatings?include=territory&limit=200", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(AppStoreAgeRating.ZeroZero, response.Data[0].Attributes!.AppStoreAgeRating);
        Assert.Equal("VNM", response.Data[0].Relationships!["territory"].ToOne()!.Id);
        Assert.Equal(AppStoreAgeRating.FourPlus, response.Data[1].Attributes!.AppStoreAgeRating);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/relationships/appInfos", (client, token) => client.ListAppInfoIdsForAppAsync("1", query, token));
        await AssertList("/v1/appInfos/1/appInfoLocalizations", (client, token) => client.ListLocalizationsForAppInfoAsync("1", query, token));
        await AssertList("/v1/appInfos/1/relationships/appInfoLocalizations", (client, token) => client.ListLocalizationIdsForAppInfoAsync("1", query, token));
        await AssertList("/v1/appInfos/1/relationships/territoryAgeRatings", (client, token) => client.ListTerritoryAgeRatingIdsForAppInfoAsync("1", query, token));

        await AssertRead("/v1/appInfos/1?include=ageRatingDeclaration", (client, token) => client.GetAppInfoAsync("1", new AppStoreConnectQuery().Include("ageRatingDeclaration"), token));
        await AssertRead("/v1/appInfos/1/relationships/ageRatingDeclaration", (client, token) => client.GetAgeRatingDeclarationIdForAppInfoAsync("1", token));
        await AssertRead("/v1/appInfoLocalizations/1?include=appInfo", (client, token) => client.GetAppInfoLocalizationAsync("1", new AppStoreConnectQuery().Include("appInfo"), token));

        var parent = new AppStoreConnectQuery().Include("parent");

        await AssertRead("/v1/appInfos/1/primaryCategory?include=parent", (client, token) => client.GetPrimaryCategoryForAppInfoAsync("1", parent, token));
        await AssertRead("/v1/appInfos/1/primarySubcategoryOne?include=parent", (client, token) => client.GetPrimarySubcategoryOneForAppInfoAsync("1", parent, token));
        await AssertRead("/v1/appInfos/1/primarySubcategoryTwo?include=parent", (client, token) => client.GetPrimarySubcategoryTwoForAppInfoAsync("1", parent, token));
        await AssertRead("/v1/appInfos/1/secondaryCategory?include=parent", (client, token) => client.GetSecondaryCategoryForAppInfoAsync("1", parent, token));
        await AssertRead("/v1/appInfos/1/secondarySubcategoryOne?include=parent", (client, token) => client.GetSecondarySubcategoryOneForAppInfoAsync("1", parent, token));
        await AssertRead("/v1/appInfos/1/secondarySubcategoryTwo?include=parent", (client, token) => client.GetSecondarySubcategoryTwoForAppInfoAsync("1", parent, token));

        await AssertRead("/v1/appInfos/1/relationships/primaryCategory", (client, token) => client.GetPrimaryCategoryIdForAppInfoAsync("1", token));
        await AssertRead("/v1/appInfos/1/relationships/primarySubcategoryOne", (client, token) => client.GetPrimarySubcategoryOneIdForAppInfoAsync("1", token));
        await AssertRead("/v1/appInfos/1/relationships/primarySubcategoryTwo", (client, token) => client.GetPrimarySubcategoryTwoIdForAppInfoAsync("1", token));
        await AssertRead("/v1/appInfos/1/relationships/secondaryCategory", (client, token) => client.GetSecondaryCategoryIdForAppInfoAsync("1", token));
        await AssertRead("/v1/appInfos/1/relationships/secondarySubcategoryOne", (client, token) => client.GetSecondarySubcategoryOneIdForAppInfoAsync("1", token));
        await AssertRead("/v1/appInfos/1/relationships/secondarySubcategoryTwo", (client, token) => client.GetSecondarySubcategoryTwoIdForAppInfoAsync("1", token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/appInfoLocalizations/1", (client, token) => client.DeleteAppInfoLocalizationAsync("1", token));
    }
}
