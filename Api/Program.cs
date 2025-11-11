using System;
using Microsoft.Extensions.Caching.Distributed;
using ServerApp.Model;
using ServerApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Register distributed in-memory cache (for development) and our cache service
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSingleton<ICacheService, DistributedCacheService>();

var app = builder.Build();

app.UseCors();
app.MapGet("/api/products", async (ICacheService cacheService) =>
{
    const string cacheKey = "products";

    var products = await cacheService.GetOrSetProductsAsync(cacheKey, async () =>
    {
        // Simulate producing the product list (could later be replaced by DB call)
        await Task.CompletedTask; // keep factory async-friendly
        return new[]
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Price = 1200.50,
                Stock = 25,
                Category = new Category { Id = 101, Name = "Electronics" }
            },
            new Product
            {
                Id = 2,
                Name = "Headphones",
                Price = 50.00,
                Stock = 100,
                Category = new Category { Id = 102, Name = "Accessories" }
            }
        };
    }, TimeSpan.FromMinutes(5));

    return products;
});

app.Run();