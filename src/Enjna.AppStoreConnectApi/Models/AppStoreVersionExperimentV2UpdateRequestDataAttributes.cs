using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes an App Store version experiment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimentv2updaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreVersionExperimentV2UpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name that you know the experiment by in App Store Connect and App Analytics, up to 64
    /// characters.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The percentage of people who see a treatment instead of the product page. The treatments
    /// share it, so with 30 and three treatments, 10% of people see each one.
    /// </summary>
    [JsonPropertyName("trafficProportion")]
    public int? TrafficProportion { get => Get<int?>(); set => Set(value); }

    /// <summary>
    /// Set it to <c>true</c> to start the experiment. People see the treatments on the App Store
    /// from then on, and you can't change the experiment anymore.
    /// </summary>
    /// <remarks>
    /// Apple documents no other way to stop an experiment than this attribute, but doesn't say that
    /// <c>false</c> does it. App Store Connect Help says that an experiment you stop can't be
    /// started again. Apple doesn't say how soon everyone sees the original product page after that,
    /// or which icon people keep who downloaded the app from a treatment with another one. To show
    /// everyone one of the treatments, apply it with
    /// <see cref="AppStoreConnectAPIClient.CreateAppStoreVersionPromotionAsync"/>, which also stops
    /// the experiment.
    /// </remarks>
    [JsonPropertyName("started")]
    public bool? Started { get => Get<bool?>(); set => Set(value); }
}
