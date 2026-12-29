using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class UserTests
{
    [Fact]
    public async Task ListsTheUsersWithTheirVisibleApps()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"users","id":"user-1","attributes":{"username":"first.last@example.com","firstName":"First","lastName":"Last",
            "roles":["DEVELOPER","ACCESS_TO_REPORTS"],"allAppsVisible":false,"provisioningAllowed":true},
            "relationships":{"visibleApps":{"data":[{"type":"apps","id":"123456789"}]}}}],
            "included":[{"type":"apps","id":"123456789","attributes":{"name":"Trails"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/users"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListUsersAsync(
            new AppStoreConnectQuery().Filter("roles", "DEVELOPER").Include("visibleApps").Limit("visibleApps", 50).Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/users?filter[roles]=DEVELOPER&include=visibleApps&limit[visibleApps]=50&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var user = Assert.Single(response.Data);
        Assert.Equal("users", user.Type);
        Assert.Equal("user-1", user.Id);
        Assert.Equal("first.last@example.com", user.Attributes!.Username);
        Assert.Equal("First", user.Attributes.FirstName);
        Assert.Equal("Last", user.Attributes.LastName);
        Assert.Equal([UserRole.Developer, UserRole._Unmapped], user.Attributes.Roles!);
        Assert.False(user.Attributes.AllAppsVisible);
        Assert.True(user.Attributes.ProvisioningAllowed);

        Assert.True(response.TryGetIncluded<App>("apps", Assert.Single(user.Relationships!["visibleApps"].ToMany()).Id, out var app));
        Assert.Equal("Trails", app.Attributes!.Name);
    }

    [Fact]
    public async Task LimitsAUserToOneApp()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"users","id":"user-1","attributes":{"roles":["APP_MANAGER","CREATE_APPS"],"allAppsVisible":false}}}""");

        var response = await client.UpdateUserAsync(
            "user-1",
            UpdateRequest(
                new UserUpdateRequestDataAttributes
                {
                    Roles = [UserRole.AppManager, UserRole.CreateApps],
                    AllAppsVisible = false,
                    ProvisioningAllowed = false
                },
                new UserUpdateRequestDataRelationships { VisibleApps = RelationshipDeclarationList.To("apps", "123456789") }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/users/user-1",
            """
            {"data":{"type":"users","id":"user-1","attributes":{"roles":["APP_MANAGER","CREATE_APPS"],"allAppsVisible":false,
            "provisioningAllowed":false},"relationships":{"visibleApps":{"data":[{"type":"apps","id":"123456789"}]}}}}
            """);
        Assert.Equal([UserRole.AppManager, UserRole.CreateApps], response.Data.Attributes!.Roles!);
    }

    [Fact]
    public async Task ChangesTheRolesAndLeavesTheAppsAlone()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"users","id":"user-1"}}""");

        await client.UpdateUserAsync(
            "user-1",
            UpdateRequest(new UserUpdateRequestDataAttributes { Roles = [UserRole.Sales] }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/users/user-1",
            """{"data":{"type":"users","id":"user-1","attributes":{"roles":["SALES"]}}}""");
    }

    [Fact]
    public async Task RefusesToSendBackARoleItDoesNotKnow()
    {
        var handler = new TestHttpMessageHandler();
        var client = CreateClient(handler);

        await Assert.ThrowsAsync<JsonException>(() => client.UpdateUserAsync(
            "user-1",
            UpdateRequest(new UserUpdateRequestDataAttributes { Roles = [UserRole.Developer, UserRole._Unmapped] }),
            TestContext.Current.CancellationToken));

        Assert.Empty(handler.CapturedRequests);
    }

    [Fact]
    public async Task AddsReplacesAndRemovesVisibleApps()
    {
        await AssertChange(HttpMethod.Post, (client, token) => client.AddVisibleAppsToUserAsync("user-1", ["1", "2"], token));
        await AssertChange(HttpMethod.Patch, (client, token) => client.ReplaceVisibleAppsForUserAsync("user-1", ["1", "2"], token));
        await AssertChange(HttpMethod.Delete, (client, token) => client.RemoveVisibleAppsFromUserAsync("user-1", ["1", "2"], token));

        static async Task AssertChange(HttpMethod method, Func<AppStoreConnectAPIClient, CancellationToken, Task> call)
        {
            var (client, handler) = GetClientWithJson(null, HttpStatusCode.NoContent);

            await call(client, TestContext.Current.CancellationToken);

            AssertSentJson(
                handler,
                method,
                "/v1/users/user-1/relationships/visibleApps",
                """{"data":[{"type":"apps","id":"1"},{"type":"apps","id":"2"}]}""");
        }
    }

    [Fact]
    public async Task ReadsAUserAndTheirApps()
    {
        await AssertRead(
            "/v1/users/1?include=visibleApps&limit[visibleApps]=50",
            (client, token) => client.GetUserAsync("1", new AppStoreConnectQuery().Include("visibleApps").Limit("visibleApps", 50), token));
        await AssertList("/v1/users/1/visibleApps", (client, token) => client.ListVisibleAppsForUserAsync("1", new AppStoreConnectQuery().Limit(5), token));
    }

    [Fact]
    public async Task RemovesAUser()
    {
        await AssertDelete("/v1/users/1", (client, token) => client.DeleteUserAsync("1", token));
    }

    private static UserUpdateRequest UpdateRequest(
        UserUpdateRequestDataAttributes attributes,
        UserUpdateRequestDataRelationships? relationships = null)
    {
        return new UserUpdateRequest
        {
            Data = new UserUpdateRequestData { Id = "user-1", Attributes = attributes, Relationships = relationships }
        };
    }
}
