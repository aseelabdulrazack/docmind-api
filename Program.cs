using DocMind.Api.Data;
using Microsoft.EntityFrameworkCore;
using DocMind.Api.Services;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

string connString = "Host=localhost;Port=5432;Database=docmind;Username=postgres;Password=password";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connString, npsql => npsql.UseVector()
));

builder.Services.AddSingleton<GroqService>();
builder.Services.AddSingleton<EmbeddingService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
var app = builder.Build();

app.UseCors();

app.MapOpenApi();

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
