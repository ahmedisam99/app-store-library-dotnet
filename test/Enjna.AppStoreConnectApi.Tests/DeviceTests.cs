using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class DeviceTests
{
    private const string Udid = "00000000-0000000000000001";

    [Fact]
    public async Task ListsTheDevicesAndKeepsOneWithAStatusAppleDoesNotDocument()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"devices","id":"device-1","attributes":{"name":"Test device 1","platform":"IOS","udid":"00000000-0000000000000001",
            "deviceClass":"IPHONE","status":"ENABLED","model":"iPhone 16","addedDate":"2026-01-02T03:04:05.000+00:00"}},
            {"type":"devices","id":"device-2","attributes":{"name":"Test device 2","deviceClass":"SOMETHING_NEW","status":"PROCESSING"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/devices"},"meta":{"paging":{"total":2,"limit":200}}}
            """);

        var response = await client.ListDevicesAsync(
            new AppStoreConnectQuery().Filter("platform", "IOS").Sort("name").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/devices?filter[platform]=IOS&sort=name&limit=200", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(2, response.Data.Length);

        var device = response.Data[0];
        Assert.Equal("devices", device.Type);
        Assert.Equal("device-1", device.Id);
        Assert.Equal("Test device 1", device.Attributes!.Name);
        Assert.Equal(BundleIdPlatform.Ios, device.Attributes.Platform);
        Assert.Equal(Udid, device.Attributes.Udid);
        Assert.Equal(DeviceClass.Iphone, device.Attributes.DeviceClass);
        Assert.Equal(DeviceStatus.Enabled, device.Attributes.Status);
        Assert.Equal("iPhone 16", device.Attributes.Model);
        Assert.Equal(DateTimeOffset.Parse("2026-01-02T03:04:05Z"), device.Attributes.AddedDate);

        var processing = response.Data[1].Attributes!;
        Assert.Equal("Test device 2", processing.Name);
        Assert.Equal(DeviceClass._Unmapped, processing.DeviceClass);
        Assert.Equal(DeviceStatus._Unmapped, processing.Status);
    }

    [Fact]
    public async Task RegistersADevice()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"devices","id":"device-1","attributes":{"name":"Test device 1","status":"ENABLED"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateDeviceAsync(
            new DeviceCreateRequest
            {
                Data = new DeviceCreateRequestData
                {
                    Attributes = new DeviceCreateRequestDataAttributes
                    {
                        Name = "Test device 1",
                        Platform = BundleIdPlatform.Ios,
                        Udid = Udid
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/devices",
            """{"data":{"type":"devices","attributes":{"name":"Test device 1","platform":"IOS","udid":"00000000-0000000000000001"}}}""");
        Assert.Equal("device-1", response.Data.Id);
    }

    [Fact]
    public async Task ReadsADevice()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"devices","id":"device-1","attributes":{"deviceClass":"APPLE_VISION_PRO"}}}""");

        var response = await client.GetDeviceAsync(
            "device-1",
            new AppStoreConnectQuery().Fields("devices", "deviceClass"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/devices/device-1?fields[devices]=deviceClass", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(DeviceClass.AppleVisionPro, response.Data.Attributes!.DeviceClass);
    }

    [Fact]
    public async Task DisablesADeviceAndLeavesItsNameAlone()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"devices","id":"device-1","attributes":{"name":"Test device 1","status":"DISABLED"}}}""");

        var response = await client.UpdateDeviceAsync(
            "device-1",
            new DeviceUpdateRequest
            {
                Data = new DeviceUpdateRequestData
                {
                    Id = "device-1",
                    Attributes = new DeviceUpdateRequestDataAttributes { Status = DeviceStatus.Disabled }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/devices/device-1",
            """{"data":{"type":"devices","id":"device-1","attributes":{"status":"DISABLED"}}}""");
        Assert.Equal(DeviceStatus.Disabled, response.Data.Attributes!.Status);
    }
}
