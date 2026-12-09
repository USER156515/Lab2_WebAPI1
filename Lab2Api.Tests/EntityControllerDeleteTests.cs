using Lab2Api.Controllers;
using Lab2Api.DTOs;
using Lab2Api.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Lab2Api.Tests;

public class EntityControllerDeleteTests
{
    [Fact]
    public async Task Delete_ExistingEntity_ReturnsNoContent()
    {
        var service = new EntityService();
        var created = await service.CreateAsync(new CreateEntityDto
        {
            Name = "Entity to delete",
            Description = "Controller delete test"
        });
        var controller = new EntitiesController(service);

        var result = await controller.Delete(created.Id);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_NonExistingEntity_ReturnsNotFound()
    {
        var controller = new EntitiesController(new EntityService());

        var result = await controller.Delete(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Delete_InvalidId_ReturnsBadRequest(int id)
    {
        var controller = new EntitiesController(new EntityService());

        var result = await controller.Delete(id);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
