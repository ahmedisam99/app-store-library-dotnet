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
/// The payloads are the ones in Apple's guide to webhook notifications, with IDs in place of its
/// placeholders.
/// </summary>
public class WebhookTests
{
    [Fact]
    public async Task ListsTheWebhooksOfAnApp()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"webhooks","id":"webhook-1","attributes":{"enabled":true,"name":"APP_STORE_VERSION_STATE_APP_NAME",
            "eventTypes":["APP_STORE_VERSION_APP_VERSION_STATE_UPDATED","SOMETHING_NEW"],"url":"https://example.com"},
            "relationships":{"app":{"data":{"type":"apps","id":"app-1"}}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/app-1/webhooks"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListWebhooksForAppAsync(
            "app-1",
            new AppStoreConnectQuery().Include("app").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/apps/app-1/webhooks?include=app&limit=200", handler.CapturedRequest.RequestUri!.ToString());

        var webhook = Assert.Single(response.Data);
        Assert.Equal("webhooks", webhook.Type);
        Assert.Equal("webhook-1", webhook.Id);
        Assert.Equal("app-1", webhook.Relationships!["app"].ToOne()!.Id);
        Assert.True(webhook.Attributes!.Enabled);
        Assert.Equal("APP_STORE_VERSION_STATE_APP_NAME", webhook.Attributes.Name);
        Assert.Equal("https://example.com", webhook.Attributes.Url);
        Assert.Equal(
            [WebhookEventType.AppStoreVersionAppVersionStateUpdated, WebhookEventType._Unmapped],
            webhook.Attributes.EventTypes!);
    }

    [Fact]
    public async Task CreatesAWebhook()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"webhooks","id":"webhook-1"}}""", HttpStatusCode.Created);

        var response = await client.CreateWebhookAsync(
            new WebhookCreateRequest
            {
                Data = new WebhookCreateRequestData
                {
                    Attributes = new WebhookCreateRequestDataAttributes
                    {
                        Enabled = true,
                        EventTypes = [WebhookEventType.AppStoreVersionAppVersionStateUpdated],
                        Name = "APP_STORE_VERSION_STATE_APP_NAME",
                        Secret = "my_secret_string",
                        Url = "https://example.com"
                    },
                    Relationships = new WebhookCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "app-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/webhooks",
            """
            {"data":{"type":"webhooks","attributes":{"enabled":true,"eventTypes":["APP_STORE_VERSION_APP_VERSION_STATE_UPDATED"],
            "name":"APP_STORE_VERSION_STATE_APP_NAME","secret":"my_secret_string","url":"https://example.com"},
            "relationships":{"app":{"data":{"type":"apps","id":"app-1"}}}}}
            """);
        Assert.Equal("webhook-1", response.Data.Id);
    }

    [Fact]
    public async Task ChangesOnlyWhatIsAssigned()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"webhooks","id":"webhook-1","attributes":{"enabled":false}}}""");

        var response = await client.UpdateWebhookAsync(
            "webhook-1",
            UpdateRequest(new WebhookUpdateRequestDataAttributes { Enabled = false }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/webhooks/webhook-1",
            """{"data":{"type":"webhooks","id":"webhook-1","attributes":{"enabled":false}}}""");
        Assert.False(response.Data.Attributes!.Enabled);
    }

    [Fact]
    public async Task ChangesEveryAttributeOfAWebhook()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"webhooks","id":"webhook-1"}}""");

        await client.UpdateWebhookAsync(
            "webhook-1",
            UpdateRequest(new WebhookUpdateRequestDataAttributes
            {
                Enabled = true,
                EventTypes = [WebhookEventType.BuildUploadStateUpdated, WebhookEventType.BetaFeedbackCrashSubmissionCreated],
                Name = "Builds",
                Secret = "my_secret_string",
                Url = "https://example.com/builds"
            }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/webhooks/webhook-1",
            """
            {"data":{"type":"webhooks","id":"webhook-1","attributes":{"enabled":true,"name":"Builds","secret":"my_secret_string",
            "eventTypes":["BUILD_UPLOAD_STATE_UPDATED","BETA_FEEDBACK_CRASH_SUBMISSION_CREATED"],"url":"https://example.com/builds"}}}
            """);
    }

    [Fact]
    public async Task ListsDeliveriesWithTheirEvents()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"webhookDeliveries","id":"delivery-1","attributes":{"createdDate":"2026-12-01T09:30:00.000Z","deliveryState":"FAILED",
            "errorMessage":"The server didn't answer.","redelivery":true,"sentDate":"2026-12-01T09:30:01.000Z","request":{"url":"https://example.com"},
            "response":{"httpStatusCode":503,"body":"Down"}},"relationships":{"event":{"data":{"type":"webhookEvents","id":"event-1"}}}}],
            "included":[{"type":"webhookEvents","id":"event-1","attributes":{"eventType":"APP_STORE_VERSION_APP_VERSION_STATE_UPDATED",
            "payload":"{\"data\":{}}","ping":false,"createdDate":"2026-12-01T09:29:00.000Z"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/webhooks/webhook-1/deliveries"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListDeliveriesForWebhookAsync(
            "webhook-1",
            new AppStoreConnectQuery().Filter("deliveryState", "FAILED").Include("event").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/webhooks/webhook-1/deliveries?filter[deliveryState]=FAILED&include=event&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var delivery = Assert.Single(response.Data);
        Assert.Equal("webhookDeliveries", delivery.Type);
        Assert.Equal("delivery-1", delivery.Id);

        var attributes = delivery.Attributes!;
        Assert.Equal(WebhookDeliveryState.Failed, attributes.DeliveryState);
        Assert.Equal("The server didn't answer.", attributes.ErrorMessage);
        Assert.True(attributes.Redelivery);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:30:00Z"), attributes.CreatedDate);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:30:01Z"), attributes.SentDate);
        Assert.Equal("https://example.com", attributes.Request!.Url);
        Assert.Equal(503, attributes.Response!.HttpStatusCode);
        Assert.Equal("Down", attributes.Response.Body);

        var eventId = delivery.Relationships!["event"].ToOne()!.Id;
        Assert.True(response.TryGetIncluded<WebhookEvent>("webhookEvents", eventId, out var webhookEvent));
        Assert.Equal(WebhookEventType.AppStoreVersionAppVersionStateUpdated, webhookEvent.Attributes!.EventType);
        Assert.Equal("""{"data":{}}""", webhookEvent.Attributes.Payload);
        Assert.False(webhookEvent.Attributes.Ping);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:29:00Z"), webhookEvent.Attributes.CreatedDate);
    }

    [Fact]
    public async Task SendsADeliveryAgain()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"webhookDeliveries","id":"delivery-2","attributes":{"deliveryState":"PENDING","redelivery":true}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateWebhookDeliveryAsync(
            new WebhookDeliveryCreateRequest
            {
                Data = new WebhookDeliveryCreateRequestData
                {
                    Relationships = new WebhookDeliveryCreateRequestDataRelationships
                    {
                        Template = RelationshipDeclaration.To("webhookDeliveries", "delivery-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/webhookDeliveries",
            """
            {"data":{"type":"webhookDeliveries","relationships":{"template":{"data":{"type":"webhookDeliveries","id":"delivery-1"}}}}}
            """);
        Assert.Equal("delivery-2", response.Data.Id);
        Assert.Equal(WebhookDeliveryState.Pending, response.Data.Attributes!.DeliveryState);
    }

    [Fact]
    public async Task SendsATest()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"webhookPings","id":"ping-1"}}""", HttpStatusCode.Created);

        var response = await client.CreateWebhookPingAsync(
            new WebhookPingCreateRequest
            {
                Data = new WebhookPingCreateRequestData
                {
                    Relationships = new WebhookPingCreateRequestDataRelationships
                    {
                        Webhook = RelationshipDeclaration.To("webhooks", "webhook-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/webhookPings",
            """{"data":{"type":"webhookPings","relationships":{"webhook":{"data":{"type":"webhooks","id":"webhook-1"}}}}}""");
        Assert.Equal("webhookPings", response.Data.Type);
        Assert.Equal("ping-1", response.Data.Id);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/relationships/webhooks", (client, token) => client.ListWebhookIdsForAppAsync("1", query, token));
        await AssertList("/v1/webhooks/1/relationships/deliveries", (client, token) => client.ListDeliveryIdsForWebhookAsync("1", query, token));

        await AssertRead("/v1/webhooks/1?fields[webhooks]=eventTypes", (client, token) => client.GetWebhookAsync("1", new AppStoreConnectQuery().Fields("webhooks", "eventTypes"), token));
    }

    [Fact]
    public async Task DeletesAWebhookWithoutABody()
    {
        await AssertDelete("/v1/webhooks/1", (client, token) => client.DeleteWebhookAsync("1", token));
    }

    private static WebhookUpdateRequest UpdateRequest(WebhookUpdateRequestDataAttributes attributes)
    {
        return new WebhookUpdateRequest
        {
            Data = new WebhookUpdateRequestData
            {
                Id = "webhook-1",
                Attributes = attributes
            }
        };
    }
}
