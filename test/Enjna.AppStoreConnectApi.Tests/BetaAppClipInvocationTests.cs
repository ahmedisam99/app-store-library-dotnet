using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class BetaAppClipInvocationTests
{
    private const string Invocation =
        """
        {"data":{"type":"betaAppClipInvocations","id":"invocation-1","attributes":{"url":"https://example.com/menu"},
        "relationships":{"betaAppClipInvocationLocalizations":{"data":[{"type":"betaAppClipInvocationLocalizations","id":"localization-1"}]}}},
        "included":[{"type":"betaAppClipInvocationLocalizations","id":"localization-1","attributes":{"locale":"en-US","title":"Menu"}}]}
        """;

    private const string Localization =
        """{"data":{"type":"betaAppClipInvocationLocalizations","id":"localization-1","attributes":{"locale":"en-US","title":"Menu"}}}""";

    [Fact]
    public async Task ListsTheLinksOfABuild()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"betaAppClipInvocations","id":"invocation-1","attributes":{"url":"https://example.com/menu"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListBetaAppClipInvocationsForBuildBundleAsync(
            "bundle-1",
            new AppStoreConnectQuery().Include("betaAppClipInvocationLocalizations").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/buildBundles/bundle-1/betaAppClipInvocations?include=betaAppClipInvocationLocalizations&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var invocation = Assert.Single(response.Data);
        Assert.Equal("invocation-1", invocation.Id);
        Assert.Equal("https://example.com/menu", invocation.Attributes!.Url);
    }

    /// <summary>
    /// The request has the shape of one that a developer reported Apple accepts.
    /// </summary>
    [Fact]
    public async Task CreatesALinkWithItsTitles()
    {
        var (client, handler) = GetClientWithBody(Invocation, HttpStatusCode.Created);

        var response = await client.CreateBetaAppClipInvocationAsync(
            new BetaAppClipInvocationCreateRequest
            {
                Data = new BetaAppClipInvocationCreateRequestData
                {
                    Attributes = new BetaAppClipInvocationCreateRequestDataAttributes { Url = "https://example.com/menu" },
                    Relationships = new BetaAppClipInvocationCreateRequestDataRelationships
                    {
                        BuildBundle = RelationshipDeclaration.To("buildBundles", "bundle-1"),
                        BetaAppClipInvocationLocalizations = RelationshipDeclarationList.To("betaAppClipInvocationLocalizations", "${en-US}", "${fr-FR}")
                    }
                },
                Included =
                [
                    new BetaAppClipInvocationLocalizationInlineCreate
                    {
                        Id = "${en-US}",
                        Attributes = new BetaAppClipInvocationLocalizationInlineCreateAttributes { Locale = "en-US", Title = "Menu" }
                    },
                    new BetaAppClipInvocationLocalizationInlineCreate
                    {
                        Id = "${fr-FR}",
                        Attributes = new BetaAppClipInvocationLocalizationInlineCreateAttributes { Locale = "fr-FR", Title = "Carte" },
                        Relationships = new BetaAppClipInvocationLocalizationInlineCreateRelationships
                        {
                            BetaAppClipInvocation = RelationshipDeclaration.To("betaAppClipInvocations", "invocation-1")
                        }
                    }
                ]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/betaAppClipInvocations",
            """
            {"data":{"type":"betaAppClipInvocations","attributes":{"url":"https://example.com/menu"},"relationships":{
            "buildBundle":{"data":{"type":"buildBundles","id":"bundle-1"}},
            "betaAppClipInvocationLocalizations":{"data":[{"type":"betaAppClipInvocationLocalizations","id":"${en-US}"},
            {"type":"betaAppClipInvocationLocalizations","id":"${fr-FR}"}]}}},
            "included":[{"type":"betaAppClipInvocationLocalizations","id":"${en-US}","attributes":{"locale":"en-US","title":"Menu"}},
            {"type":"betaAppClipInvocationLocalizations","id":"${fr-FR}","attributes":{"locale":"fr-FR","title":"Carte"},
            "relationships":{"betaAppClipInvocation":{"data":{"type":"betaAppClipInvocations","id":"invocation-1"}}}}]}
            """);
        Assert.Equal("invocation-1", response.Data.Id);
    }

    [Fact]
    public async Task ReadsALinkWithItsTitles()
    {
        var (client, handler) = GetClientWithBody(Invocation);

        var response = await client.GetBetaAppClipInvocationAsync(
            "invocation-1",
            new AppStoreConnectQuery().Include("betaAppClipInvocationLocalizations").Limit("betaAppClipInvocationLocalizations", 50),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/betaAppClipInvocations/invocation-1?include=betaAppClipInvocationLocalizations&limit[betaAppClipInvocationLocalizations]=50",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("https://example.com/menu", response.Data.Attributes!.Url);

        var identifier = Assert.Single(response.Data.Relationships!["betaAppClipInvocationLocalizations"].ToMany());
        Assert.True(response.TryGetIncluded<BetaAppClipInvocationLocalization>(identifier.Type, identifier.Id, out var localization));
        Assert.Equal("en-US", localization.Attributes!.Locale);
        Assert.Equal("Menu", localization.Attributes.Title);
    }

    [Fact]
    public async Task ChangesALink()
    {
        var (client, handler) = GetClientWithBody(Invocation);

        var response = await client.UpdateBetaAppClipInvocationAsync(
            "invocation-1",
            new BetaAppClipInvocationUpdateRequest
            {
                Data = new BetaAppClipInvocationUpdateRequestData
                {
                    Id = "invocation-1",
                    Attributes = new BetaAppClipInvocationUpdateRequestDataAttributes { Url = "https://example.com/menu" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/betaAppClipInvocations/invocation-1",
            """{"data":{"type":"betaAppClipInvocations","id":"invocation-1","attributes":{"url":"https://example.com/menu"}}}""");
        Assert.Equal("https://example.com/menu", response.Data.Attributes!.Url);
    }

    [Fact]
    public async Task AddsALanguage()
    {
        var (client, handler) = GetClientWithBody(Localization, HttpStatusCode.Created);

        var response = await client.CreateBetaAppClipInvocationLocalizationAsync(
            new BetaAppClipInvocationLocalizationCreateRequest
            {
                Data = new BetaAppClipInvocationLocalizationCreateRequestData
                {
                    Attributes = new BetaAppClipInvocationLocalizationCreateRequestDataAttributes { Locale = "en-US", Title = "Menu" },
                    Relationships = new BetaAppClipInvocationLocalizationCreateRequestDataRelationships
                    {
                        BetaAppClipInvocation = RelationshipDeclaration.To("betaAppClipInvocations", "invocation-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/betaAppClipInvocationLocalizations",
            """
            {"data":{"type":"betaAppClipInvocationLocalizations","attributes":{"locale":"en-US","title":"Menu"},
            "relationships":{"betaAppClipInvocation":{"data":{"type":"betaAppClipInvocations","id":"invocation-1"}}}}}
            """);
        Assert.Equal("localization-1", response.Data.Id);
        Assert.Equal("en-US", response.Data.Attributes!.Locale);
    }

    [Fact]
    public async Task ChangesATitle()
    {
        var (client, handler) = GetClientWithBody(Localization);

        var response = await client.UpdateBetaAppClipInvocationLocalizationAsync(
            "localization-1",
            new BetaAppClipInvocationLocalizationUpdateRequest
            {
                Data = new BetaAppClipInvocationLocalizationUpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new BetaAppClipInvocationLocalizationUpdateRequestDataAttributes { Title = "Menu" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/betaAppClipInvocationLocalizations/localization-1",
            """{"data":{"type":"betaAppClipInvocationLocalizations","id":"localization-1","attributes":{"title":"Menu"}}}""");
        Assert.Equal("Menu", response.Data.Attributes!.Title);
    }

    [Fact]
    public async Task DeletesALinkAndALanguage()
    {
        await AssertDelete("/v1/betaAppClipInvocations/1", (client, token) => client.DeleteBetaAppClipInvocationAsync("1", token));
        await AssertDelete("/v1/betaAppClipInvocationLocalizations/1", (client, token) => client.DeleteBetaAppClipInvocationLocalizationAsync("1", token));
    }
}
