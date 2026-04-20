var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => new { status = "ok", time = DateTime.UtcNow });
app.MapGet("/version", () => new { name = builder.Configuration["App:Name"], version = builder.Configuration["App:Version"] });
app.MapGet("/db/ping", () => "ok"); // Заглушка для БД

// Заглушка для заметок
var notes = new List<object> { new { id = 1, title = "Test note" } };
app.MapGet("/api/notes", () => notes);

app.Run();