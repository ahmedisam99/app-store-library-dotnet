using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The events are Apple's own examples, from its page on webhook events. The signature is the one
/// its guide works out.
/// </summary>
public class WebhookNotificationTests
{
    private const string Secret = "This is my secret";

    private const string AppleHash = "7f062172b01cb00b53ca068614674a3d982a34062a0f5d37687d5e3377e54657";

    private static readonly byte[] AppleBody = "Hello, World!"u8.ToArray();

    [Fact]
    public void AcceptsTheSignatureInApplesGuide()
    {
        var notification = WebhookNotification.Read(AppleBody, "hmacsha256=" + AppleHash, Secret);

        Assert.Equal(WebhookEventType._Unmapped, notification.EventType);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("hmacsha256=")]
    [InlineData(AppleHash)]
    [InlineData("sha256=" + AppleHash)]
    [InlineData("HMACSHA256=" + AppleHash)]
    [InlineData("hmacsha256=" + AppleHash + "0")]
    [InlineData("hmacsha256=" + AppleHash + "00")]
    [InlineData("hmacsha256=7f062172b01cb00b53ca068614674a3d982a34062a0f5d37687d5e3377e5465")]
    [InlineData("hmacsha256=7f062172b01cb00b53ca068614674a3d982a34062a0f5d37687d5e3377e54658")]
    [InlineData("hmacsha256=7F062172B01CB00B53CA068614674A3D982A34062A0F5D37687D5E3377E54657")]
    [InlineData("hmacsha256=zz062172b01cb00b53ca068614674a3d982a34062a0f5d37687d5e3377e54657")]
    [InlineData("hmacsha256=" + AppleHash + ",hmacsha256=" + AppleHash)]
    [InlineData("hmacsha256=é")]
    public void RefusesEveryOtherSignatureTheSameWay(string? signatureHeader)
    {
        var exception = Assert.Throws<WebhookSignatureException>(() => WebhookNotification.Read(AppleBody, signatureHeader, Secret));

        Assert.Equal(new WebhookSignatureException().Message, exception.Message);
        Assert.Null(exception.InnerException);
    }

    [Fact]
    public void RefusesAnotherBodyOrAnotherSecret()
    {
        const string signatureHeader = "hmacsha256=" + AppleHash;

        Assert.Throws<WebhookSignatureException>(() => WebhookNotification.Read("Hello, World"u8, signatureHeader, Secret));
        Assert.Throws<WebhookSignatureException>(() => WebhookNotification.Read("Hello, World!\n"u8, signatureHeader, Secret));
        Assert.Throws<WebhookSignatureException>(() => WebhookNotification.Read([], signatureHeader, Secret));
        Assert.Throws<WebhookSignatureException>(() => WebhookNotification.Read(AppleBody, signatureHeader, "this is my secret"));
    }

    [Fact]
    public void AcceptsEitherSecretWhileYouChangeIt()
    {
        const string signatureHeader = "hmacsha256=" + AppleHash;

        WebhookNotification.Read(AppleBody, signatureHeader, Secret, "the new one");
        WebhookNotification.Read(AppleBody, signatureHeader, "the new one", Secret);

        Assert.Throws<WebhookSignatureException>(() => WebhookNotification.Read(AppleBody, signatureHeader, "the new one", "another"));
    }

    [Fact]
    public void NeedsASecret()
    {
        // The right signature for an empty secret, which must not count.
        var signatureHeader = "hmacsha256=" + Convert.ToHexString(HMACSHA256.HashData(Array.Empty<byte>(), AppleBody)).ToLowerInvariant();

        Assert.Throws<ArgumentException>(() => WebhookNotification.Read(AppleBody, signatureHeader));
        Assert.Throws<ArgumentException>(() => WebhookNotification.Read(AppleBody, signatureHeader, ""));
        Assert.Throws<ArgumentException>(() => WebhookNotification.Read(AppleBody, signatureHeader, " "));
        Assert.Throws<ArgumentException>(() => WebhookNotification.Read(AppleBody, "hmacsha256=" + AppleHash, Secret, ""));
        Assert.Throws<ArgumentNullException>(() => WebhookNotification.Read(AppleBody, signatureHeader, null!));
    }

    [Fact]
    public void CannotBeMadeWithoutTheCheck()
    {
        Assert.Empty(typeof(WebhookNotification).GetConstructors());
        Assert.Empty(typeof(WebhookNotificationAttributes).GetConstructors());
        Assert.Throws<NotSupportedException>(
            () => System.Text.Json.JsonSerializer.Deserialize<WebhookNotification>("""{"Id":"event-1"}"""));
    }

    [Theory]
    [InlineData("appStoreVersionAppVersionStateUpdated", WebhookEventType.AppStoreVersionAppVersionStateUpdated, "7c813492-9516-4c79-903e-224effdd57ac", "appStoreVersions", "ad7e6298-2570-4ca6-b3cc-f81788e40bdc")]
    [InlineData("buildBetaDetailExternalBuildStateUpdated", WebhookEventType.BuildBetaDetailExternalBuildStateUpdated, "4a9eacca-e53f-4006-85db-aa18c515663a", "buildBetaDetails", "ad7e6298-2570-4ca6-b3cc-f81788e40bdc")]
    [InlineData("betaFeedbackScreenshotSubmissionCreated", WebhookEventType.BetaFeedbackScreenshotSubmissionCreated, "4a9eacca-e53f-4006-85db-aa18c515663a", "betaFeedbackScreenshotSubmissions", "AD8JvKbr0BK0Cj9OnM6WO6I")]
    [InlineData("betaFeedbackCrashSubmissionCreated", WebhookEventType.BetaFeedbackCrashSubmissionCreated, "a4319bc8-ed16-460b-8de6-ba9734b55631", "betaFeedbackCrashSubmissions", "AK7UjG-qL5QxXf3gIOGjbpQ")]
    [InlineData("backgroundAssetVersionStateUpdated", WebhookEventType.BackgroundAssetVersionStateUpdated, "4734e219-9977-470c-824a-59053380b7cd", "backgroundAssetVersions", "7012050b-e2a4-4a2c-bb98-f2b30cfdfaaf")]
    [InlineData("backgroundAssetVersionInternalBetaReleaseCreated", WebhookEventType.BackgroundAssetVersionInternalBetaReleaseCreated, "e877854d-27a3-4b97-84aa-040d0fa543ff", "backgroundAssetVersionInternalBetaReleases", "eee09d96-b9c2-4038-a179-4093187fc1f5")]
    [InlineData("backgroundAssetVersionExternalBetaReleaseStateUpdated.rejected", WebhookEventType.BackgroundAssetVersionExternalBetaReleaseStateUpdated, "787bde23-cb91-4ebf-a70c-2c809dae7020", "backgroundAssetVersionExternalBetaReleases", "83c5efef-4c73-454f-8c3e-8537b7491fbe")]
    [InlineData("backgroundAssetVersionExternalBetaReleaseStateUpdated.ready", WebhookEventType.BackgroundAssetVersionExternalBetaReleaseStateUpdated, "787bde23-cb91-4ebf-a70c-2c809dae7020", "backgroundAssetVersionExternalBetaReleases", "83c5efef-4c73-454f-8c3e-8537b7491fbe")]
    [InlineData("backgroundAssetVersionAppStoreReleaseStateUpdated.rejected", WebhookEventType.BackgroundAssetVersionAppStoreReleaseStateUpdated, "d7499adf-2c03-4e20-b4b5-5e5741f511b2", "backgroundAssetVersionAppStoreReleases", "ca76cfb1-befc-4071-8012-189e5b8d6ef1")]
    [InlineData("backgroundAssetVersionAppStoreReleaseStateUpdated.ready", WebhookEventType.BackgroundAssetVersionAppStoreReleaseStateUpdated, "d7499adf-2c03-4e20-b4b5-5e5741f511b2", "backgroundAssetVersionAppStoreReleases", "ca76cfb1-befc-4071-8012-189e5b8d6ef1")]
    [InlineData("buildUploadStateUpdated", WebhookEventType.BuildUploadStateUpdated, "7c813492-9516-4c79-903e-224effdd57ac", "buildUploads", "ad7e6298-2570-4ca6-b3cc-f81788e40bdc")]
    [InlineData("alternativeDistributionPackageVersionCreated", WebhookEventType.AlternativeDistributionPackageVersionCreated, "419ee583-c17e-4b24-84e1-738c24eb47a4", "alternativeDistributionPackageVersions", "8d50a4f6-7653-4ccc-b9e2-b0133eb9b0d3")]
    [InlineData("alternativeDistributionPackageAvailableUpdated", WebhookEventType.AlternativeDistributionPackageAvailableUpdated, "da44e419-437b-4dbe-894c-2da570ffc4d1", "alternativeDistributionPackages", "2d2c0995-dc9b-455a-bbd8-316c0a1e893f")]
    [InlineData("alternativeDistributionTerritoryAvailabilityUpdated", WebhookEventType.AlternativeDistributionTerritoryAvailabilityUpdated, "33e75449-3196-4bf7-9e69-ca12c3e4f56f", null, null)]
    public void ReadsEveryExampleOfApple(string example, WebhookEventType eventType, string id, string? instanceType, string? instanceId)
    {
        var notification = ReadExample(example);

        Assert.Equal(eventType, notification.EventType);
        Assert.Equal(example.Split('.')[0], notification.Type);
        Assert.Equal(id, notification.Id);
        Assert.Equal(instanceType, notification.Instance?.Type);
        Assert.Equal(instanceId, notification.Instance?.Id);
        Assert.Equal(example.StartsWith("backgroundAsset", StringComparison.Ordinal) ? null : 1, notification.Version);
        Assert.NotNull(notification.Attributes);
    }

    [Fact]
    public void HasAnExampleOfEveryEventType()
    {
        var examples = typeof(WebhookNotificationTests).Assembly.GetManifestResourceNames()
            .Where(name => name.Contains(".Resources.webhooks.", StringComparison.Ordinal))
            .Select(name => name[(name.IndexOf(".webhooks.", StringComparison.Ordinal) + 10)..^5]);

        Assert.Equal(
            Enum.GetValues<WebhookEventType>().Where(type => type != WebhookEventType._Unmapped).Order(),
            examples.Select(example => ReadExample(example).EventType).Distinct().Order());
    }

    [Fact]
    public void ReadsTheDetailsOfEachKindOfEvent()
    {
        var version = ReadExample("appStoreVersionAppVersionStateUpdated").Attributes!;
        Assert.Equal("READY_FOR_REVIEW", version.NewValue);
        Assert.Equal("PREPARE_FOR_SUBMISSION", version.OldValue);
        Assert.Equal(DateTimeOffset.Parse("2025-04-16T05:00:52.745Z"), version.Timestamp);
        Assert.Null(version.NewState);

        var beta = ReadExample("buildBetaDetailExternalBuildStateUpdated").Attributes!;
        Assert.Equal("BETA_APPROVED", beta.NewExternalBuildState);
        Assert.Equal("IN_BETA_REVIEW", beta.OldExternalBuildState);

        var asset = ReadExample("backgroundAssetVersionAppStoreReleaseStateUpdated.ready").Attributes!;
        Assert.Equal("READY_FOR_DISTRIBUTION", asset.NewState);
        Assert.Equal("PROCESSING_FOR_DISTRIBUTION", asset.OldState);

        var upload = ReadExample("buildUploadStateUpdated").Attributes!;
        Assert.Equal("COMPLETE", upload.NewState);
        Assert.Null(upload.OldState);
        Assert.Null(upload.Timestamp);

        var package = ReadExample("alternativeDistributionPackageAvailableUpdated");
        Assert.Equal("apps", package.MarketplaceApp!.Type);
        Assert.Equal("10738627177", package.MarketplaceApp.Id);
        Assert.Equal("10795428705", package.Attributes!.AppId);
        Assert.True(package.Attributes.Available);
        Assert.Equal(27, package.Attributes.Territories!.Length);
        Assert.Equal("DNK", package.Attributes.Territories[0]);
    }

    [Fact]
    public void ReadsWhatItCanOfAnEventAppleAddsLater()
    {
        var notification = ReadSigned(
            """
            {"data":{"type":"somethingNewHappened","id":"event-1","version":{"major":2},"attributes":{"newState":"NEVER_SEEN","oldState":7,
            "timestamp":"yesterday","available":"maybe","territories":["DEU",1,null],"extra":[{}]},
            "relationships":{"instance":{"data":null},"marketplaceApp":[],"other":{"data":[]}}},"more":true}
            """);

        Assert.Equal(WebhookEventType._Unmapped, notification.EventType);
        Assert.Equal("somethingNewHappened", notification.Type);
        Assert.Equal("event-1", notification.Id);
        Assert.Null(notification.Version);
        Assert.Null(notification.Instance);
        Assert.Null(notification.MarketplaceApp);
        Assert.Equal("NEVER_SEEN", notification.Attributes!.NewState);
        Assert.Null(notification.Attributes.OldState);
        Assert.Null(notification.Attributes.Timestamp);
        Assert.Null(notification.Attributes.Available);
        Assert.Equal(["DEU"], notification.Attributes.Territories!);
    }

    [Fact]
    public void LosesOnlyTheTextItCannotRead()
    {
        var notification = ReadSigned(
            """
            {"data":{"type":"backgroundAssetVersionStateUpdated","id":"event-1","attributes":{"newState":"\ud800","oldState":"PROCESSING",
            "timestamp":"\ud800\ud800","territories":["\ud800","DEU"]},"relationships":{"instance":{"type":"backgroundAssetVersions","id":"version-1"},
            "marketplaceApp":{"data":{"type":"apps","id":"\ud800"}}}}}
            """);

        Assert.Equal("event-1", notification.Id);
        Assert.Equal(WebhookEventType.BackgroundAssetVersionStateUpdated, notification.EventType);
        Assert.Equal("version-1", notification.Instance!.Id);
        Assert.Null(notification.MarketplaceApp);
        Assert.Null(notification.Attributes!.NewState);
        Assert.Equal("PROCESSING", notification.Attributes.OldState);
        Assert.Null(notification.Attributes.Timestamp);
        Assert.Equal(["DEU"], notification.Attributes.Territories!);
    }

    [Theory]
    [InlineData("2", 2)]
    [InlineData("\"2\"", null)]
    [InlineData("1.5", null)]
    [InlineData("99999999999", null)]
    [InlineData("null", null)]
    public void ReadsAVersionOnlyFromAWholeNumber(string version, int? expected)
    {
        var notification = ReadSigned("{\"data\":{\"id\":\"event-1\",\"version\":" + version + "}}");

        Assert.Equal(expected, notification.Version);
        Assert.Equal("event-1", notification.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ping")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("""{"data":null}""")]
    [InlineData("""{"data":[]}""")]
    [InlineData("""{"data":{"type":1,"id":{},"attributes":"none","relationships":0}}""")]
    [InlineData("""{"data":{"type":"_Unmapped"}}""")]
    [InlineData("""{"data":{"id":"\ud800"}}""")]
    [InlineData("""{"data":{"id":"event-1","\ud800":1}}""")]
    public void NeverThrowsForASignedBodySuchAsATest(string body)
    {
        var notification = ReadSigned(body);

        Assert.Equal(WebhookEventType._Unmapped, notification.EventType);
        Assert.Null(notification.Id);
        Assert.Null(notification.Instance);
        Assert.Null(notification.Attributes);
    }

    private static WebhookNotification ReadExample(string example) => ReadSigned(ReadResourceAsString($"webhooks.{example}.json"));

    private static WebhookNotification ReadSigned(string body) =>
        WebhookNotification.Read(Encoding.UTF8.GetBytes(body), Sign(body), Secret);

    private static string Sign(string body)
    {
        var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(body));

        return "hmacsha256=" + Convert.ToHexString(hash).ToLowerInvariant();
    }
}
