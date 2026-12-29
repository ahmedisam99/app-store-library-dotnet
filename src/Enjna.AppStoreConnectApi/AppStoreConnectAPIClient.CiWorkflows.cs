using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Creates a workflow for a product.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The product has to be there, so set up Xcode Cloud in Xcode first. Apple doesn't say whether
    /// two workflows of a product can have the same name, so look for it with
    /// <see cref="ListWorkflowsForCiProductAsync"/> before you create one again.
    /// </para>
    /// <para>
    /// The API can't add post-actions, such as sending the build to testers, or environment
    /// variables. Do that in Xcode or App Store Connect. An active workflow doesn't wait for it:
    /// the next change that meets a start condition starts a build, which uses the compute hours of
    /// your team. To add them first, create the workflow with
    /// <see cref="CiWorkflowCreateRequestDataAttributes.IsEnabled"/> set to <c>false</c>.
    /// </para>
    /// </remarks>
    /// <param name="request">The workflow to create, with its product, repository, and Xcode and macOS versions.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Workflows resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-ciworkflows"/>
    /// <seealso href="https://developer.apple.com/documentation/xcode/configuring-start-conditions"/>
    public async Task<ResourceResponse<CiWorkflow>> CreateCiWorkflowAsync(
        CiWorkflowCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiWorkflow>>(
                path: "/v1/ciWorkflows",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one workflow. Include <c>repository</c>, <c>xcodeVersion</c> and <c>macOsVersion</c>
    /// to read what it builds.
    /// </summary>
    /// <param name="ciWorkflowId">The opaque resource ID of the workflow.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Workflows resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciworkflows-_id_"/>
    public async Task<ResourceResponse<CiWorkflow>> GetCiWorkflowAsync(
        string ciWorkflowId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiWorkflow>>(
                path: $"/v1/ciWorkflows/{ciWorkflowId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a workflow, or deactivates it. What you don't assign stays as it is.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The actions are replaced as a whole. Apple doesn't say whether a start condition is too, or
    /// is merged. So for both, read the workflow right before, change what you read, and send all
    /// of it. <see cref="CiWorkflowUpdateRequestDataAttributes"/> says what removes one.
    /// </para>
    /// <para>
    /// Look at the post-actions in App Store Connect after you change the actions. The API doesn't
    /// show them, and Apple doesn't say whether they stay.
    /// </para>
    /// <para>
    /// To stop a workflow, set <see cref="CiWorkflowUpdateRequestDataAttributes.IsEnabled"/> to
    /// <c>false</c>. It keeps its builds and their artifacts, and you can activate it again at any
    /// time. Apple doesn't say what happens to a build that is running.
    /// </para>
    /// <para>
    /// In 2023, Apple was seen to refuse a new description alone, with a 409 that asks for
    /// <c>startConditions</c>. The API has no such attribute. If you get it, send the start
    /// conditions of the workflow too.
    /// </para>
    /// </remarks>
    /// <param name="ciWorkflowId">The opaque resource ID of the workflow.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Workflows resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-ciworkflows-_id_"/>
    /// <seealso href="https://developer.apple.com/documentation/xcode/developing-a-workflow-strategy-for-xcode-cloud"/>
    public async Task<ResourceResponse<CiWorkflow>> UpdateCiWorkflowAsync(
        string ciWorkflowId,
        CiWorkflowUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiWorkflow>>(
                path: $"/v1/ciWorkflows/{ciWorkflowId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a workflow, with its builds and their artifacts. You can't undo this.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Your whole team loses them. To stop a workflow and keep them, set
    /// <see cref="CiWorkflowUpdateRequestDataAttributes.IsEnabled"/> to <c>false</c> instead.
    /// </para>
    /// <para>
    /// Apple doesn't say what happens to a build that is running, or to the builds that TestFlight
    /// and App Store Connect got from the workflow.
    /// </para>
    /// </remarks>
    /// <param name="ciWorkflowId">The opaque resource ID of the workflow.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-ciworkflows-_id_"/>
    /// <seealso href="https://developer.apple.com/documentation/xcode/developing-a-workflow-strategy-for-xcode-cloud"/>
    public async Task DeleteCiWorkflowAsync(
        string ciWorkflowId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/ciWorkflows/{ciWorkflowId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the Git repository that a workflow builds.
    /// </summary>
    /// <param name="ciWorkflowId">The opaque resource ID of the workflow.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Repositories resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciworkflows-_id_-repository"/>
    public async Task<ResourceResponse<ScmRepository>> GetRepositoryForCiWorkflowAsync(
        string ciWorkflowId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ScmRepository>>(
                path: $"/v1/ciWorkflows/{ciWorkflowId}/repository",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the Git repository that a workflow builds.
    /// </summary>
    /// <param name="ciWorkflowId">The opaque resource ID of the workflow.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the repository.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciworkflows-_id_-relationships-repository"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetRepositoryIdForCiWorkflowAsync(
        string ciWorkflowId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/ciWorkflows/{ciWorkflowId}/relationships/repository",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
