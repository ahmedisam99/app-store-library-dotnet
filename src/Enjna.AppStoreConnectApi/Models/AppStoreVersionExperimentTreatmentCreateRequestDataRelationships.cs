using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds a treatment to an App Store version experiment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatmentcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreVersionExperimentTreatmentCreateRequestDataRelationships
{
    /// <summary>
    /// The experiment to add the treatment to, as the original experiment resource, which Apple
    /// deprecated and replaced with the v2 one. Its type is <c>appStoreVersionExperiments</c>.
    /// Leave it out, and set <see cref="AppStoreVersionExperimentV2"/>.
    /// </summary>
    [JsonPropertyName("appStoreVersionExperiment")]
    public RelationshipDeclaration? AppStoreVersionExperiment { get; set; }

    /// <summary>
    /// The experiment to add the treatment to, as the v2 experiment resource. Its type is also
    /// <c>appStoreVersionExperiments</c>. This relationship is required: Apple's reference leaves
    /// it optional, but a treatment needs an experiment.
    /// </summary>
    [JsonPropertyName("appStoreVersionExperimentV2")]
    public required RelationshipDeclaration AppStoreVersionExperimentV2 { get; set; }
}
