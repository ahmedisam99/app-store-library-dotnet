using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The responses have the shape of the examples in Apple's reference. The URLs, checksums and key
/// blobs are made up.
/// </summary>
public class AlternativeDistributionPackageTests
{
    private const string Version =
        """
        {"type":"alternativeDistributionPackageVersions","id":"version-1","attributes":{"url":"https://example.com/package.zip?accessKey=made-up",
        "urlExpirationDate":"2024-03-29T21:09:21-07:00","version":"1","fileChecksum":"made up","state":"COMPLETED"},
        "relationships":{"variants":{"data":[{"type":"alternativeDistributionPackageVariants","id":"variant-1"}]},
        "deltas":{"data":[{"type":"alternativeDistributionPackageDeltas","id":"delta-1"}]},
        "alternativeDistributionPackage":{"data":{"type":"alternativeDistributionPackages","id":"package-1"}}}}
        """;

    private const string Variant =
        """
        {"type":"alternativeDistributionPackageVariants","id":"variant-1","attributes":{"url":"https://example.com/variant.ipa?accessKey=made-up",
        "urlExpirationDate":"2024-03-29T21:57:24-07:00","alternativeDistributionKeyBlob":"bWFkZSB1cA==","fileChecksum":"made up"}}
        """;

    private const string Delta =
        """
        {"type":"alternativeDistributionPackageDeltas","id":"delta-1","attributes":{"url":"https://example.com/delta.ipa?accessKey=made-up",
        "urlExpirationDate":"2024-03-29T21:25:47-07:00","alternativeDistributionKeyBlob":"bWFkZSB1cA==","fileChecksum":"made up"}}
        """;

    [Fact]
    public async Task CreatesThePackageOfAnAppStoreVersion()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"alternativeDistributionPackages","id":"package-1","relationships":{"versions":{"links":{
            "related":"https://api.appstoreconnect.apple.com/v1/alternativeDistributionPackages/package-1/versions"}}}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateAlternativeDistributionPackageAsync(
            new AlternativeDistributionPackageCreateRequest
            {
                Data = new AlternativeDistributionPackageCreateRequestData
                {
                    Relationships = new AlternativeDistributionPackageCreateRequestDataRelationships
                    {
                        AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "3fb74833-4bf4-4c34-9cfd-f9dc4978ea45")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/alternativeDistributionPackages",
            """
            {"data":{"type":"alternativeDistributionPackages","relationships":{"appStoreVersion":{"data":{
            "type":"appStoreVersions","id":"3fb74833-4bf4-4c34-9cfd-f9dc4978ea45"}}}}}
            """);
        Assert.Equal("package-1", response.Data.Id);
        Assert.Null(response.Data.Attributes);
        Assert.Equal(BaseUrl + "/v1/alternativeDistributionPackages/package-1/versions", response.Data.Relationships!["versions"].Links!.Related);
    }

    [Fact]
    public async Task ReadsAPackageWithItsVersions()
    {
        var (client, handler) = GetClientWithBody(
            $$$$"""
            {"data":{"type":"alternativeDistributionPackages","id":"package-1","attributes":{"sourceFileChecksum":{
            "file":{"hash":"made up","algorithm":"SHA_256"},"composite":{"hash":"made up too","algorithm":"MD5"}}},
            "relationships":{"versions":{"data":[{"type":"alternativeDistributionPackageVersions","id":"version-1"}]}}},"included":[{{{{Version}}}}]}
            """);

        var response = await client.GetAlternativeDistributionPackageAsync(
            "package-1",
            new AppStoreConnectQuery().Include("versions").Limit("versions", 50),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/alternativeDistributionPackages/package-1?include=versions&limit[versions]=50",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("alternativeDistributionPackages", response.Data.Type);
        Assert.Equal("made up", response.Data.Attributes!.SourceFileChecksum!.File!.Hash);
        Assert.Equal(ChecksumAlgorithm.Sha256, response.Data.Attributes.SourceFileChecksum.File.Algorithm);
        Assert.Equal("made up too", response.Data.Attributes.SourceFileChecksum.Composite!.Hash);
        Assert.Equal(ChecksumAlgorithm.Md5, response.Data.Attributes.SourceFileChecksum.Composite.Algorithm);
        Assert.True(response.TryGetIncluded<AlternativeDistributionPackageVersion>(
            "alternativeDistributionPackageVersions",
            Assert.Single(response.Data.Relationships!["versions"].ToMany()).Id,
            out var version));
        AssertVersion(version);
    }

    [Fact]
    public async Task ReadsThePackageOfAnAppStoreVersionThatMayHaveNone()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"alternativeDistributionPackages","id":"package-1"}}""");
        handler.EnqueueJson("""{"data":null,"links":{"self":"https://api.appstoreconnect.apple.com/v1/appStoreVersions/1/alternativeDistributionPackage"}}""");

        var response = await client.GetAlternativeDistributionPackageForAppStoreVersionAsync(
            "1",
            new AppStoreConnectQuery().Include("versions"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/appStoreVersions/1/alternativeDistributionPackage?include=versions", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("package-1", response.Data.Id);

        response = await client.GetAlternativeDistributionPackageForAppStoreVersionAsync("1", cancellationToken: TestContext.Current.CancellationToken);
        Assert.Null(response.Data);
    }

    [Fact]
    public async Task ListsTheCurrentVersionAndKeepsTheRestWhenAStateIsNew()
    {
        var (client, handler) = GetClientWithBody(
            $$$$"""
            {"data":[{{{{Version}}}},{"type":"alternativeDistributionPackageVersions","id":"version-0","attributes":{"version":"0","state":"REPLACED"}},
            {"type":"alternativeDistributionPackageVersions","id":"version-2","attributes":{"url":null,"urlExpirationDate":null,"version":"2","state":"SOMETHING_NEW"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/alternativeDistributionPackages/package-1/versions"},"meta":{"paging":{"total":3,"limit":200}}}
            """);

        var response = await client.ListVersionsForAlternativeDistributionPackageAsync(
            "package-1",
            new AppStoreConnectQuery().Filter("state", "COMPLETED").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/alternativeDistributionPackages/package-1/versions?filter[state]=COMPLETED&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(3, response.Data.Length);
        AssertVersion(response.Data[0]);
        Assert.Equal(AlternativeDistributionPackageVersionState.Replaced, response.Data[1].Attributes!.State);
        Assert.Equal(AlternativeDistributionPackageVersionState._Unmapped, response.Data[2].Attributes!.State);
        Assert.Equal("2", response.Data[2].Attributes!.Version);
        Assert.Null(response.Data[2].Attributes!.UrlExpirationDate);
    }

    [Fact]
    public async Task ReadsAVersionWithItsVariantsAndDeltas()
    {
        var (client, handler) = GetClientWithBody($$$$"""{"data":{{{{Version}}}},"included":[{{{{Variant}}}},{{{{Delta}}}}]}""");

        var response = await client.GetAlternativeDistributionPackageVersionAsync(
            "version-1",
            new AppStoreConnectQuery().Include("variants", "deltas").Limit("variants", 50),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/alternativeDistributionPackageVersions/version-1?include=variants,deltas&limit[variants]=50",
            handler.CapturedRequest.RequestUri!.ToString());
        AssertVersion(response.Data);
        Assert.Equal("package-1", response.Data.Relationships!["alternativeDistributionPackage"].ToOne()!.Id);
        Assert.True(response.TryGetIncluded<AlternativeDistributionPackageVariant>("alternativeDistributionPackageVariants", "variant-1", out var variant));
        AssertVariant(variant);
        Assert.True(response.TryGetIncluded<AlternativeDistributionPackageDelta>("alternativeDistributionPackageDeltas", "delta-1", out var delta));
        AssertDelta(delta);
    }

    [Fact]
    public async Task ListsTheVariantsOfAVersion()
    {
        var (client, handler) = GetClientWithBody(
            $$$$"""{"data":[{{{{Variant}}}}],"links":{"self":"https://api.appstoreconnect.apple.com/v1/alternativeDistributionPackageVersions/version-1/variants"}}""");

        var response = await client.ListVariantsForAlternativeDistributionPackageVersionAsync(
            "version-1",
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/alternativeDistributionPackageVersions/version-1/variants?limit=200", handler.CapturedRequest.RequestUri!.ToString());
        AssertVariant(Assert.Single(response.Data));
    }

    [Fact]
    public async Task ListsTheDeltasOfAVersion()
    {
        var (client, handler) = GetClientWithBody(
            $$$$"""{"data":[{{{{Delta}}}}],"links":{"self":"https://api.appstoreconnect.apple.com/v1/alternativeDistributionPackageVersions/version-1/deltas"}}""");

        var response = await client.ListDeltasForAlternativeDistributionPackageVersionAsync(
            "version-1",
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/alternativeDistributionPackageVersions/version-1/deltas?limit=200", handler.CapturedRequest.RequestUri!.ToString());
        AssertDelta(Assert.Single(response.Data));
    }

    [Fact]
    public async Task ReadsAVariantAndADelta()
    {
        var (client, handler) = GetClientWithBody($$$$"""{"data":{{{{Variant}}}}}""");
        handler.EnqueueJson($$$$"""{"data":{{{{Delta}}}}}""");

        var variant = await client.GetAlternativeDistributionPackageVariantAsync(
            "variant-1",
            new AppStoreConnectQuery().Fields("alternativeDistributionPackageVariants", "url"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/alternativeDistributionPackageVariants/variant-1?fields[alternativeDistributionPackageVariants]=url",
            handler.CapturedRequest.RequestUri!.ToString());
        AssertVariant(variant.Data);

        var delta = await client.GetAlternativeDistributionPackageDeltaAsync(
            "delta-1",
            new AppStoreConnectQuery().Fields("alternativeDistributionPackageDeltas", "url"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest.Method);
        Assert.Equal(
            BaseUrl + "/v1/alternativeDistributionPackageDeltas/delta-1?fields[alternativeDistributionPackageDeltas]=url",
            handler.CapturedRequest.RequestUri!.ToString());
        AssertDelta(delta.Data);
    }

    private static void AssertVersion(AlternativeDistributionPackageVersion version)
    {
        Assert.Equal("version-1", version.Id);
        Assert.Equal("https://example.com/package.zip?accessKey=made-up", version.Attributes!.Url);
        Assert.Equal(DateTimeOffset.Parse("2024-03-30T04:09:21Z"), version.Attributes.UrlExpirationDate);
        Assert.Equal("1", version.Attributes.Version);
        Assert.Equal("made up", version.Attributes.FileChecksum);
        Assert.Equal(AlternativeDistributionPackageVersionState.Completed, version.Attributes.State);
    }

    private static void AssertVariant(AlternativeDistributionPackageVariant variant)
    {
        Assert.Equal("variant-1", variant.Id);
        Assert.Equal("https://example.com/variant.ipa?accessKey=made-up", variant.Attributes!.Url);
        Assert.Equal(DateTimeOffset.Parse("2024-03-30T04:57:24Z"), variant.Attributes.UrlExpirationDate);
        Assert.Equal("bWFkZSB1cA==", variant.Attributes.AlternativeDistributionKeyBlob);
        Assert.Equal("made up", variant.Attributes.FileChecksum);
    }

    private static void AssertDelta(AlternativeDistributionPackageDelta delta)
    {
        Assert.Equal("delta-1", delta.Id);
        Assert.Equal("https://example.com/delta.ipa?accessKey=made-up", delta.Attributes!.Url);
        Assert.Equal(DateTimeOffset.Parse("2024-03-30T04:25:47Z"), delta.Attributes.UrlExpirationDate);
        Assert.Equal("bWFkZSB1cA==", delta.Attributes.AlternativeDistributionKeyBlob);
        Assert.Equal("made up", delta.Attributes.FileChecksum);
    }
}
