using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes the availability of an app in one territory.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/territoryavailabilityupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class TerritoryAvailabilityUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Whether the app is available in the territory, or for pre-order there.
    /// </summary>
    [JsonPropertyName("available")]
    public bool? Available { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// The date to release the app in the territory. A pre-order needs one at least 2 days ahead,
    /// and at most 180 days. When the app is already out in another territory, that is 365 days.
    /// </summary>
    /// <remarks>
    /// You can move the release date of a pre-order until it passes. The new one has to be within
    /// the same 180 or 365 days of when the pre-order was first published in the territory.
    /// </remarks>
    [JsonPropertyName("releaseDate")]
    public DateOnly? ReleaseDate { get => Get<DateOnly?>(); set => Set(value); }

    /// <summary>
    /// Whether people can order the app in the territory before it is released there. To turn it
    /// on, set <see cref="Available"/> to <c>true</c> and give a <see cref="ReleaseDate"/> as well.
    /// You can't turn it on where the app has been released before. Turning it off can withdraw the
    /// pre-order, which <see cref="AppStoreConnectAPIClient.UpdateTerritoryAvailabilityAsync"/>
    /// explains.
    /// </summary>
    [JsonPropertyName("preOrderEnabled")]
    public bool? PreOrderEnabled { get => Get<bool?>(); set => Set(value); }
}
