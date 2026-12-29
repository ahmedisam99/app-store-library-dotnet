using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates an App Store review detail.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstorereviewdetailcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreReviewDetailCreateRequestDataAttributes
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
    /// The phone number of the person App Review can contact, starting with a plus sign and the
    /// country code.
    /// </summary>
    [JsonPropertyName("contactPhone")]
    public string? ContactPhone { get; set; }

    /// <summary>
    /// The email address of the person App Review can contact.
    /// </summary>
    [JsonPropertyName("contactEmail")]
    public string? ContactEmail { get; set; }

    /// <summary>
    /// The user name of an account App Review can sign in with. The account must not expire.
    /// </summary>
    [JsonPropertyName("demoAccountName")]
    public string? DemoAccountName { get; set; }

    /// <summary>
    /// The password of the account App Review can sign in with.
    /// </summary>
    [JsonPropertyName("demoAccountPassword")]
    public string? DemoAccountPassword { get; set; }

    /// <summary>
    /// Whether App Review has to sign in to test the app.
    /// </summary>
    [JsonPropertyName("demoAccountRequired")]
    public bool? DemoAccountRequired { get; set; }

    /// <summary>
    /// Anything else that helps App Review test the app, such as further accounts, up to 4,000
    /// bytes.
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }
}
