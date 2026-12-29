using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether your server accepted the call of a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookdelivery/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<WebhookDeliveryState>))]
public enum WebhookDeliveryState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Your server accepted the call.
    /// </summary>
    [EnumMember(Value = "SUCCEEDED")]
    Succeeded,

    /// <summary>
    /// The call didn't get through, or your server refused it. You can send it again.
    /// </summary>
    [EnumMember(Value = "FAILED")]
    Failed,

    /// <summary>
    /// App Store Connect is still calling your server.
    /// </summary>
    [EnumMember(Value = "PENDING")]
    Pending
}
