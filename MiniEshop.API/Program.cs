using Microsoft.EntityFrameworkCore;
using MiniEshop.Infrastructure.Data;
using MiniEshop.Infrastructure.Persistence;
using MiniEshop.Infrastructure.DependencyInjection;
using MiniEshop.Application.Services.Products;

// 👉 Service layer
using MiniEshop.Application.Services.Interfaces.Product;

var builder = WebApplication.CreateBuilder(args);

// --------------------
// SERVICES
// --------------------
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --------------------
// APPLICATION SERVICES (Business logic)
// --------------------
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// --------------------
// INFRASTRUCTURE (DbContext + Repositories)
// --------------------
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// --------------------
// DATABASE INIT + SEED
// --------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MiniEshopDbContext>();

    // apply migrations
    context.Database.Migrate();

    // seed data
    DbSeeder.Seed(context);
}

// --------------------
// MIDDLEWARE PIPELINE
// --------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// pokud někdy přidáš auth:
// app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();