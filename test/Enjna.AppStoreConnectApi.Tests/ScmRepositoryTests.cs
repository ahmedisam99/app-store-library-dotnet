using System;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class ScmRepositoryTests
{
    [Fact]
    public async Task ReadsAProviderWhoseUrlIsOnlyAHost()
    {
        var (client, handler) = GetClientWithJson("models.scmProviderResponse.json");

        var response = await client.GetScmProviderAsync(
            "d1b5479e-ce72-402c-8b9a-ea26ef6773f4",
            new AppStoreConnectQuery().Fields("scmProviders", "scmProviderType", "url"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/scmProviders/d1b5479e-ce72-402c-8b9a-ea26ef6773f4?fields[scmProviders]=scmProviderType,url",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("d1b5479e-ce72-402c-8b9a-ea26ef6773f4", response.Data.Id);
        Assert.Equal("github.com", response.Data.Attributes!.Url);
        Assert.Equal(ScmProviderTypeKind.GithubCloud, response.Data.Attributes.ScmProviderType!.Kind);
        Assert.Equal("GitHub", response.Data.Attributes.ScmProviderType.DisplayName);
        Assert.False(response.Data.Attributes.ScmProviderType.IsOnPremise);
    }

    [Fact]
    public async Task ReadsARepository()
    {
        var (client, handler) = GetClientWithJson("models.scmRepositoryResponse.json");

        var response = await client.GetScmRepositoryAsync(
            "a2b04ba9-85fa-478c-87a2-b6d19626b870",
            new AppStoreConnectQuery().Include("scmProvider", "defaultBranch"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/scmRepositories/a2b04ba9-85fa-478c-87a2-b6d19626b870?include=scmProvider,defaultBranch",
            handler.CapturedRequest.RequestUri!.ToString());

        var attributes = response.Data.Attributes!;
        Assert.Null(attributes.LastAccessedDate);
        Assert.Equal("https://github.com/foo/bar.git", attributes.HttpCloneUrl);
        Assert.Equal("ssh://git@github.com/foo/bar.git", attributes.SshCloneUrl);
        Assert.Equal("foo", attributes.OwnerName);
        Assert.Equal("bar", attributes.RepositoryName);
    }

    [Fact]
    public async Task ReadsWhenARepositoryWasLastAccessed()
    {
        var (client, _) = GetClientWithBody(
            """{"data":[{"type":"scmRepositories","id":"1","attributes":{"lastAccessedDate":"2021-08-17T18:02:43.097Z"}}],"links":{"self":"https://api.appstoreconnect.apple.com/v1/scmRepositories"}}""");

        var response = await client.ListScmRepositoriesAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(DateTimeOffset.Parse("2021-08-17T18:02:43.097Z"), Assert.Single(response.Data).Attributes!.LastAccessedDate);
    }

    [Fact]
    public async Task TellsABranchFromATagWithTheSameName()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[
              {"type":"scmGitReferences","id":"branch","attributes":{"name":"release-1.0","canonicalName":"refs/heads/release-1.0","isDeleted":true,"kind":"BRANCH"}},
              {"type":"scmGitReferences","id":"tag","attributes":{"name":"release-1.0","canonicalName":"refs/tags/release-1.0","isDeleted":false,"kind":"TAG"}},
              {"type":"scmGitReferences","id":"new","attributes":{"name":"release-1.0","canonicalName":"refs/notes/release-1.0","kind":"NOTE"}}
            ],"links":{"self":"https://api.appstoreconnect.apple.com/v1/scmRepositories/1/gitReferences"}}
            """);

        var response = await client.ListGitReferencesForScmRepositoryAsync(
            "1",
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/scmRepositories/1/gitReferences?limit=200", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Collection(
            response.Data,
            reference =>
            {
                Assert.Equal("release-1.0", reference.Attributes!.Name);
                Assert.Equal("refs/heads/release-1.0", reference.Attributes.CanonicalName);
                Assert.True(reference.Attributes.IsDeleted);
                Assert.Equal(CiGitRefKind.Branch, reference.Attributes.Kind);
            },
            reference =>
            {
                Assert.Equal("release-1.0", reference.Attributes!.Name);
                Assert.Equal("refs/tags/release-1.0", reference.Attributes.CanonicalName);
                Assert.False(reference.Attributes.IsDeleted);
                Assert.Equal(CiGitRefKind.Tag, reference.Attributes.Kind);
            },
            reference => Assert.Equal(CiGitRefKind._Unmapped, reference.Attributes!.Kind));
    }

    [Fact]
    public async Task ReadsAPullRequest()
    {
        var (client, handler) = GetClientWithJson("models.scmPullRequestResponse.json");

        var response = await client.GetScmPullRequestAsync(
            "3372ba3b-013d-4328-9b48-0ef8ec54f48d",
            new AppStoreConnectQuery().Include("repository"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/scmPullRequests/3372ba3b-013d-4328-9b48-0ef8ec54f48d?include=repository",
            handler.CapturedRequest.RequestUri!.ToString());

        var attributes = response.Data.Attributes!;
        Assert.Equal("A sample pull request", attributes.Title);
        Assert.Equal(123, attributes.Number);
        Assert.Equal("https://github.com/example-user/example-app/pull/123", attributes.WebUrl);
        Assert.Equal(("example-user", "example-app", "BRANCH"), (attributes.SourceRepositoryOwner, attributes.SourceRepositoryName, attributes.SourceBranchName));
        Assert.Equal(("example-user", "example-app", "main"), (attributes.DestinationRepositoryOwner, attributes.DestinationRepositoryName, attributes.DestinationBranchName));
        Assert.False(attributes.IsClosed);
        Assert.False(attributes.IsCrossRepository);
    }

    [Fact]
    public async Task ListsAndReadsTheRestOfSourceControl()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/scmProviders", (client, token) => client.ListScmProvidersAsync(query, token));
        await AssertList("/v1/scmProviders/1/repositories", (client, token) => client.ListRepositoriesForScmProviderAsync("1", query, token));
        await AssertList("/v1/scmRepositories/1/pullRequests", (client, token) => client.ListPullRequestsForScmRepositoryAsync("1", query, token));
        await AssertRead("/v1/scmGitReferences/1?include=repository", (client, token) => client.GetScmGitReferenceAsync("1", new AppStoreConnectQuery().Include("repository"), token));
    }
}
