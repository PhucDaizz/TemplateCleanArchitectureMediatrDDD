using System.Net;
using System.Net.Http.Json;
using AuthService.Application.Common.Models;
using AuthService.Application.DTOs;

namespace AuthService.IntegrationTests;

public class ArticlesApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public ArticlesApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static object NewArticle(string title = "Integration test article") =>
        new { title, authorEmail = "author@example.com" };

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Create_ThenGetById_ReturnsDraftArticle()
    {
        var create = await _client.PostAsJsonAsync("/api/articles", NewArticle());
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<ArticleDto>();

        var get = await _client.GetAsync($"/api/articles/{created!.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var detail = await get.Content.ReadFromJsonAsync<ArticleDetailDto>();
        Assert.Equal("Draft", detail!.Status);
    }

    [Fact]
    public async Task Create_WithInvalidBody_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/articles", new { title = "", authorEmail = "nope" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_Unknown_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/api/articles/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Publish_ExistingArticle_ReturnsPublished_AndAppearsInPublishedList()
    {
        var created = await (await _client.PostAsJsonAsync("/api/articles", NewArticle("Publish me please")))
            .Content.ReadFromJsonAsync<ArticleDto>();

        var publish = await _client.PutAsync($"/api/articles/{created!.Id}/publish", null);

        Assert.Equal(HttpStatusCode.OK, publish.StatusCode);
        var published = await publish.Content.ReadFromJsonAsync<ArticleDto>();
        Assert.Equal("Published", published!.Status);

        var list = await _client.GetFromJsonAsync<PagedResult<PublishedArticleDto>>(
            "/api/articles/published?searchTerm=Publish%20me%20please");
        Assert.Contains(list!.Items, a => a.Id == created.Id);
    }

    [Fact]
    public async Task Publish_Unknown_ReturnsNotFound()
    {
        var response = await _client.PutAsync($"/api/articles/{Guid.NewGuid()}/publish", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateWithDapper_PersistsArticleOnce()
    {
        var create = await _client.PostAsJsonAsync("/api/articles/dapper", NewArticle("Dapper article"));
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<ArticleDto>();

        var get = await _client.GetAsync($"/api/articles/{created!.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
    }
}
