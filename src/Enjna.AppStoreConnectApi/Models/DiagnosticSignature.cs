namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Diagnostic Signatures resource. A signature is a pattern of
/// function calls that keeps causing hangs, disk writes, or slow launches in a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticsignature"/>
public sealed class DiagnosticSignature : Resource<DiagnosticSignatureAttributes>
{
}
