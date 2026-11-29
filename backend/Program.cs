using Microsoft.EntityFrameworkCore;
using backend.Data;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Подключение к PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Настройка контроллеров с единым форматом ошибок валидации (400)
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var problem = new ValidationProblemDetails(context.ModelState)
            {
                Title = "Ошибка проверки полей",
                Status = 400,
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1"
            };
            return new BadRequestObjectResult(problem)
            {
                ContentTypes = { "application/problem+json" }
            };
        };
    });

// Глобальный обработчик ошибок (ProblemDetails)
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Глобальный перехватчик 500-х ошибок
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    // В разработке не скрываем стектрейс, чтобы было проще отлаживать
}
else
{
    // В продакшене показываем безопасную ошибку
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = 500,
                Title = "Не удалось обработать запрос. Обратитесь к администратору.",
            });
        });
    });
}

app.MapGet("/health", () => Results.Ok("ok"));
app.MapGet("/info", () => Results.Ok(new { name = "Учёт сборки оборудования API", environment = app.Environment.EnvironmentName, version = "ЛР7" }));

app.MapControllers();

app.Run();