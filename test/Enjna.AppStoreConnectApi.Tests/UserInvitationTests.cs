using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class UserInvitationTests
{
    [Fact]
    public async Task ListsTheInvitations()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"userInvitations","id":"invitation-1","attributes":{"email":"first.last@example.com","firstName":"First","lastName":"Last",
            "expirationDate":"2027-01-01T10:00:00.000+00:00","roles":["CUSTOMER_SUPPORT","SOMETHING_NEW"],"allAppsVisible":false,"provisioningAllowed":false},
            "relationships":{"visibleApps":{"data":[{"type":"apps","id":"123456789"}]}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/userInvitations"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListUserInvitationsAsync(
            new AppStoreConnectQuery().Filter("email", "first.last@example.com").Include("visibleApps").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/userInvitations?filter[email]=first.last@example.com&include=visibleApps&limit=200",
            Uri.UnescapeDataString(handler.CapturedRequest.RequestUri!.ToString()));

        var invitation = Assert.Single(response.Data);
        Assert.Equal("userInvitations", invitation.Type);
        Assert.Equal("invitation-1", invitation.Id);
        Assert.Equal("first.last@example.com", invitation.Attributes!.Email);
        Assert.Equal("First", invitation.Attributes.FirstName);
        Assert.Equal("Last", invitation.Attributes.LastName);
        Assert.Equal(DateTimeOffset.Parse("2027-01-01T10:00:00Z"), invitation.Attributes.ExpirationDate);
        Assert.Equal([UserRole.CustomerSupport, UserRole._Unmapped], invitation.Attributes.Roles!);
        Assert.False(invitation.Attributes.AllAppsVisible);
        Assert.False(invitation.Attributes.ProvisioningAllowed);
        Assert.Equal("123456789", Assert.Single(invitation.Relationships!["visibleApps"].ToMany()).Id);
    }

    [Fact]
    public async Task InvitesAPersonWhoSeesOneApp()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"userInvitations","id":"invitation-1","attributes":{"roles":["DEVELOPER"],"allAppsVisible":false}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateUserInvitationAsync(
            new UserInvitationCreateRequest
            {
                Data = new UserInvitationCreateRequestData
                {
                    Attributes = new UserInvitationCreateRequestDataAttributes
                    {
                        Email = "first.last@example.com",
                        FirstName = "First",
                        LastName = "Last",
                        Roles = [UserRole.Developer],
                        AllAppsVisible = false,
                        ProvisioningAllowed = false
                    },
                    Relationships = new UserInvitationCreateRequestDataRelationships
                    {
                        VisibleApps = RelationshipDeclarationList.To("apps", "123456789")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/userInvitations",
            """
            {"data":{"type":"userInvitations","attributes":{"email":"first.last@example.com","firstName":"First","lastName":"Last",
            "roles":["DEVELOPER"],"allAppsVisible":false,"provisioningAllowed":false},
            "relationships":{"visibleApps":{"data":[{"type":"apps","id":"123456789"}]}}}}
            """);
        Assert.Equal("invitation-1", response.Data.Id);
        Assert.Equal([UserRole.Developer], response.Data.Attributes!.Roles!);
    }

    [Fact]
    public async Task ReadsAnInvitationAndItsApps()
    {
        await AssertRead(
            "/v1/userInvitations/1?include=visibleApps",
            (client, token) => client.GetUserInvitationAsync("1", new AppStoreConnectQuery().Include("visibleApps"), token));
        await AssertList(
            "/v1/userInvitations/1/visibleApps",
            (client, token) => client.ListVisibleAppsForUserInvitationAsync("1", new AppStoreConnectQuery().Limit(5), token));
    }

    [Fact]
    public async Task CancelsAnInvitation()
    {
        await AssertDelete("/v1/userInvitations/1", (client, token) => client.DeleteUserInvitationAsync("1", token));
    }
}
