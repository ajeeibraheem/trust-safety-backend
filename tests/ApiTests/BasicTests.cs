using System.Net.Http;
using System.Threading.Tasks;
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ApiTests;

public class BasicTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    public BasicTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetPosts_ShouldReturnOk()
    {
        var res = await _client.GetAsync("/api/posts?limit=2");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }
}
