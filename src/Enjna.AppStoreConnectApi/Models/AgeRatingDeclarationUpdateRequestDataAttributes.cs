using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes an age rating declaration.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ageratingdeclarationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
/// <seealso href="https://developer.apple.com/help/app-store-connect/reference/app-information/age-ratings-values-and-definitions"/>
public sealed class AgeRatingDeclarationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Whether the app shows advertising.
    /// </summary>
    [JsonPropertyName("advertising")]
    public bool? Advertising { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// How often the app shows or mentions alcohol, tobacco or drug use.
    /// </summary>
    [JsonPropertyName("alcoholTobaccoOrDrugUseOrReferences")]
    public AgeRatingDeclarationFrequency? AlcoholTobaccoOrDrugUseOrReferences { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// How often the app has contests, where people compete for rankings or rewards.
    /// </summary>
    [JsonPropertyName("contests")]
    public AgeRatingDeclarationFrequency? Contests { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// Whether the app has gambling, which is betting with real money or with anything people can
    /// exchange for it.
    /// </summary>
    [JsonPropertyName("gambling")]
    public bool? Gambling { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// How often the app has simulated gambling, which is betting with nothing that people can
    /// exchange for real money.
    /// </summary>
    [JsonPropertyName("gamblingSimulated")]
    public AgeRatingDeclarationFrequency? GamblingSimulated { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// How often the app shows or mentions guns or other weapons.
    /// </summary>
    [JsonPropertyName("gunsOrOtherWeapons")]
    public AgeRatingDeclarationFrequency? GunsOrOtherWeapons { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// Whether the app covers health or wellness topics, such as advice on diet or exercise.
    /// </summary>
    [JsonPropertyName("healthOrWellnessTopics")]
    public bool? HealthOrWellnessTopics { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// The ages the app is made for, if it is in the Kids category. It is <c>null</c> for any other
    /// app.
    /// </summary>
    /// <remarks>
    /// You can ask for the Kids category only when the rating that App Store Connect works out is
    /// 4+ or 9+, and not for a visionOS app. Once App Review approves it, you can't change this.
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which is what an app outside the
    /// category has.
    /// </remarks>
    [JsonPropertyName("kidsAgeBand")]
    public KidsAgeBand? KidsAgeBand { get => Get<KidsAgeBand?>(); set => Set(value); }

    /// <summary>
    /// Whether the app has loot boxes, or sells random virtual items in another way.
    /// </summary>
    [JsonPropertyName("lootBox")]
    public bool? LootBox { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// How often the app shows medical or treatment information.
    /// </summary>
    [JsonPropertyName("medicalOrTreatmentInformation")]
    public AgeRatingDeclarationFrequency? MedicalOrTreatmentInformation { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// Whether people can message or chat with each other in the app.
    /// </summary>
    [JsonPropertyName("messagingAndChat")]
    public bool? MessagingAndChat { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether the app has parental controls.
    /// </summary>
    [JsonPropertyName("parentalControls")]
    public bool? ParentalControls { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// How often the app has profanity or crude humor.
    /// </summary>
    [JsonPropertyName("profanityOrCrudeHumor")]
    public AgeRatingDeclarationFrequency? ProfanityOrCrudeHumor { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// Whether the app checks people's age, such as with the declared age range.
    /// </summary>
    [JsonPropertyName("ageAssurance")]
    public bool? AgeAssurance { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// How often the app shows graphic sexual content and nudity.
    /// </summary>
    [JsonPropertyName("sexualContentGraphicAndNudity")]
    public AgeRatingDeclarationFrequency? SexualContentGraphicAndNudity { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// How often the app shows sexual content or nudity that isn't graphic.
    /// </summary>
    [JsonPropertyName("sexualContentOrNudity")]
    public AgeRatingDeclarationFrequency? SexualContentOrNudity { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// Whether the app has social media features, such as a feed that spreads what people post.
    /// </summary>
    [JsonPropertyName("socialMedia")]
    public bool? SocialMedia { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether the app keeps people under 13 out of its social media features. It has to check their
    /// age range first, at least with the Declared Age Range API, and deliver only user-generated
    /// content that suits their age.
    /// </summary>
    [JsonPropertyName("socialMediaAgeRestricted")]
    public bool? SocialMediaAgeRestricted { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether people can share their real-world location with others in the app.
    /// </summary>
    [JsonPropertyName("sharedLocation")]
    public bool? SharedLocation { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether the app helps real people find a date or a relationship, or has a virtual companion
    /// that takes part in sexual or romantic content.
    /// </summary>
    [JsonPropertyName("datingAndRelationships")]
    public bool? DatingAndRelationships { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// How often the app has horror or fear themes.
    /// </summary>
    [JsonPropertyName("horrorOrFearThemes")]
    public AgeRatingDeclarationFrequency? HorrorOrFearThemes { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// How often the app has mature or suggestive themes.
    /// </summary>
    [JsonPropertyName("matureOrSuggestiveThemes")]
    public AgeRatingDeclarationFrequency? MatureOrSuggestiveThemes { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// Whether people can open any web page in the app, such as with an embedded browser.
    /// </summary>
    [JsonPropertyName("unrestrictedWebAccess")]
    public bool? UnrestrictedWebAccess { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether the app shows content that its users create.
    /// </summary>
    [JsonPropertyName("userGeneratedContent")]
    public bool? UserGeneratedContent { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// How often the app shows cartoon or fantasy violence.
    /// </summary>
    [JsonPropertyName("violenceCartoonOrFantasy")]
    public AgeRatingDeclarationFrequency? ViolenceCartoonOrFantasy { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// How often the app shows realistic violence that is prolonged, graphic or sadistic.
    /// </summary>
    [JsonPropertyName("violenceRealisticProlongedGraphicOrSadistic")]
    public AgeRatingDeclarationFrequency? ViolenceRealisticProlongedGraphicOrSadistic { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// How often the app shows realistic violence.
    /// </summary>
    [JsonPropertyName("violenceRealistic")]
    public AgeRatingDeclarationFrequency? ViolenceRealistic { get => Get<AgeRatingDeclarationFrequency?>(); set => Set(value); }

    /// <summary>
    /// A higher rating to use in place of the one App Store Connect works out. You need it when
    /// your license agreement asks for a higher minimum age.
    /// </summary>
    [JsonPropertyName("ageRatingOverrideV2")]
    public AgeRatingOverrideV2? AgeRatingOverrideV2 { get => Get<AgeRatingOverrideV2?>(); set => Set(value); }

    /// <summary>
    /// The rating that the Game Rating and Administration Committee (GRAC) of the Republic of Korea
    /// gave the app.
    /// </summary>
    /// <remarks>
    /// Set it together with <see cref="GracRatingClassificationNumber"/>. Neither can change while
    /// the app is in review, or once App Review approves it.
    /// </remarks>
    [JsonPropertyName("koreaAgeRatingOverride")]
    public KoreaAgeRatingOverride? KoreaAgeRatingOverride { get => Get<KoreaAgeRatingOverride?>(); set => Set(value); }

    /// <summary>
    /// The classification number that came with the GRAC rating.
    /// </summary>
    [JsonPropertyName("gracRatingClassificationNumber")]
    public string? GracRatingClassificationNumber { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The web page where people learn more about how the app suits their age.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("developerAgeRatingInfoUrl")]
    public string? DeveloperAgeRatingInfoUrl { get => Get<string?>(); set => Set(value); }
}
