using EventManagement.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Заглушка хранилища: в реальной работе здесь будет EF Core + SQLite/MS SQL.
builder.Services.AddSingleton<InMemoryStore>();

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();

app.Run();
