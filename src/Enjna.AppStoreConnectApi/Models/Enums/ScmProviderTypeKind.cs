using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A service that hosts Git repositories.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/scmprovidertype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<ScmProviderTypeKind>))]
public enum ScmProviderTypeKind
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Bitbucket Cloud.
    /// </summary>
    [EnumMember(Value = "BITBUCKET_CLOUD")]
    BitbucketCloud,

    /// <summary>
    /// Bitbucket Server.
    /// </summary>
    [EnumMember(Value = "BITBUCKET_SERVER")]
    BitbucketServer,

    /// <summary>
    /// GitHub.
    /// </summary>
    [EnumMember(Value = "GITHUB_CLOUD")]
    GithubCloud,

    /// <summary>
    /// GitHub Enterprise.
    /// </summary>
    [EnumMember(Value = "GITHUB_ENTERPRISE")]
    GithubEnterprise,

    /// <summary>
    /// GitLab.
    /// </summary>
    [EnumMember(Value = "GITLAB_CLOUD")]
    GitlabCloud,

    /// <summary>
    /// A self-managed GitLab instance.
    /// </summary>
    [EnumMember(Value = "GITLAB_SELF_MANAGED")]
    GitlabSelfManaged
}
