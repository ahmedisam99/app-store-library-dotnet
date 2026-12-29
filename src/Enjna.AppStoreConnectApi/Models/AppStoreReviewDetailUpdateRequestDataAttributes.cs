using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes an App Store review detail.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstorereviewdetailupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreReviewDetailUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The first name of the person App Review can contact.
    /// </summary>
    [JsonPropertyName("contactFirstName")]
    public string? ContactFirstName { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The last name of the person App Review can contact.
    /// </summary>
    [JsonPropertyName("contactLastName")]
    public string? ContactLastName { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The phone number of the person App Review can contact, starting with a plus sign and the
    /// country code.
    /// </summary>
    [JsonPropertyName("contactPhone")]
    public string? ContactPhone { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The email address of the person App Review can contact.
    /// </summary>
    [JsonPropertyName("contactEmail")]
    public string? ContactEmail { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The user name of an account App Review can sign in with. The account must not expire.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("demoAccountName")]
    public string? DemoAccountName { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The password of the account App Review can sign in with.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("demoAccountPassword")]
    public string? DemoAccountPassword { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Whether App Review has to sign in to test the app.
    /// </summary>
    [JsonPropertyName("demoAccountRequired")]
    public bool? DemoAccountRequired { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Anything else that helps App Review test the app, such as further accounts, up to 4,000
    /// bytes.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("notes")]
    public string? Notes { get => Get<string?>(); set => Set(value); }
}
