using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A role or a permission of a person on your team, which decides what they can see and do.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/userrole"/>
[JsonConverter(typeof(JsonEnumMemberConverter<UserRole>))]
public enum UserRole
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Admin: does most of what the Account Holder does, and sees all apps.
    /// </summary>
    [EnumMember(Value = "ADMIN")]
    Admin,

    /// <summary>
    /// Finance: manages financial reports and tax forms, and sees all apps.
    /// </summary>
    [EnumMember(Value = "FINANCE")]
    Finance,

    /// <summary>
    /// Account Holder: signs the legal agreements with Apple. Only one person has this role, and
    /// only Apple's website can transfer it.
    /// </summary>
    [EnumMember(Value = "ACCOUNT_HOLDER")]
    AccountHolder,

    /// <summary>
    /// Sales: analyzes sales and downloads.
    /// </summary>
    [EnumMember(Value = "SALES")]
    Sales,

    /// <summary>
    /// Marketing: manages marketing materials, and hears from Apple when an app may be featured.
    /// </summary>
    [EnumMember(Value = "MARKETING")]
    Marketing,

    /// <summary>
    /// App Manager: manages everything about an app, such as its price, its App Store information
    /// and its releases.
    /// </summary>
    [EnumMember(Value = "APP_MANAGER")]
    AppManager,

    /// <summary>
    /// Developer: manages the development and delivery of an app.
    /// </summary>
    [EnumMember(Value = "DEVELOPER")]
    Developer,

    /// <summary>
    /// Customer Support: reads customer reviews and responds to them.
    /// </summary>
    [EnumMember(Value = "CUSTOMER_SUPPORT")]
    CustomerSupport,

    /// <summary>
    /// A permission to create apps, for someone with the Developer or Marketing role.
    /// </summary>
    [EnumMember(Value = "CREATE_APPS")]
    CreateApps,

    /// <summary>
    /// A permission to sign software with the Developer ID certificate that Apple keeps for your
    /// team. It needs access to certificates, identifiers and profiles.
    /// </summary>
    [EnumMember(Value = "CLOUD_MANAGED_DEVELOPER_ID")]
    CloudManagedDeveloperId,

    /// <summary>
    /// A permission to sign apps with the distribution certificate that Apple keeps for your team.
    /// It needs access to certificates, identifiers and profiles.
    /// </summary>
    [EnumMember(Value = "CLOUD_MANAGED_APP_DISTRIBUTION")]
    CloudManagedAppDistribution,

    /// <summary>
    /// A permission to generate an individual API key.
    /// </summary>
    [EnumMember(Value = "GENERATE_INDIVIDUAL_KEYS")]
    GenerateIndividualKeys
}
