using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes or removes an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppClipAdvancedExperienceUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The verb on the button of the App Clip card.
    /// </summary>
    [JsonPropertyName("action")]
    public AppClipAction? Action { get => Get<AppClipAction?>(); set => Set(value); }

    /// <summary>
    /// Whether the experience is for another business that your app serves, and not for your own.
    /// </summary>
    /// <remarks>
    /// Apple's guide says to set this to <c>true</c> to delete the experience. Its reference says
    /// that <see cref="Removed"/> does that.
    /// </remarks>
    [JsonPropertyName("isPoweredBy")]
    public bool? IsPoweredBy { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// The place of the experience, for people to find the App Clip in Apple Maps and in Siri
    /// Suggestions nearby. Apple doesn't say whether it keeps the parts you leave out, so send the
    /// whole place.
    /// </summary>
    [JsonPropertyName("place")]
    public AppClipAdvancedExperienceUpdateRequestDataAttributesPlace? Place { get => Get<AppClipAdvancedExperienceUpdateRequestDataAttributesPlace?>(); set => Set(value); }

    /// <summary>
    /// The kind of business the experience is for. Apple's help asks for one when the experience is
    /// for another business.
    /// </summary>
    [JsonPropertyName("businessCategory")]
    public AppClipAdvancedExperienceBusinessCategory? BusinessCategory { get => Get<AppClipAdvancedExperienceBusinessCategory?>(); set => Set(value); }

    /// <summary>
    /// The language people see when the card isn't localized in theirs. The experience needs a
    /// localization in it.
    /// </summary>
    [JsonPropertyName("defaultLanguage")]
    public AppClipAdvancedExperienceLanguage? DefaultLanguage { get => Get<AppClipAdvancedExperienceLanguage?>(); set => Set(value); }

    /// <summary>
    /// Set this to <c>true</c> to remove the experience. No endpoint deletes one. For one that is
    /// live, <see cref="AppStoreConnectAPIClient.UpdateAppClipAdvancedExperienceAsync"/> says what
    /// to expect.
    /// </summary>
    /// <remarks>
    /// Apple's reference calls this deleting. Its help calls it deactivating, and says that you can
    /// turn the experience on again, but only for the App Store Connect website. Apple doesn't say
    /// whether <c>false</c> does that here.
    /// </remarks>
    [JsonPropertyName("removed")]
    public bool? Removed { get => Get<bool?>(); set => Set(value); }
}
