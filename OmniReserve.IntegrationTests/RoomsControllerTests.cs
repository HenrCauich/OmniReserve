using System.Net;
using System.Text;
using System.Text.Json;
using Xunit;

namespace OmniReserve.IntegrationTests;

public class RoomsControllerTests
{
    [Fact]
    public async Task GetRooms_ReturnsOk()
    {
        // 1. Arrange
        using var factory = new OmniReserveWebApplicationFactory();
        var client = factory.CreateClient();

        // 2. Act
        var response = await client.GetAsync("/api/rooms");

        // 3. Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetRoomById_WhenRoomDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        using var factory = new OmniReserveWebApplicationFactory();
        var client = factory.CreateClient();
        var fakeId = Guid.NewGuid();

        // Act
        var response = await client.GetAsync($"/api/rooms/{fakeId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateRoom_WithInvalidJson_ReturnsBadRequest()
    {
        // Arrange
        using var factory = new OmniReserveWebApplicationFactory();
        var client = factory.CreateClient();

        var invalidJson = "{ \"RoomNumber\": \"\", \"PricePerNight\": ";
        var content = new StringContent(invalidJson, Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/api/rooms", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateRoom_ReturnsCreatedResponse()
    {
        // 1. Arrange
        using var factory = new OmniReserveWebApplicationFactory();
        var client = factory.CreateClient();

        var newRoom = new
        {
            RoomNumber = "999",
            Type = 2,
            PricePerNight = 500m
        };

        var content = new StringContent(
            JsonSerializer.Serialize(newRoom),
            Encoding.UTF8,
            "application/json");

        // 2. Act
        var response = await client.PostAsync("/api/rooms", content);
        var responseBody = await response.Content.ReadAsStringAsync();

        // 3. Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(responseBody));
    }
}