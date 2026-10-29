using Swashbuckle.AspNetCore.SwaggerUI;
using Weather_API.Resolvers;
using Weather_API.Providers;
using Weather_API.Services;
using Weather_API.Mappers;
using Weather_API.Exceptions;
using Weather_API.Nomalizer;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<IWeatherService, WeatherService>();
// Adding mappers
builder.Services.AddSingleton<OpenMeteoWeatherMapper>();
builder.Services.AddSingleton<OpenMeteoLocationMapper>();
builder.Services.AddSingleton<WeatherByDateResponseMapper>();
builder.Services.AddSingleton<WeatherByWeekResponseMapper>();

//Normalizer
builder.Services.AddSingleton<CityNormalizer>();

//GlobalExceptionHandler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
//Регистрирует сервис для формирования стандартных JSON-ответов об ошибках
builder.Services.AddProblemDetails(); //Благодаря AddProblemDetails() клиент обычно получает JSON с HTTP 500 вместо деталей внутренней ошибки

//Cache
builder.Services.AddMemoryCache();

//External API
builder.Services.AddHttpClient<ICityResolver, CityResolver>(client =>
{
    client.BaseAddress = new Uri("https://geocoding-api.open-meteo.com/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddHttpClient<IWeatherProvider, OpenMeteoProvider>(client =>
{
    client.BaseAddress = new Uri("https://api.open-meteo.com/");
    client.Timeout = TimeSpan.FromSeconds(10);
});


builder.Services.AddControllers();

builder.Services.AddOpenApi();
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
app.UseExceptionHandler();


app.UseHttpsRedirection();

app.MapControllers();

app.Run();
