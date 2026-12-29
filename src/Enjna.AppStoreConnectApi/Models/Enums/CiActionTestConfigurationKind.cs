using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Which tests a test action runs.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciaction/testconfiguration-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiActionTestConfigurationKind>))]
public enum CiActionTestConfigurationKind
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The tests that the scheme runs.
    /// </summary>
    [EnumMember(Value = "USE_SCHEME_SETTINGS")]
    UseSchemeSettings,

    /// <summary>
    /// The tests of the test plan in <see cref="CiActionTestConfiguration.TestPlanName"/>.
    /// </summary>
    [EnumMember(Value = "SPECIFIC_TEST_PLANS")]
    SpecificTestPlans
}
