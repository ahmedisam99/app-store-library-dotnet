using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Beta App Review Details resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappreviewdetail/attributes-data.dictionary"/>
public sealed class BetaAppReviewDetailAttributes
{
    /// <summary>
    /// The first name of the person App Review can contact.
    /// </summary>
    [JsonPropertyName("contactFirstName")]
    public string? ContactFirstName { get; set; }

    /// <summary>
    /// The last name of the person App Review can contact.
    /// </summary>
    [JsonPropertyName("contactLastName")]
    public string? ContactLastName { get; set; }

    /// <summary>
    /// The phone number of the person App Review can contact.
    /// </summary>
    [JsonPropertyName("contactPhone")]
    public string? ContactPhone { get; set; }

    /// <summary>
    /// The email address of the person App Review can contact.
    /// </summary>
    [JsonPropertyName("contactEmail")]
    public string? ContactEmail { get; set; }

    /// <summary>
    /// The user name of an account App Review can sign in with. The account has to work for as long
    /// as the review takes.
    /// </summary>
    [JsonPropertyName("demoAccountName")]
    public string? DemoAccountName { get; set; }

    /// <summary>
    /// The password of the account App Review can sign in with.
    /// </summary>
    [JsonPropertyName("demoAccountPassword")]
    public string? DemoAccountPassword { get; set; }

    /// <summary>
    /// Whether App Review has to sign in to test everything in the app. Give it an account of yours
    /// if people sign in with a social network.
    /// </summary>
    [JsonPropertyName("demoAccountRequired")]
    public bool? DemoAccountRequired { get; set; }

    /// <summary>
    /// Anything else that helps App Review test the app, up to 4,000 characters. Leave out the
    /// account it signs in with, which has its own attributes.
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }
}
