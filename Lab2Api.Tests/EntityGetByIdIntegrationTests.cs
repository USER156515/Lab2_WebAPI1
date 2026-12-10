using Lab2Api.Infrastructure;
using Lab2Api.Models;
using Lab2Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Lab2Api.Tests;

public class EntityGetByIdIntegrationTests
{
    [Fact]
    public async Task GetByIdAsync_ReturnsEntityFromDatabase()
    {
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connection)
                .Options;

        int entityId;

        await using (var context = new AppDbContext(options))
        {
            await context.Database.EnsureCreatedAsync();

            var entity = new Entity
            {
                Name = "Database entity",
                Description = "Get by ID integration test"
            };

            context.Entities.Add(entity);
            await context.SaveChangesAsync();
            entityId = entity.Id;
        }

        await using (var context = new AppDbContext(options))
        {
            var service = new EntityService(context);

            var result = await service.GetByIdAsync(entityId);

            Assert.Equal(entityId, result.Id);
            Assert.Equal("Database entity", result.Name);
            Assert.Equal("Get by ID integration test", result.Description);
        }
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingEntity_ThrowsKeyNotFoundException()
    {
        using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connection)
                .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var service = new EntityService(context);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            async () => await service.GetByIdAsync(999));
    }
}
