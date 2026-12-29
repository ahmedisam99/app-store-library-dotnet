using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class CiXcodeVersionTests
{
    [Fact]
    public async Task ReadsAnXcodeVersion()
    {
        var (client, handler) = GetClientWithJson("models.ciXcodeVersionResponse.json");

        var response = await client.GetCiXcodeVersionAsync(
            "Xcode12E507:stable",
            new AppStoreConnectQuery().Include("macOsVersions"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/ciXcodeVersions/Xcode12E507:stable?include=macOsVersions", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("Xcode12E507:stable", response.Data.Id);
        Assert.Equal("Xcode12E507:stable", response.Data.Attributes!.Version);
        Assert.Equal("Xcode 12.5.1 (12E507)", response.Data.Attributes.Name);

        var devices = response.Data.Attributes.TestDestinations!;
        Assert.Equal([CiTestDestinationKind.Simulator, CiTestDestinationKind.Mac, CiTestDestinationKind.Mac], devices.Select(device => device.Kind!.Value));
        Assert.Equal("iPhone 8", devices[0].DeviceTypeName);
        Assert.Equal("com.apple.CoreSimulator.SimDeviceType.iPhone-8", devices[0].DeviceTypeIdentifier);
        Assert.Equal("iOS 13.0", Assert.Single(devices[0].AvailableRuntimes!).RuntimeName);
        Assert.Equal("com.apple.CoreSimulator.SimRuntime.iOS-13-0", devices[0].AvailableRuntimes![0].RuntimeIdentifier);
    }

    [Fact]
    public async Task ReadsAMacOsVersion()
    {
        var (client, handler) = GetClientWithJson("models.ciMacOsVersionResponse.json");

        var response = await client.GetCiMacOsVersionAsync(
            "20G95",
            new AppStoreConnectQuery().Include("xcodeVersions"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/ciMacOsVersions/20G95?include=xcodeVersions", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("20G95", response.Data.Id);
        Assert.Equal("20G95", response.Data.Attributes!.Version);
        Assert.Equal("macOS Big Sur 11.5.2 (20G95)", response.Data.Attributes.Name);
    }

    [Fact]
    public async Task ListsTheVersionsAndWhichGoTogether()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/ciXcodeVersions", (client, token) => client.ListCiXcodeVersionsAsync(query, token));
        await AssertList("/v1/ciMacOsVersions", (client, token) => client.ListCiMacOsVersionsAsync(query, token));
        await AssertList("/v1/ciXcodeVersions/Xcode12E507:stable/macOsVersions", (client, token) => client.ListMacOsVersionsForCiXcodeVersionAsync("Xcode12E507:stable", query, token));
        await AssertList("/v1/ciMacOsVersions/20G95/xcodeVersions", (client, token) => client.ListXcodeVersionsForCiMacOsVersionAsync("20G95", query, token));
    }
}
