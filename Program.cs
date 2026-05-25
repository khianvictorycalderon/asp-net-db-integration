using DotNetEnv;
using asp_net_db_integration.Extensions;

var builder = WebApplication.CreateBuilder(args);

Env.Load();

builder.Services.AddApiCors();
builder.Services.AddControllers();

var app = builder.Build();

app.UseApiCors();

app.MapControllers();

app.Run();