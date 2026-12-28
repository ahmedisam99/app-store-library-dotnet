using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One entry of the <c>included</c> array of a
/// <see cref="GameCenterMatchmakingRuleSetTestCreateRequest"/>. Apple allows two resource types
/// there, and the two types listed below are the only ones that implement this interface.
/// </summary>
/// <remarks>
/// Every allowed type is named in a <see cref="JsonDerivedTypeAttribute"/> so that the serializer
/// writes an entry by its own runtime type, as <see cref="ISubscriptionUpdateRequestIncludedResource"/>
/// explains.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesettestcreaterequest"/>
[JsonDerivedType(typeof(GameCenterMatchmakingTestRequestInlineCreate))]
[JsonDerivedType(typeof(GameCenterMatchmakingTestPlayerPropertyInlineCreate))]
public interface IGameCenterMatchmakingRuleSetTestCreateRequestIncludedResource
{
}
