using asp_net_db_integration.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiCors(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

app.UseApiCors();

app.MapControllers();

app.Run();