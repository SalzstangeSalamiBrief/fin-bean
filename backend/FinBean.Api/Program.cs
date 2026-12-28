using FinBean.Authentication;
using FinBean.Core;
using FinBean.Database;
using FinBean.Exceptions.Middlewares;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDatabaseOptions().AddDatabaseContext().AddDatabaseRepositories();
builder.Services.AddCoreServices();
builder.Services.AddKeycloakOptions().AddKeycloakAuthentication().AddCurrentUserService();
builder.Services.AddProblemDetails().AddExceptionHandler<ExceptionHandlerMiddleware>();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();