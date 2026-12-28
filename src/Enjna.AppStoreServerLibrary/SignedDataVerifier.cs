using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreServerLibrary.Models;
using Enjna.AppStoreServerLibrary.Models.Enums;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Enjna.AppStoreServerLibrary;

/// <summary>
/// A class providing utility methods for verifying and decoding App Store signed data.
/// </summary>
public class SignedDataVerifier : IDisposable
{
    private const long MaxSkewMilliseconds = 60_000;
    private const int MaximumCacheSize = 32;
    private const long CacheTimeLimitMilliseconds = 15 * 60 * 1_000;

    private static readonly string LeafOid = "1.2.840.113635.100.6.11.1";
    private static readonly string IntermediateOid = "1.2.840.113635.100.6.2.1";
    private static readonly JsonSerializerOptions JsonOptions = new();

    private readonly X509Certificate2[] _rootCertificates;
    private readonly bool _enableOnlineChecks;
    private readonly AppStoreEnvironment _environment;
    private bool _disposed;

    internal readonly object CacheLock = new();
    internal readonly Dictionary<string, CacheEntry> Cache = new();

    internal X509Certificate2[] RootCertificates => _rootCertificates;

    /// <summary>
    /// Creates a new <see cref="SignedDataVerifier"/> instance.
    /// </summary>
    /// <param name="appleRootCertificates">A list of DER-encoded Apple root certificates.</param>
    /// <param name="enableOnlineChecks">Whether to enable revocation checking and check expiration using the current date.</param>
    /// <param name="environment">The App Store environment to target for checks.</param>
    public SignedDataVerifier(
        byte[][] appleRootCertificates,
        bool enableOnlineChecks,
        AppStoreEnvironment environment)
    {
        _rootCertificates = appleRootCertificates.Select(LoadCertificate).ToArray();
        _enableOnlineChecks = enableOnlineChecks;
        _environment = environment;
    }

    /// <summary>
    /// Verifies and decodes a signedTransaction obtained from the App Store Server API, an App Store Server Notification, or from a device.
    /// </summary>
    /// <param name="signedTransaction">The signedTransaction field.</param>
    /// <param name="bundleId">An optional bundle ID to validate against the payload.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The decoded transaction info after verification.</returns>
    /// <exception cref="VerificationException">Thrown if the data could not be verified.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/jwstransaction"/>
    public async Task<JWSTransactionDecodedPayload> VerifyAndDecodeTransactionAsync(
        string signedTransaction,
        string? bundleId = null,
        CancellationToken cancellationToken = default)
    {
        var decoded =
            await VerifyJwtAsync<JWSTransactionDecodedPayload>(signedTransaction, ExtractSignedDate, cancellationToken)
                .ConfigureAwait(false);

        if (bundleId is not null && decoded.BundleId != bundleId)
        {
            throw new VerificationException(VerificationStatus.InvalidBundleId);
        }

        if (decoded.Environment != _environment)
        {
            throw new VerificationException(VerificationStatus.InvalidEnvironment);
        }

        return decoded;
    }

    /// <summary>
    /// Verifies and decodes a signedRenewalInfo obtained from the App Store Server API, an App Store Server Notification, or from a device.
    /// </summary>
    /// <param name="signedRenewalInfo">The signedRenewalInfo field.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The decoded renewal info after verification.</returns>
    /// <exception cref="VerificationException">Thrown if the data could not be verified.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/jwsrenewalinfo"/>
    public async Task<JWSRenewalInfoDecodedPayload> VerifyAndDecodeRenewalInfoAsync(
        string signedRenewalInfo,
        CancellationToken cancellationToken = default)
    {
        var decoded =
            await VerifyJwtAsync<JWSRenewalInfoDecodedPayload>(signedRenewalInfo, ExtractSignedDate, cancellationToken)
                .ConfigureAwait(false);

        if (decoded.Environment != _environment)
        {
            throw new VerificationException(VerificationStatus.InvalidEnvironment);
        }

        return decoded;
    }

    /// <summary>
    /// Verifies and decodes an App Store Server Notification signedPayload.
    /// </summary>
    /// <param name="signedPayload">The payload received by your server.</param>
    /// <param name="bundleId">An optional bundle ID to validate against the payload.</param>
    /// <param name="appAppleId">An optional app Apple ID to validate against the payload.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The decoded payload after verification.</returns>
    /// <exception cref="VerificationException">Thrown if the data could not be verified.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreservernotifications/signedpayload"/>
    public async Task<ResponseBodyV2DecodedPayload> VerifyAndDecodeNotificationAsync(
        string signedPayload,
        string? bundleId = null,
        long? appAppleId = null,
        CancellationToken cancellationToken = default)
    {
        var decoded =
            await VerifyJwtAsync<ResponseBodyV2DecodedPayload>(signedPayload, ExtractSignedDate, cancellationToken)
                .ConfigureAwait(false);

        long? decodedAppAppleId = null;
        string? decodedBundleId = null;
        AppStoreEnvironment? environment = null;

        if (decoded.Data is not null)
        {
            decodedAppAppleId = decoded.Data.AppAppleId;
            decodedBundleId = decoded.Data.BundleId;
            environment = decoded.Data.Environment;
        }
        else if (decoded.Summary is not null)
        {
            decodedAppAppleId = decoded.Summary.AppAppleId;
            decodedBundleId = decoded.Summary.BundleId;
            environment = decoded.Summary.Environment;
        }
        else if (decoded.ExternalPurchaseToken is not null)
        {
            decodedAppAppleId = decoded.ExternalPurchaseToken.AppAppleId;
            decodedBundleId = decoded.ExternalPurchaseToken.BundleId;
            environment =
                decoded.ExternalPurchaseToken.ExternalPurchaseId is not null &&
                decoded.ExternalPurchaseToken.ExternalPurchaseId.StartsWith("SANDBOX")
                    ? AppStoreEnvironment.Sandbox
                    : AppStoreEnvironment.Production;
        }
        else if (decoded.AppData is not null)
        {
            decodedAppAppleId = decoded.AppData.AppAppleId;
            decodedBundleId = decoded.AppData.BundleId;
            environment = decoded.AppData.Environment;
        }
        else if (decoded.UnclaimInfo is not null)
        {
            decodedAppAppleId = decoded.UnclaimInfo.AppAppleId;
            decodedBundleId = decoded.UnclaimInfo.BundleId;
            environment = decoded.UnclaimInfo.Environment;
        }

        if (bundleId is not null && bundleId != decodedBundleId)
        {
            throw new VerificationException(VerificationStatus.InvalidBundleId);
        }

        if (_environment == AppStoreEnvironment.Production && appAppleId is not null && appAppleId != decodedAppAppleId)
        {
            throw new VerificationException(VerificationStatus.InvalidAppAppleId);
        }

        if (_environment != environment)
        {
            throw new VerificationException(VerificationStatus.InvalidEnvironment);
        }

        return decoded;
    }

    /// <summary>
    /// Verifies and decodes a signed AppTransaction.
    /// </summary>
    /// <param name="signedAppTransaction">The signed AppTransaction.</param>
    /// <param name="bundleId">An optional bundle ID to validate against the payload.</param>
    /// <param name="appAppleId">An optional app Apple ID to validate against the payload.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The decoded AppTransaction after validation.</returns>
    /// <exception cref="VerificationException">Thrown if the data could not be verified.</exception>
    /// <seealso href="https://developer.apple.com/documentation/storekit/apptransaction"/>
    public async Task<AppTransaction> VerifyAndDecodeAppTransactionAsync(
        string signedAppTransaction,
        string? bundleId = null,
        long? appAppleId = null,
        CancellationToken cancellationToken = default)
    {
        var decoded =
            await VerifyJwtAsync<AppTransaction>(signedAppTransaction, ExtractReceiptCreationDate, cancellationToken)
                .ConfigureAwait(false);

        if (bundleId is not null && decoded.BundleId != bundleId)
        {
            throw new VerificationException(VerificationStatus.InvalidBundleId);
        }

        if (_environment == AppStoreEnvironment.Production && appAppleId is not null && decoded.AppAppleId != appAppleId)
        {
            throw new VerificationException(VerificationStatus.InvalidAppAppleId);
        }

        if (decoded.ReceiptType != _environment)
        {
            throw new VerificationException(VerificationStatus.InvalidEnvironment);
        }

        return decoded;
    }

    /// <summary>
    /// Verifies and decodes a Retention Messaging API signedPayload.
    /// </summary>
    /// <param name="signedPayload">The payload received by your server.</param>
    /// <param name="appAppleId">An optional app Apple ID to validate against the payload.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The decoded payload after verification.</returns>
    /// <exception cref="VerificationException">Thrown if the data could not be verified.</exception>
    /// <seealso href="https://developer.apple.com/documentation/retentionmessaging/signedpayload"/>
    public async Task<DecodedRealtimeRequestBody> VerifyAndDecodeRealtimeRequestAsync(
        string signedPayload,
        long? appAppleId = null,
        CancellationToken cancellationToken = default)
    {
        var decoded =
            await VerifyJwtAsync<DecodedRealtimeRequestBody>(signedPayload, ExtractSignedDate, cancellationToken)
                .ConfigureAwait(false);

        if (_environment == AppStoreEnvironment.Production && appAppleId is not null && decoded.AppAppleId != appAppleId)
        {
            throw new VerificationException(VerificationStatus.InvalidAppAppleId);
        }

        if (decoded.Environment != _environment)
        {
            throw new VerificationException(VerificationStatus.InvalidEnvironment);
        }

        return decoded;
    }

    private async Task<T> VerifyJwtAsync<T>(
        string jwt,
        Func<T, DateTimeOffset> signedDateExtractor,
        CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var handler = new JsonWebTokenHandler();
            var token = handler.ReadJsonWebToken(jwt);

            var payloadJson = Base64UrlEncoder.DecodeBytes(token.EncodedPayload);
            var payload = JsonSerializer.Deserialize<T>(payloadJson, JsonOptions);

            if (payload is null)
            {
                throw new VerificationException(VerificationStatus.Failure);
            }

            if (_environment is AppStoreEnvironment.Xcode or AppStoreEnvironment.LocalTesting)
            {
                return payload;
            }

            var headerJson = Base64UrlEncoder.Decode(token.EncodedHeader);
            var header = JsonSerializer.Deserialize<JWSDecodedHeader>(headerJson, JsonOptions);
            var certChain = header?.X5C;

            if (certChain is not { Length: 3 })
            {
                throw new VerificationException(VerificationStatus.InvalidChainLength);
            }

            using var leafCert = LoadCertificate(Convert.FromBase64String(certChain[0]));
            using var intermediateCert = LoadCertificate(Convert.FromBase64String(certChain[1]));

            var effectiveDate = _enableOnlineChecks
                ? DateTimeOffset.UtcNow
                : signedDateExtractor(payload);

            var publicKey = VerifyCertificateChain(leafCert, intermediateCert, effectiveDate);

            var validationParams = new TokenValidationParameters
            {
                IssuerSigningKey = publicKey,
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false,
                RequireExpirationTime = false,
                RequireSignedTokens = true
            };

            cancellationToken.ThrowIfCancellationRequested();
            var result = await handler.ValidateTokenAsync(jwt, validationParams).ConfigureAwait(false);
            if (!result.IsValid)
            {
                throw new VerificationException(VerificationStatus.VerificationFailure, result.Exception);
            }

            return payload;
        }
        catch (VerificationException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw new VerificationException(VerificationStatus.VerificationFailure, e);
        }
    }

    internal ECDsaSecurityKey VerifyCertificateChain(
        X509Certificate2 leaf,
        X509Certificate2 intermediate,
        DateTimeOffset effectiveDate)
    {
        var cacheKey = leaf.Thumbprint + ":" + intermediate.Thumbprint;

        if (_enableOnlineChecks)
        {
            lock (CacheLock)
            {
                if (Cache.TryGetValue(cacheKey, out var entry) &&
                    entry.ExpiryTimestamp > DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
                {
                    return entry.PublicKey;
                }
            }
        }

        using var chain = new X509Chain();
        chain.ChainPolicy.RevocationMode = _enableOnlineChecks
            ? X509RevocationMode.Online
            : X509RevocationMode.NoCheck;

        chain.ChainPolicy.RevocationFlag = X509RevocationFlag.ExcludeRoot;
        chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
        chain.ChainPolicy.VerificationTime = effectiveDate.UtcDateTime;

        foreach (var root in _rootCertificates)
        {
            chain.ChainPolicy.CustomTrustStore.Add(root);
        }

        chain.ChainPolicy.ExtraStore.Add(intermediate);

        if (!chain.Build(leaf))
        {
            foreach (var status in chain.ChainStatus)
            {
                if (status.Status.HasFlag(X509ChainStatusFlags.Revoked))
                {
                    throw new VerificationException(VerificationStatus.VerificationFailure);
                }

                if (status.Status.HasFlag(X509ChainStatusFlags.RevocationStatusUnknown)
                    || status.Status.HasFlag(X509ChainStatusFlags.OfflineRevocation))
                {
                    throw new VerificationException(VerificationStatus.RetryableVerificationFailure);
                }
            }

            throw new VerificationException(VerificationStatus.VerificationFailure);
        }

        // Verify Apple OID extensions
        if (!HasExtension(leaf, LeafOid))
        {
            throw new VerificationException(VerificationStatus.VerificationFailure);
        }

        if (!HasExtension(intermediate, IntermediateOid))
        {
            throw new VerificationException(VerificationStatus.VerificationFailure);
        }

        // Verify certificate dates with skew
        CheckDates(leaf, effectiveDate);
        CheckDates(intermediate, effectiveDate);
        CheckDates(chain.ChainElements[^1].Certificate, effectiveDate);

        var ecdsaKey = leaf.GetECDsaPublicKey();

        if (ecdsaKey is null)
        {
            throw new VerificationException(VerificationStatus.InvalidCertificate);
        }

        var publicKey = new ECDsaSecurityKey(ecdsaKey);

        if (_enableOnlineChecks)
        {
            lock (CacheLock)
            {
                var expiry = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + CacheTimeLimitMilliseconds;
                Cache[cacheKey] = new CacheEntry(publicKey, expiry);

                if (Cache.Count > MaximumCacheSize)
                {
                    var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                    var expiredKeys = Cache
                        .Where(kvp => kvp.Value.ExpiryTimestamp < now)
                        .Select(kvp => kvp.Key)
                        .ToList();

                    foreach (var key in expiredKeys)
                    {
                        Cache.Remove(key);
                    }
                }
            }
        }

        return publicKey;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        foreach (var cert in _rootCertificates)
        {
            cert.Dispose();
        }

        lock (CacheLock)
        {
            foreach (var entry in Cache.Values)
            {
                entry.PublicKey.ECDsa.Dispose();
            }

            Cache.Clear();
        }
    }

    internal static X509Certificate2 LoadCertificate(byte[] certificate)
    {
#if NET9_0_OR_GREATER
        return X509CertificateLoader.LoadCertificate(certificate);
#else
        return new X509Certificate2(certificate);
#endif
    }

    private static void CheckDates(X509Certificate2 cert, DateTimeOffset effectiveDate)
    {
        var notBefore = new DateTimeOffset(cert.NotBefore.ToUniversalTime(), TimeSpan.Zero);
        var notAfter = new DateTimeOffset(cert.NotAfter.ToUniversalTime(), TimeSpan.Zero);
        var skew = TimeSpan.FromMilliseconds(MaxSkewMilliseconds);

        if (notBefore > effectiveDate + skew || notAfter < effectiveDate - skew)
        {
            throw new VerificationException(VerificationStatus.InvalidCertificate);
        }
    }

    private static bool HasExtension(X509Certificate2 cert, string oid)
    {
        return cert.Extensions.Any(ext => ext.Oid?.Value == oid);
    }

    private static DateTimeOffset ExtractSignedDate(DecodedSignedData data)
    {
        return data.SignedDate.HasValue
            ? DateTimeOffset.FromUnixTimeMilliseconds(data.SignedDate.Value)
            : DateTimeOffset.UtcNow;
    }

    private static DateTimeOffset ExtractReceiptCreationDate(AppTransaction data)
    {
        return data.ReceiptCreationDate.HasValue
            ? DateTimeOffset.FromUnixTimeMilliseconds(data.ReceiptCreationDate.Value)
            : DateTimeOffset.UtcNow;
    }

    internal sealed class CacheEntry
    {
        public ECDsaSecurityKey PublicKey { get; }
        public long ExpiryTimestamp { get; }

        public CacheEntry(ECDsaSecurityKey publicKey, long expiryTimestamp)
        {
            PublicKey = publicKey;
            ExpiryTimestamp = expiryTimestamp;
        }
    }
}
