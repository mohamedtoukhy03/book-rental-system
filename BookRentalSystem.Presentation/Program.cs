using BookRentalSystem.Business;
using BookRentalSystem.DataAccess;
using BookRentalSystem.Presentation.Extensions;
using BookRentalSystem.Presentation.Handlers;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

builder.Services
    // Add DataAccess services including DbContext and Repositories 
    .AddDataAccess(builder.Configuration)
    // Add Business services 
    .AddBusiness()
    .AddOpenApi()
    .AddProblemDetails()
    // Add custom exception handler to handle exceptions globally 
    // It is not a middleware but a service that will be used by the middleware to handle exceptions
    .AddExceptionHandler<GlobalExceptionHandler>()
    // Add JWT authentication and authorization policies
    .AddJwtAuthentication(builder.Configuration)
    .AddAuthorizationPolicies();

// Add custom services to the container
var app = builder.Build();

// Seed the database with initial data
await app.SeedDatabaseAsync();

// User custom exception handler middleware to handle exceptions globally
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
