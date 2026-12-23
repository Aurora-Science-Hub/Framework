using System.Net;
using System.Text;
using System.Text.Json.Serialization;
using AuroraScienceHub.Framework.Http;
using Shouldly;
using Xunit;

namespace AuroraScienceHub.Framework.UnitTests.Http;

/// <summary>
/// Unit tests for <see cref="HttpClientExtensions"/>.
/// </summary>
public sealed class HttpClientExtensionsTests
{
    private static readonly Uri Endpoint = new("https://api.example.org/items");

    [Fact(DisplayName = "Reflection POST serializes the request with the Framework JSON options")]
    public async Task PostAsJsonAsync_WhenReflectionOverload_UsesDefaultJsonOptionsAsync()
    {
        // Arrange
        var handler = new CapturingHandler("""{"name":"response","platform":"ios"}""");
        using var client = new HttpClient(handler);

        // Act
        var response = await client.PostAsJsonAsync<Request, Response>(
            Endpoint,
            new Request("запрос", null, Platform.Android),
            TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Name.ShouldBe("response");
        response.Platform.ShouldBe(Platform.Ios);
        handler.Body.ShouldBe("""{"name":"запрос","platform":"android"}""");
    }

    [Fact(DisplayName = "Reflection PUT serializes the request with the Framework JSON options")]
    public async Task PutAsJsonAsync_WhenReflectionOverload_UsesDefaultJsonOptionsAsync()
    {
        // Arrange
        var handler = new CapturingHandler("""{"name":"response","platform":"android"}""");
        using var client = new HttpClient(handler);

        // Act
        var response = await client.PutAsJsonAsync<Request, Response>(
            Endpoint,
            new Request("запрос", null, Platform.Ios),
            TestContext.Current.CancellationToken);

        // Assert
        response.ShouldNotBeNull();
        response.Name.ShouldBe("response");
        response.Platform.ShouldBe(Platform.Android);
        handler.Body.ShouldBe("""{"name":"запрос","platform":"ios"}""");
    }

    private enum Platform
    {
        [JsonStringEnumMemberName("android")]
        Android,

        [JsonStringEnumMemberName("ios")]
        Ios,
    }

    private sealed record Request(string Name, string? Note, Platform Platform);

    private sealed record Response(string Name, Platform Platform);

    private sealed class CapturingHandler(string responseBody) : HttpMessageHandler
    {
        public string Body { get; private set; } = string.Empty;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseBody, Encoding.UTF8, "application/json"),
            };
        }
    }
}
