using CleanArchitectureDemo.Application;
using CleanArchitectureDemo.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container

// Add Infrastructure layer services (DbContext, Repositories, Unit of Work)
// This must be called before Application services because Application depends on Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Add Application layer services (MediatR, FluentValidation)
builder.Services.AddApplication();

// Add API controllers
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Clean Architecture Demo API",
        Version = "v1",
        Description = "A demonstration of Clean Architecture, SOLID principles, CQRS, Repository pattern, and Unit of Work pattern in ASP.NET Core."
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline

// Ensure database is created and seeded with initial data
// In production, use migrations instead: dotnet ef database update
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CleanArchitectureDemo.Infrastructure.Data.ApplicationDbContext>();
    context.Database.EnsureCreated();
    
    // Seed initial data
    await CleanArchitectureDemo.Infrastructure.Data.DatabaseSeeder.SeedAsync(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Map controllers
app.MapControllers();

app.Run();
