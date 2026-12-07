using Microsoft.Extensions.FileProviders;
using Swashbuckle.AspNetCore.SwaggerUI;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Weather_API.Extensions;
using Weather_API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplicationServices(builder.Configuration)
    .AddInfrastructureServices(builder.Configuration)
    .AddOpenApiService();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Weather API v1");
    });
}
//добавляет middleware, которое перехватывает исключения во время обработки HTTP-запросов
app.UseMiddleware<WeatherStatisticsMiddleware>();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(
            app.Environment.ContentRootPath,
            "wwwroot")
        ),
    RequestPath = "/static",
    OnPrepareResponse = contex =>
    {
        contex.Context.Response.Headers.CacheControl = "public, max-age=300";
    }
});

app.UseRouting();
app.UseRateLimiter();


app.MapControllers();
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.Run();
