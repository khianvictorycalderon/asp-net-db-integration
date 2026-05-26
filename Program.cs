using DotNetEnv;
using asp_net_db_integration.Extensions;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiCors();
builder.Services.AddControllers();

var app = builder.Build();

app.UseApiCors();

app.MapControllers();

app.Run();