using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AppClipTests
{
    private const string AppClipId = "37453eec-75b3-4578-aba4-ah345936650";

    /// <summary>
    /// The response is the example in Apple's reference for this endpoint.
    /// </summary>
    [Fact]
    public async Task ListsTheAppClipsOfAnApp()
    {
        var (client, handler) = GetClientWithJson("models.appClipsResponse.json");

        var response = await client.ListAppClipsForAppAsync(
            "1000001234",
            new AppStoreConnectQuery().Filter("bundleId", "com.domain.app.AppClip").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/1000001234/appClips?filter[bundleId]=com.domain.app.AppClip&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var appClip = Assert.Single(response.Data);
        Assert.Equal("appClips", appClip.Type);
        Assert.Equal(AppClipId, appClip.Id);
        Assert.Equal("com.domain.app.AppClip", appClip.Attributes!.BundleId);
        Assert.Equal(
            $"{BaseUrl}/v1/appClips/{AppClipId}/appClipAdvancedExperiences",
            appClip.Relationships!["appClipAdvancedExperiences"].Links!.Related);
        Assert.Equal(1, response.Meta!.Paging!.Total);
    }

    [Fact]
    public async Task ReadsAnAppClip()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appClips","id":"clip-1","attributes":{"bundleId":"com.example.app.Clip"}}}""");

        var response = await client.GetAppClipAsync(
            "clip-1",
            new AppStoreConnectQuery().Include("appClipDefaultExperiences").Limit("appClipDefaultExperiences", 50),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClips/clip-1?include=appClipDefaultExperiences&limit[appClipDefaultExperiences]=50",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("clip-1", response.Data.Id);
        Assert.Equal("com.example.app.Clip", response.Data.Attributes!.BundleId);
    }
}
