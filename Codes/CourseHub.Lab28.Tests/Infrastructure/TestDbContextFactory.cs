using System;
using Microsoft.EntityFrameworkCore;
using CourseHub.Lab26.Data;

namespace CourseHub.Lab28.Tests.Infrastructure
{
    public static class TestDbContextFactory
    {
        public static CourseHubDbContext Create(string? dbName = null)
        {
            var options = new DbContextOptionsBuilder<CourseHubDbContext>()
                .UseInMemoryDatabase(databaseName: dbName ?? Guid.NewGuid().ToString())
                .EnableSensitiveDataLogging()
                .Options;

            var context = new CourseHubDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }
    }
}
