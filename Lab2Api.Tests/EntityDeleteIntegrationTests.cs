using Lab2Api.DTOs;
using Lab2Api.Infrastructure;
using Lab2Api.Models;
using Lab2Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Lab2Api.Tests;

public class EntityDeleteIntegrationTests
{
    [Fact]
    public async Task DeleteAsync_RemovesEntityFromDatabase()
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
                Name = "Entity to delete",
                Description = "Delete integration test"
            };

            context.Entities.Add(entity);
            await context.SaveChangesAsync();

            entityId = entity.Id;
        }

        await using (var context = new AppDbContext(options))
        {
            var service = new EntityService(context);

            await service.DeleteAsync(entityId);
        }

        await using (var context = new AppDbContext(options))
        {
            var deleted = await context.Entities
                .AsNoTracking()
                .SingleOrDefaultAsync(entity => entity.Id == entityId);

            Assert.Null(deleted);
        }
    }
}
