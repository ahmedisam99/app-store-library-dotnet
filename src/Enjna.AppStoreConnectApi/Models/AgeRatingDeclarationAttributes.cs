using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Age Rating Declarations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ageratingdeclaration/attributes-data.dictionary"/>
public sealed class AgeRatingDeclarationAttributes
{
    /// <summary>
    /// Whether the app shows advertising.
    /// </summary>
    [JsonPropertyName("advertising")]
    public bool? Advertising { get; set; }

    /// <summary>
    /// How often the app shows or mentions alcohol, tobacco or drug use.
    /// </summary>
    [JsonPropertyName("alcoholTobaccoOrDrugUseOrReferences")]
    public AgeRatingDeclarationFrequency? AlcoholTobaccoOrDrugUseOrReferences { get; set; }

    /// <summary>
    /// How often the app has contests, where people compete for rankings or rewards.
    /// </summary>
    [JsonPropertyName("contests")]
    public AgeRatingDeclarationFrequency? Contests { get; set; }

    /// <summary>
    /// Whether the app has gambling, which is betting with real money or with anything people can
    /// exchange for it.
    /// </summary>
    [JsonPropertyName("gambling")]
    public bool? Gambling { get; set; }

    /// <summary>
    /// How often the app has simulated gambling, which is betting with nothing that people can
    /// exchange for real money.
    /// </summary>
    [JsonPropertyName("gamblingSimulated")]
    public AgeRatingDeclarationFrequency? GamblingSimulated { get; set; }

    /// <summary>
    /// How often the app shows or mentions guns or other weapons.
    /// </summary>
    [JsonPropertyName("gunsOrOtherWeapons")]
    public AgeRatingDeclarationFrequency? GunsOrOtherWeapons { get; set; }

    /// <summary>
    /// Whether the app covers health or wellness topics, such as advice on diet or exercise.
    /// </summary>
    [JsonPropertyName("healthOrWellnessTopics")]
    public bool? HealthOrWellnessTopics { get; set; }

    /// <summary>
    /// The ages the app is made for, if it is in the Kids category. It is <c>null</c> for any other
    /// app.
    /// </summary>
    [JsonPropertyName("kidsAgeBand")]
    public KidsAgeBand? KidsAgeBand { get; set; }

    /// <summary>
    /// Whether the app has loot boxes, or sells random virtual items in another way.
    /// </summary>
    [JsonPropertyName("lootBox")]
    public bool? LootBox { get; set; }

    /// <summary>
    /// How often the app shows medical or treatment information.
    /// </summary>
    [JsonPropertyName("medicalOrTreatmentInformation")]
    public AgeRatingDeclarationFrequency? MedicalOrTreatmentInformation { get; set; }

    /// <summary>
    /// Whether people can message or chat with each other in the app.
    /// </summary>
    [JsonPropertyName("messagingAndChat")]
    public bool? MessagingAndChat { get; set; }

    /// <summary>
    /// Whether the app has parental controls.
    /// </summary>
    [JsonPropertyName("parentalControls")]
    public bool? ParentalControls { get; set; }

    /// <summary>
    /// How often the app has profanity or crude humor.
    /// </summary>
    [JsonPropertyName("profanityOrCrudeHumor")]
    public AgeRatingDeclarationFrequency? ProfanityOrCrudeHumor { get; set; }

    /// <summary>
    /// Whether the app checks people's age, such as with the declared age range.
    /// </summary>
    [JsonPropertyName("ageAssurance")]
    public bool? AgeAssurance { get; set; }

    /// <summary>
    /// How often the app shows graphic sexual content and nudity.
    /// </summary>
    [JsonPropertyName("sexualContentGraphicAndNudity")]
    public AgeRatingDeclarationFrequency? SexualContentGraphicAndNudity { get; set; }

    /// <summary>
    /// How often the app shows sexual content or nudity that isn't graphic.
    /// </summary>
    [JsonPropertyName("sexualContentOrNudity")]
    public AgeRatingDeclarationFrequency? SexualContentOrNudity { get; set; }

    /// <summary>
    /// Whether the app has social media features, such as a feed that spreads what people post.
    /// </summary>
    [JsonPropertyName("socialMedia")]
    public bool? SocialMedia { get; set; }

    /// <summary>
    /// Whether the app keeps people under 13 out of its social media features. It has to check their
    /// age range first, at least with the Declared Age Range API, and deliver only user-generated
    /// content that suits their age.
    /// </summary>
    [JsonPropertyName("socialMediaAgeRestricted")]
    public bool? SocialMediaAgeRestricted { get; set; }

    /// <summary>
    /// Whether people can share their real-world location with others in the app.
    /// </summary>
    [JsonPropertyName("sharedLocation")]
    public bool? SharedLocation { get; set; }

    /// <summary>
    /// Whether the app helps real people find a date or a relationship, or has a virtual companion
    /// that takes part in sexual or romantic content.
    /// </summary>
    [JsonPropertyName("datingAndRelationships")]
    public bool? DatingAndRelationships { get; set; }

    /// <summary>
    /// How often the app has horror or fear themes.
    /// </summary>
    [JsonPropertyName("horrorOrFearThemes")]
    public AgeRatingDeclarationFrequency? HorrorOrFearThemes { get; set; }

    /// <summary>
    /// How often the app has mature or suggestive themes.
    /// </summary>
    [JsonPropertyName("matureOrSuggestiveThemes")]
    public AgeRatingDeclarationFrequency? MatureOrSuggestiveThemes { get; set; }

    /// <summary>
    /// Whether people can open any web page in the app, such as with an embedded browser.
    /// </summary>
    [JsonPropertyName("unrestrictedWebAccess")]
    public bool? UnrestrictedWebAccess { get; set; }

    /// <summary>
    /// Whether the app shows content that its users create.
    /// </summary>
    [JsonPropertyName("userGeneratedContent")]
    public bool? UserGeneratedContent { get; set; }

    /// <summary>
    /// How often the app shows cartoon or fantasy violence.
    /// </summary>
    [JsonPropertyName("violenceCartoonOrFantasy")]
    public AgeRatingDeclarationFrequency? ViolenceCartoonOrFantasy { get; set; }

    /// <summary>
    /// How often the app shows realistic violence that is prolonged, graphic or sadistic.
    /// </summary>
    [JsonPropertyName("violenceRealisticProlongedGraphicOrSadistic")]
    public AgeRatingDeclarationFrequency? ViolenceRealisticProlongedGraphicOrSadistic { get; set; }

    /// <summary>
    /// How often the app shows realistic violence.
    /// </summary>
    [JsonPropertyName("violenceRealistic")]
    public AgeRatingDeclarationFrequency? ViolenceRealistic { get; set; }

    /// <summary>
    /// A higher rating to use in place of the one App Store Connect works out. You need it when
    /// your license agreement asks for a higher minimum age.
    /// </summary>
    [JsonPropertyName("ageRatingOverrideV2")]
    public AgeRatingOverrideV2? AgeRatingOverrideV2 { get; set; }

    /// <summary>
    /// The rating that the Game Rating and Administration Committee (GRAC) of the Republic of Korea
    /// gave the app.
    /// </summary>
    [JsonPropertyName("koreaAgeRatingOverride")]
    public KoreaAgeRatingOverride? KoreaAgeRatingOverride { get; set; }

    /// <summary>
    /// The classification number that came with the GRAC rating.
    /// </summary>
    [JsonPropertyName("gracRatingClassificationNumber")]
    public string? GracRatingClassificationNumber { get; set; }

    /// <summary>
    /// The web page where people learn more about how the app suits their age.
    /// </summary>
    [JsonPropertyName("developerAgeRatingInfoUrl")]
    public string? DeveloperAgeRatingInfoUrl { get; set; }
}
