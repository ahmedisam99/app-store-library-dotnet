using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// An event that App Store Connect sent to the URL of a webhook. <see cref="Read"/> is the only way
/// to get one, and it checks the signature first.
/// </summary>
/// <remarks>
/// <para>
/// The signature proves that App Store Connect sent the event, and not that it is new. Anyone who
/// has seen a call can repeat it, and App Store Connect itself can send an event again. Keep the
/// <see cref="Id"/> of each event you handled, and skip the ones you have.
/// </para>
/// <para>
/// An event that a later version of the API adds, or a part of one, doesn't throw. What this
/// version can't read is <c>null</c>, and an event type it doesn't know is
/// <see cref="WebhookEventType._Unmapped"/>. The test that
/// <see cref="AppStoreConnectAPIClient.CreateWebhookPingAsync"/> sends is one of those: Apple
/// doesn't document its body, so don't expect any property of it to have a value.
/// </para>
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhook-events"/>
public sealed class WebhookNotification
{
    // Apple writes an event type in capitals where you choose it and in camel case in the event.
    private static readonly Dictionary<string, WebhookEventType> EventTypes = Enum.GetValues<WebhookEventType>()
        .Where(type => type != WebhookEventType._Unmapped)
        .ToDictionary(type => JsonNamingPolicy.CamelCase.ConvertName(type.ToString()), StringComparer.Ordinal);

    private WebhookNotification(JsonElement? data)
    {
        var relationships = Member(data, "relationships");

        Id = Text(Member(data, "id"));
        Type = Text(Member(data, "type"));
        Version = Member(data, "version") is { ValueKind: JsonValueKind.Number } version && version.TryGetInt32(out var number)
            ? number
            : null;
        EventType = Type is not null && EventTypes.TryGetValue(Type, out var type) ? type : WebhookEventType._Unmapped;
        Instance = Resource(Member(relationships, "instance"));
        MarketplaceApp = Resource(Member(relationships, "marketplaceApp"));
        Attributes = Member(data, "attributes") is { ValueKind: JsonValueKind.Object } attributes
            ? new WebhookNotificationAttributes(attributes)
            : null;
    }

    /// <summary>
    /// The ID of the event, which stays the same when App Store Connect sends it again.
    /// </summary>
    public string? Id { get; }

    /// <summary>
    /// What happened, as Apple writes it in the event, such as <c>buildUploadStateUpdated</c>. Use
    /// it for an event type that <see cref="EventType"/> doesn't know.
    /// </summary>
    public string? Type { get; }

    /// <summary>
    /// What happened, or <see cref="WebhookEventType._Unmapped"/> for a test, and for an event that
    /// this version of the library doesn't know.
    /// </summary>
    public WebhookEventType EventType { get; }

    /// <summary>
    /// The version that Apple gives the event, which is <c>1</c> in its examples. Apple doesn't say
    /// what it counts, and its examples about background assets have none.
    /// </summary>
    public int? Version { get; }

    /// <summary>
    /// What it happened to, such as an App Store version of type <c>appStoreVersions</c>. Read the
    /// rest of it from the API with its ID. An
    /// <see cref="WebhookEventType.AlternativeDistributionTerritoryAvailabilityUpdated"/> has none.
    /// </summary>
    public ResourceIdentifier? Instance { get; }

    /// <summary>
    /// The alternative app marketplace that the event is for, of type <c>apps</c>. Only the events
    /// about alternative distribution have one.
    /// </summary>
    public ResourceIdentifier? MarketplaceApp { get; }

    /// <summary>
    /// The details of the event, such as the new state.
    /// </summary>
    public WebhookNotificationAttributes? Attributes { get; }

    /// <summary>
    /// Checks that App Store Connect signed a call to your webhook, and reads the event in it.
    /// </summary>
    /// <param name="body">The body of the request, as the exact bytes that arrived. If anything reads it as JSON or text first and writes it again, the signature doesn't match anymore.</param>
    /// <param name="signatureHeader">The value of the <c>x-apple-signature</c> header of the request, or <c>null</c> if it has none.</param>
    /// <param name="secrets">The secret of the webhook. While you change it, pass the old one and the new one.</param>
    /// <returns>The event.</returns>
    /// <exception cref="ArgumentException">Thrown when there is no secret, or one is <c>null</c> or blank.</exception>
    /// <exception cref="WebhookSignatureException">Thrown when the signature is missing or wrong. Answer the request with an error, such as 401, and don't use its body.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/configuring-webhook-notifications"/>
    public static WebhookNotification Read(ReadOnlySpan<byte> body, string? signatureHeader, params string[] secrets)
    {
        ArgumentNullException.ThrowIfNull(secrets);

        if (secrets.Length == 0)
        {
            throw new ArgumentException("At least one secret is required.", nameof(secrets));
        }

        if (secrets.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("A secret is null or blank.", nameof(secrets));
        }

        if (!IsSigned(body, signatureHeader, secrets))
        {
            throw new WebhookSignatureException();
        }

        try
        {
            var reader = new Utf8JsonReader(body);

            return new WebhookNotification(Member(JsonElement.ParseValue(ref reader), "data"));
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            // The body isn't JSON, or the name of a member isn't valid Unicode. Apple signed it all the same.
            return new WebhookNotification(null);
        }
    }

    private static bool IsSigned(ReadOnlySpan<byte> body, string? signatureHeader, string[] secrets)
    {
        var signature = Encoding.UTF8.GetBytes(signatureHeader ?? "");
        var isSigned = false;

        foreach (var secret in secrets)
        {
            var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), body);
            var expected = Encoding.UTF8.GetBytes($"hmacsha256={Convert.ToHexString(hash).ToLowerInvariant()}");

            // It goes on after a match, so the time it takes doesn't say which secret that was.
            isSigned |= CryptographicOperations.FixedTimeEquals(expected, signature);
        }

        return isSigned;
    }

    private static ResourceIdentifier? Resource(JsonElement? relationship)
    {
        // The events about background assets have the resource here, and the others in a data member.
        var resource = Member(relationship, "data") ?? relationship;

        return Text(Member(resource, "type")) is { } type && Text(Member(resource, "id")) is { } id
            ? new ResourceIdentifier { Type = type, Id = id }
            : null;
    }

    internal static JsonElement? Member(JsonElement? parent, string name) =>
        parent is { ValueKind: JsonValueKind.Object } element && element.TryGetProperty(name, out var member) ? member : null;

    internal static string? Text(JsonElement? member)
    {
        if (member is not { ValueKind: JsonValueKind.String } element)
        {
            return null;
        }

        try
        {
            return element.GetString();
        }
        catch (InvalidOperationException)
        {
            // It isn't valid Unicode. The rest of the event still counts.
            return null;
        }
    }
}
