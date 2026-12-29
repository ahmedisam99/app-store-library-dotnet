using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The base class of the actions and start conditions of a workflow, and of everything in them. You
/// read them, change them, and send them back.
/// </summary>
/// <remarks>
/// A new list of actions replaces the one Apple has. Apple doesn't say whether a start condition
/// does too, or is merged. So a member that Apple added after this version stays in what you send
/// back, although you can't see it here.
/// </remarks>
public abstract class CiWorkflowPart
{
    private protected CiWorkflowPart()
    {
    }

    [JsonInclude]
    [JsonExtensionData]
    private Dictionary<string, JsonElement>? UnknownMembers { get; set; }
}
