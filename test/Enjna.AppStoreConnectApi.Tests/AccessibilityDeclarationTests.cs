using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The request bodies are the ones in Apple's guide to accessibility declarations.
/// </summary>
public class AccessibilityDeclarationTests
{
    [Fact]
    public async Task ListsTheDeclarationsOfAnApp()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"accessibilityDeclarations","id":"declaration-1","attributes":{"deviceFamily":"VISION","state":"REPLACED",
            "supportsAudioDescriptions":true,"supportsCaptions":false,"supportsDarkInterface":true,"supportsDifferentiateWithoutColorAlone":false,
            "supportsLargerText":true,"supportsReducedMotion":false,"supportsSufficientContrast":true,"supportsVoiceControl":false,
            "supportsVoiceover":true}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/app-1/accessibilityDeclarations"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListAccessibilityDeclarationsForAppAsync(
            "app-1",
            new AppStoreConnectQuery().Filter("deviceFamily", "VISION").Filter("state", "REPLACED").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/app-1/accessibilityDeclarations?filter[deviceFamily]=VISION&filter[state]=REPLACED&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var declaration = Assert.Single(response.Data);
        Assert.Equal("accessibilityDeclarations", declaration.Type);
        Assert.Equal("declaration-1", declaration.Id);

        var attributes = declaration.Attributes!;
        Assert.Equal(DeviceFamily.Vision, attributes.DeviceFamily);
        Assert.Equal(AccessibilityDeclarationState.Replaced, attributes.State);
        Assert.True(attributes.SupportsAudioDescriptions);
        Assert.False(attributes.SupportsCaptions);
        Assert.True(attributes.SupportsDarkInterface);
        Assert.False(attributes.SupportsDifferentiateWithoutColorAlone);
        Assert.True(attributes.SupportsLargerText);
        Assert.False(attributes.SupportsReducedMotion);
        Assert.True(attributes.SupportsSufficientContrast);
        Assert.False(attributes.SupportsVoiceControl);
        Assert.True(attributes.SupportsVoiceover);
    }

    [Fact]
    public async Task CreatesADraft()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"accessibilityDeclarations","id":"declaration-1","attributes":{"state":"DRAFT"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateAccessibilityDeclarationAsync(
            new AccessibilityDeclarationCreateRequest
            {
                Data = new AccessibilityDeclarationCreateRequestData
                {
                    Attributes = new AccessibilityDeclarationCreateRequestDataAttributes
                    {
                        DeviceFamily = DeviceFamily.Iphone,
                        SupportsAudioDescriptions = true,
                        SupportsCaptions = true,
                        SupportsDarkInterface = true,
                        SupportsDifferentiateWithoutColorAlone = true,
                        SupportsLargerText = true,
                        SupportsReducedMotion = true,
                        SupportsSufficientContrast = true,
                        SupportsVoiceControl = false,
                        SupportsVoiceover = false
                    },
                    Relationships = new AccessibilityDeclarationCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "app-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/accessibilityDeclarations",
            """
            {"data":{"type":"accessibilityDeclarations","attributes":{"deviceFamily":"IPHONE","supportsAudioDescriptions":true,"supportsCaptions":true,
            "supportsDarkInterface":true,"supportsDifferentiateWithoutColorAlone":true,"supportsLargerText":true,"supportsReducedMotion":true,
            "supportsSufficientContrast":true,"supportsVoiceControl":false,"supportsVoiceover":false},
            "relationships":{"app":{"data":{"type":"apps","id":"app-1"}}}}}
            """);
        Assert.Equal("declaration-1", response.Data.Id);
        Assert.Equal(AccessibilityDeclarationState.Draft, response.Data.Attributes!.State);
    }

    [Fact]
    public async Task PublishesADraft()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"accessibilityDeclarations","id":"declaration-1","attributes":{"state":"PUBLISHED"}}}""");

        var response = await client.UpdateAccessibilityDeclarationAsync(
            "declaration-1",
            UpdateRequest(new AccessibilityDeclarationUpdateRequestDataAttributes { Publish = true }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/accessibilityDeclarations/declaration-1",
            """{"data":{"type":"accessibilityDeclarations","id":"declaration-1","attributes":{"publish":true}}}""");
        Assert.Equal(AccessibilityDeclarationState.Published, response.Data.Attributes!.State);
    }

    [Fact]
    public async Task ChangesEveryFeatureOfADraft()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"accessibilityDeclarations","id":"declaration-1"}}""");

        await client.UpdateAccessibilityDeclarationAsync(
            "declaration-1",
            UpdateRequest(new AccessibilityDeclarationUpdateRequestDataAttributes
            {
                SupportsAudioDescriptions = true,
                SupportsCaptions = false,
                SupportsDarkInterface = true,
                SupportsDifferentiateWithoutColorAlone = false,
                SupportsLargerText = true,
                SupportsReducedMotion = false,
                SupportsSufficientContrast = true,
                SupportsVoiceControl = false,
                SupportsVoiceover = true
            }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/accessibilityDeclarations/declaration-1",
            """
            {"data":{"type":"accessibilityDeclarations","id":"declaration-1","attributes":{"supportsAudioDescriptions":true,"supportsCaptions":false,
            "supportsDarkInterface":true,"supportsDifferentiateWithoutColorAlone":false,"supportsLargerText":true,"supportsReducedMotion":false,
            "supportsSufficientContrast":true,"supportsVoiceControl":false,"supportsVoiceover":true}}}
            """);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        await AssertList("/v1/apps/1/relationships/accessibilityDeclarations", (client, token) => client.ListAccessibilityDeclarationIdsForAppAsync("1", new AppStoreConnectQuery().Limit(5), token));
        await AssertRead("/v1/accessibilityDeclarations/1?fields[accessibilityDeclarations]=state", (client, token) => client.GetAccessibilityDeclarationAsync("1", new AppStoreConnectQuery().Fields("accessibilityDeclarations", "state"), token));
    }

    [Fact]
    public async Task DeletesADraftWithoutABody()
    {
        await AssertDelete("/v1/accessibilityDeclarations/1", (client, token) => client.DeleteAccessibilityDeclarationAsync("1", token));
    }

    private static AccessibilityDeclarationUpdateRequest UpdateRequest(AccessibilityDeclarationUpdateRequestDataAttributes attributes)
    {
        return new AccessibilityDeclarationUpdateRequest
        {
            Data = new AccessibilityDeclarationUpdateRequestData
            {
                Id = "declaration-1",
                Attributes = attributes
            }
        };
    }
}
