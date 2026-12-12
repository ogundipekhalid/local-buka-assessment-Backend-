using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using LocalBuka.Application.DTOs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string db = Path.Combine(Path.GetTempPath(), $"buka-{Guid.NewGuid()}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={db};Pooling=False");
        builder.UseSetting("Jwt:Key", "test-only-key-that-is-at-least-32-characters");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (File.Exists(db)) File.Delete(db);
    }
}

public class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task Health_endpoint_returns_ok()
    {
        var response = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<PagedResult<RestaurantDto>> Search(string query) =>
        (await client.GetFromJsonAsync<PagedResult<RestaurantDto>>($"/api/restaurants?{query}"))!;

    [Theory]
    [InlineData("mama nkechi")]
    [InlineData("suya")]
    [InlineData("amala")]
    public async Task Search_matches_name_cuisine_or_description(string term)
    {
        var result = await Search($"search={Uri.EscapeDataString(term)}&pageSize=50");
        Assert.NotEmpty(result.Items);
        Assert.All(result.Items, r => Assert.Contains(term,
            $"{r.Name} {r.Description} {string.Join(' ', r.Cuisines)}", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Combined_filters_all_apply()
    {
        var result = await Search("cuisine=Jollof&priceTier=1&minRating=4&dietary=Halal&openNow=true");
        Assert.NotEmpty(result.Items);
        Assert.All(result.Items, r =>
        {
            Assert.Contains("Jollof", r.Cuisines);
            Assert.Contains("Halal", r.DietaryOptions);
            Assert.Equal(1, r.PriceTier);
            Assert.True(r.Rating >= 4 && r.IsOpen);
        });
    }

    [Fact]
    public async Task Multiple_cuisines_match_either()
    {
        var result = await Search("cuisine=Jollof&cuisine=Desserts&pageSize=50");
        Assert.All(result.Items, r => Assert.True(r.Cuisines.Contains("Jollof") || r.Cuisines.Contains("Desserts")));
        Assert.Equal(20, result.TotalCount);
    }

    [Fact]
    public async Task Pages_do_not_overlap()
    {
        var first = await Search("page=1");
        var second = await Search("page=2");
        Assert.Equal(50, first.TotalCount);
        Assert.Empty(first.Items.Select(r => r.Id).Intersect(second.Items.Select(r => r.Id)));
    }

    [Theory]
    [InlineData("/api/restaurants?priceTier=9", HttpStatusCode.BadRequest)]
    [InlineData("/api/restaurants/00000000-0000-0000-0000-000000000000", HttpStatusCode.NotFound)]
    public async Task Bad_requests_are_rejected(string url, HttpStatusCode expected) =>
        Assert.Equal(expected, (await client.GetAsync(url)).StatusCode);

    [Theory]
    [InlineData(null)]
    [InlineData("not-a-real-token")]
    public async Task Review_requires_valid_token(string? token)
    {
        using var anonymous = factory.CreateClient();
        if (token is not null) anonymous.DefaultRequestHeaders.Authorization = new("Bearer", token);
        var restaurantId = (await Search("pageSize=1")).Items[0].Id;
        var response = await anonymous.PostAsJsonAsync($"/api/restaurants/{restaurantId}/reviews", new { rating = 5, comment = "Nice" });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logged_in_user_review_is_validated_and_saved()
    {
        var register = await client.PostAsJsonAsync("/api/auth/register",
            new { fullName = "Ada Test", email = "ada@example.com", password = "Password123!" });
        var auth = await register.Content.ReadFromJsonAsync<AuthResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

        var restaurantId = (await Search("pageSize=1")).Items[0].Id;
        var invalid = await client.PostAsJsonAsync($"/api/restaurants/{restaurantId}/reviews", new { rating = 6, comment = " " });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

        var created = await client.PostAsJsonAsync($"/api/restaurants/{restaurantId}/reviews", new { rating = 5, comment = "Sweet jollof" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var reviews = await client.GetFromJsonAsync<List<ReviewDto>>($"/api/restaurants/{restaurantId}/reviews");
        Assert.Contains(reviews!, r => r.Author == "Ada Test" && r.Comment == "Sweet jollof");
    }
}
