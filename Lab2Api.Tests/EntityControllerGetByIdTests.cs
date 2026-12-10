using Lab2Api.Controllers;
using Lab2Api.DTOs;
using Lab2Api.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Lab2Api.Tests;

public class EntityControllerGetByIdTests
{
    [Fact]
    public async Task GetById_ExistingEntity_ReturnsOkWithEntity()
    {
        var service = new EntityService();
        var created = await service.CreateAsync(new CreateEntityDto
        {
            Name = "Existing entity",
            Description = "Controller get test"
        });
        var controller = new EntitiesController(service);

        var result = await controller.GetById(created.Id);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var entity = Assert.IsType<EntityResponseDto>(okResult.Value);
        Assert.Equal(created.Id, entity.Id);
    }

    [Fact]
    public async Task GetById_NonExistingEntity_ReturnsNotFound()
    {
        var controller = new EntitiesController(new EntityService());

        var result = await controller.GetById(999);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Entity with ID 999 not found",
            GetMessage(notFoundResult.Value));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetById_InvalidId_ReturnsBadRequest(int id)
    {
        var controller = new EntitiesController(new EntityService());

        var result = await controller.GetById(id);

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("ID must be greater than zero",
            GetMessage(badRequestResult.Value));
    }

    private static string? GetMessage(object? response)
    {
        return response?.GetType().GetProperty("message")
            ?.GetValue(response) as string;
    }
}
