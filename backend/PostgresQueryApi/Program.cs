using Microsoft.EntityFrameworkCore;
using PostgresQueryApi.Data;
using PostgresQueryApi.Services;

var builder = WebApplication.CreateBuilder(args);

// La clave de cifrado viene de la variable de entorno ENCRYPTION_KEY.
// En desarrollo, si no está seteada, usamos un valor por defecto SOLO para
// que la app arranque (no usar esto en producción).
builder.Configuration["Encryption:Key"] =
    Environment.GetEnvironmentVariable("ENCRYPTION_KEY")
    ?? builder.Configuration["Encryption:Key"]
    ?? "dev-only-insecure-key-change-me-32chars!!";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDb") ?? "Data Source=app.db"));

builder.Services.AddScoped<IEncryptionService, EncryptionService>();
builder.Services.AddScoped<IQueryValidator, QueryValidator>();
builder.Services.AddScoped<IPostgresQueryService, PostgresQueryService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        var origins = builder.Configuration["Cors:AllowedOrigins"]?.Split(',')
            ?? new[] { "http://localhost:5173" };
        policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// Aplica migraciones / crea la base SQLite al arrancar.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
