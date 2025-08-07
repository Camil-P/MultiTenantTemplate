using Scalar.AspNetCore;
using Tenderr.Api;
using Tenderr.Application;
using Tenderr.Infrastructure;
using Tenderr.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddPersistenceServices(builder.Configuration)
    .AddInfrastructureServices(builder.Configuration)
    .AddApplicationServices()
    .AddPresentationServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Servers = [new ScalarServer("https://localhost:7278", "Local Dev")];
        options.Title = "Tenderr API";
        options.DefaultHttpClient =
            new KeyValuePair<ScalarTarget, ScalarClient>(ScalarTarget.JavaScript, ScalarClient.Axios);
    });
}

app.UseHttpsRedirection();

// 1. UseRouting must come before authentication and authorization.
app.UseRouting();

// 2. UseAuthentication must come BEFORE UseAuthorization.
app.UseAuthentication();
app.UseAuthorization();

// 3. MapControllers comes after authorization is configured.
app.MapControllers();

app.Run();
