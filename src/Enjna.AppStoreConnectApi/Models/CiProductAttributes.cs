using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Products resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciproduct/attributes-data.dictionary"/>
public sealed class CiProductAttributes
{
    /// <summary>
    /// The name of the product.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// When you created the product.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// Whether it is an app or a framework.
    /// </summary>
    [JsonPropertyName("productType")]
    public CiProductType? ProductType { get; set; }
}
