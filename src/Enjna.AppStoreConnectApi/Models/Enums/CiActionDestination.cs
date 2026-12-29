using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What an action builds for.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciaction"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiActionDestination>))]
public enum CiActionDestination
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Any iOS device.
    /// </summary>
    [EnumMember(Value = "ANY_IOS_DEVICE")]
    AnyIosDevice,

    /// <summary>
    /// Any iOS simulator.
    /// </summary>
    [EnumMember(Value = "ANY_IOS_SIMULATOR")]
    AnyIosSimulator,

    /// <summary>
    /// Any tvOS device.
    /// </summary>
    [EnumMember(Value = "ANY_TVOS_DEVICE")]
    AnyTvOsDevice,

    /// <summary>
    /// Any tvOS simulator.
    /// </summary>
    [EnumMember(Value = "ANY_TVOS_SIMULATOR")]
    AnyTvOsSimulator,

    /// <summary>
    /// Any watchOS device.
    /// </summary>
    [EnumMember(Value = "ANY_WATCHOS_DEVICE")]
    AnyWatchOsDevice,

    /// <summary>
    /// Any watchOS simulator.
    /// </summary>
    [EnumMember(Value = "ANY_WATCHOS_SIMULATOR")]
    AnyWatchOsSimulator,

    /// <summary>
    /// Any Mac.
    /// </summary>
    [EnumMember(Value = "ANY_MAC")]
    AnyMac,

    /// <summary>
    /// Any Mac, with Mac Catalyst.
    /// </summary>
    [EnumMember(Value = "ANY_MAC_CATALYST")]
    AnyMacCatalyst,

    /// <summary>
    /// Any visionOS device.
    /// </summary>
    [EnumMember(Value = "ANY_VISIONOS_DEVICE")]
    AnyVisionOsDevice,

    /// <summary>
    /// Any visionOS simulator.
    /// </summary>
    [EnumMember(Value = "ANY_VISIONOS_SIMULATOR")]
    AnyVisionOsSimulator
}
