var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Главный эндпоинт приложения
app.MapGet("/", () => "To-Do List API");

// Проверка доступности серверной части
app.MapGet("/health", () => Results.Ok(new
{
    status = "OK"
}));

app.Run();