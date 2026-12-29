using System;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The IDs and the shape of the responses are the ones in Apple's examples, with other names.
/// </summary>
public class ActorTests
{
    private const string FirstId = "USER:2cd2a1ef-cb74-411c-a078-0ebe119ade73";

    private const string SecondId = "USER:83f7ddc0-64d6-4e4f-a5d9-51d74a8009a3";

    private const string Included =
        """
        "included":[{"type":"actors","id":"USER:2cd2a1ef-cb74-411c-a078-0ebe119ade73","attributes":{"actorType":"USER","userFirstName":"First"}},
        {"type":"actors","id":"API_KEY:1","attributes":{"actorType":"API_KEY","apiKeyId":"ABCDEFGHIJ"}}]
        """;

    [Fact]
    public async Task ListsTheActorsWithTheRequiredFilter()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"actors","id":"USER:2cd2a1ef-cb74-411c-a078-0ebe119ade73","attributes":{"actorType":"USER","userFirstName":"First",
            "userLastName":"Last","userEmail":"first.last@example.com","apiKeyId":null}},
            {"type":"actors","id":"USER:83f7ddc0-64d6-4e4f-a5d9-51d74a8009a3","attributes":{"actorType":"SOMETHING_NEW","apiKeyId":"ABCDEFGHIJ"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/actors"},"meta":{"paging":{"total":2,"limit":50}}}
            """);

        var response = await client.ListActorsAsync([FirstId, SecondId], new AppStoreConnectQuery().Limit(200), TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/actors?limit=200&filter[id]=USER%3A2cd2a1ef-cb74-411c-a078-0ebe119ade73,USER%3A83f7ddc0-64d6-4e4f-a5d9-51d74a8009a3",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(2, response.Data.Length);

        var person = response.Data[0];
        Assert.Equal("actors", person.Type);
        Assert.Equal(FirstId, person.Id);
        Assert.Equal(ActorType.User, person.Attributes!.ActorType);
        Assert.Equal("First", person.Attributes.UserFirstName);
        Assert.Equal("Last", person.Attributes.UserLastName);
        Assert.Equal("first.last@example.com", person.Attributes.UserEmail);
        Assert.Null(person.Attributes.ApiKeyId);

        Assert.Equal(ActorType._Unmapped, response.Data[1].Attributes!.ActorType);
        Assert.Equal("ABCDEFGHIJ", response.Data[1].Attributes!.ApiKeyId);
    }

    [Fact]
    public async Task RefusesAListWithoutTheRequiredFilterOrWithAnother()
    {
        var client = CreateClient(new TestHttpMessageHandler());
        var token = TestContext.Current.CancellationToken;

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.ListActorsAsync(null!, cancellationToken: token));
        await Assert.ThrowsAsync<ArgumentException>(() => client.ListActorsAsync([], cancellationToken: token));
        await Assert.ThrowsAsync<ArgumentException>(() => client.ListActorsAsync([FirstId, " "], cancellationToken: token));

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => client.ListActorsAsync(
            [FirstId],
            new AppStoreConnectQuery().Filter("id", SecondId),
            token));
        Assert.DoesNotContain(SecondId, exception.Message);
    }

    [Fact]
    public async Task ReadsAnActor()
    {
        await AssertRead(
            "/v1/actors/USER:2cd2a1ef-cb74-411c-a078-0ebe119ade73?fields[actors]=actorType",
            (client, token) => client.GetActorAsync(FirstId, new AppStoreConnectQuery().Fields("actors", "actorType"), token));
    }

    [Fact]
    public async Task ReadsTheActorsThatOtherResourcesInclude()
    {
        var token = TestContext.Current.CancellationToken;

        var (client, _) = GetClientWithBody(Resource("reviewSubmissions", "submittedByActor", "lastUpdatedByActor"));
        var submission = await client.GetReviewSubmissionAsync("1", new AppStoreConnectQuery().Include("submittedByActor", "lastUpdatedByActor"), token);
        AssertActors(submission, submission.Data.Relationships!["submittedByActor"], submission.Data.Relationships["lastUpdatedByActor"]);

        (client, _) = GetClientWithBody(Resource("nominations", "createdByActor", "submittedByActor"));
        var nomination = await client.GetNominationAsync("1", new AppStoreConnectQuery().Include("createdByActor", "submittedByActor"), token);
        AssertActors(nomination, nomination.Data.Relationships!["createdByActor"], nomination.Data.Relationships["submittedByActor"]);

        (client, _) = GetClientWithBody(Resource("inAppPurchaseOfferCodeCustomCodes", "createdByActor", "deactivatedByActor"));
        var customCode = await client.GetInAppPurchaseOfferCodeCustomCodeAsync("1", new AppStoreConnectQuery().Include("createdByActor", "deactivatedByActor"), token);
        AssertActors(customCode, customCode.Data.Relationships!["createdByActor"], customCode.Data.Relationships["deactivatedByActor"]);

        (client, _) = GetClientWithBody(Resource("inAppPurchaseOfferCodeOneTimeUseCodes", "createdByActor", "deactivatedByActor"));
        var oneTimeUseCode = await client.GetInAppPurchaseOfferCodeOneTimeUseCodeAsync("1", new AppStoreConnectQuery().Include("createdByActor", "deactivatedByActor"), token);
        AssertActors(oneTimeUseCode, oneTimeUseCode.Data.Relationships!["createdByActor"], oneTimeUseCode.Data.Relationships["deactivatedByActor"]);
    }

    private static string Resource(string type, string person, string apiKey)
    {
        return "{\"data\":{\"type\":\"" + type + "\",\"id\":\"1\",\"relationships\":{"
            + "\"" + person + "\":{\"data\":{\"type\":\"actors\",\"id\":\"" + FirstId + "\"}},"
            + "\"" + apiKey + "\":{\"data\":{\"type\":\"actors\",\"id\":\"API_KEY:1\"}}}},"
            + Included + "}";
    }

    private static void AssertActors<T>(ResourceResponse<T> response, Relationship person, Relationship apiKey) where T : class
    {
        Assert.True(response.TryGetIncluded<Actor>("actors", person.ToOne()!.Id, out var first));
        Assert.Equal(ActorType.User, first.Attributes!.ActorType);
        Assert.Equal("First", first.Attributes.UserFirstName);

        Assert.True(response.TryGetIncluded<Actor>("actors", apiKey.ToOne()!.Id, out var second));
        Assert.Equal(ActorType.ApiKey, second.Attributes!.ActorType);
        Assert.Equal("ABCDEFGHIJ", second.Attributes.ApiKeyId);
    }
}
