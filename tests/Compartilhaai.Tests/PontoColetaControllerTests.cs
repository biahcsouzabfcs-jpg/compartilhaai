using System.Net;
using Xunit;

namespace Compartilhaai.Tests;

public class PontoColetaControllerTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/PontoColeta?pagina=1&tamanho=10";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Verifica se o status code é 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}