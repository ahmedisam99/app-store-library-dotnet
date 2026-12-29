using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a beta app review detail.
/// </summary>
/// <remarks>
/// Once the contact has a name, a phone number and an email address, you can change them but not
/// clear them. Apple says so for the primary locale.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappreviewdetailupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BetaAppReviewDetailUpdateRequestDataAttributes : AttributeChangeSet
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
    /// The phone number of the person App Review can contact.
    /// </summary>
    [JsonPropertyName("contactPhone")]
    public string? ContactPhone { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The email address of the person App Review can contact.
    /// </summary>
    [JsonPropertyName("contactEmail")]
    public string? ContactEmail { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The user name of an account App Review can sign in with. The account has to work for as long
    /// as the review takes.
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
    /// Whether App Review has to sign in to test everything in the app. Give it an account of yours
    /// if people sign in with a social network.
    /// </summary>
    [JsonPropertyName("demoAccountRequired")]
    public bool? DemoAccountRequired { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Anything else that helps App Review test the app, up to 4,000 characters. Leave out the
    /// account it signs in with, which has its own attributes.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("notes")]
    public string? Notes { get => Get<string?>(); set => Set(value); }
}
