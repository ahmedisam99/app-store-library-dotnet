using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class CiProductTests
{
    private const string ProductId = "1987a0d5-a64d-4799-b7d2-a9135ffca469";

    [Fact]
    public async Task ReadsAProduct()
    {
        var (client, handler) = GetClientWithJson("models.ciProductResponse.json");

        var response = await client.GetCiProductAsync(
            ProductId,
            new AppStoreConnectQuery().Include("app").Limit("primaryRepositories", 50),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + $"/v1/ciProducts/{ProductId}?include=app&limit[primaryRepositories]=50",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("ciProducts", response.Data.Type);
        Assert.Equal(ProductId, response.Data.Id);
        Assert.Equal("test-ac822ba6-97a1-4a4f-84f3-4b80a71150fc", response.Data.Attributes!.Name);
        Assert.Equal(DateTimeOffset.Parse("2021-08-17T18:02:43.097Z"), response.Data.Attributes.CreatedDate);
        Assert.Equal(CiProductType.App, response.Data.Attributes.ProductType);
    }

    [Fact]
    public async Task ListsTheProductsOfAnAppThatMayHaveNone()
    {
        var (client, handler) = GetClientWithBody("""{"data":[],"links":{"self":"https://api.appstoreconnect.apple.com/v1/ciProducts"}}""");

        var response = await client.ListCiProductsAsync(
            new AppStoreConnectQuery().Filter("app", "6446998023"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/ciProducts?filter[app]=6446998023", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Empty(response.Data);
    }

    [Fact]
    public async Task ReadsTheProductOfAnAppThatMayHaveNone()
    {
        var (client, handler) = GetClientWithJson("models.ciProductResponse.json");
        handler.EnqueueJson("""{"data":null,"links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/6446998023/ciProduct"}}""");
        handler.EnqueueJson(
            """{"errors":[{"status":"404","code":"NOT_FOUND","title":"The specified resource does not exist"}]}""",
            HttpStatusCode.NotFound);

        var response = await client.GetCiProductForAppAsync(
            "6446998023",
            new AppStoreConnectQuery().Fields("ciProducts", "name"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/apps/6446998023/ciProduct?fields[ciProducts]=name", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(ProductId, response.Data.Id);

        response = await client.GetCiProductForAppAsync("6446998023", cancellationToken: TestContext.Current.CancellationToken);
        Assert.Null(response.Data);

        var exception = await Assert.ThrowsAsync<APIException>(() =>
            client.GetCiProductForAppAsync("6446998023", cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(404, exception.HttpStatusCode);
    }

    [Fact]
    public async Task ListsAndReadsWhatBelongsToAProduct()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/ciProducts/1/workflows", (client, token) => client.ListWorkflowsForCiProductAsync("1", query, token));
        await AssertList("/v1/ciProducts/1/primaryRepositories", (client, token) => client.ListPrimaryRepositoriesForCiProductAsync("1", query, token));
        await AssertList("/v1/ciProducts/1/additionalRepositories", (client, token) => client.ListAdditionalRepositoriesForCiProductAsync("1", query, token));
        await AssertRead("/v1/ciProducts/1/app?include=ciProduct", (client, token) => client.GetAppForCiProductAsync("1", new AppStoreConnectQuery().Include("ciProduct"), token));
    }

    [Fact]
    public Task DeletesAProduct() =>
        AssertDelete($"/v1/ciProducts/{ProductId}", (client, token) => client.DeleteCiProductAsync(ProductId, token));
}
