using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the Sandbox Apple Accounts of your team, which test purchases without paying. There is
    /// no filter, so go through the pages to find one.
    /// </summary>
    /// <remarks>
    /// Only the App Store Connect website can create or delete an account.
    /// </remarks>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Sandbox Testers resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-sandboxtesters"/>
    public async Task<ResourceListResponse<SandboxTesterV2>> ListSandboxTestersAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SandboxTesterV2>>(
                path: "/v2/sandboxTesters",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the territory of a sandbox tester, how fast their subscriptions renew, or whether
    /// their purchases are interrupted.
    /// </summary>
    /// <param name="sandboxTesterId">The opaque resource ID of the sandbox tester.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Sandbox Testers resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-sandboxtesters-_id_"/>
    public async Task<ResourceResponse<SandboxTesterV2>> UpdateSandboxTesterAsync(
        string sandboxTesterId,
        SandboxTesterV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SandboxTesterV2>>(
                path: $"/v2/sandboxTesters/{sandboxTesterId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes every purchase that one or more sandbox testers made in the sandbox, so they can
    /// test buying again.
    /// </summary>
    /// <remarks>
    /// You can't undo this. It covers all the purchases of the account, and not those of one app.
    /// Your customers aren't affected. App Store Connect Help says that it takes longer for an
    /// account with many purchases, and no endpoint says when it is done.
    /// </remarks>
    /// <param name="request">The sandbox testers whose purchases to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Sandbox Testers Clear Purchase History Request resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-sandboxtestersclearpurchasehistoryrequest"/>
    public async Task<ResourceResponse<SandboxTestersClearPurchaseHistoryRequestV2>> CreateSandboxTestersClearPurchaseHistoryRequestAsync(
        SandboxTestersClearPurchaseHistoryRequestV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SandboxTestersClearPurchaseHistoryRequestV2>>(
                path: "/v2/sandboxTestersClearPurchaseHistoryRequest",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
