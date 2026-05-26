using asp_net_db_integration.Extensions;
using Microsoft.EntityFrameworkCore;
using asp_net_db_integration.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiCors(builder.Configuration);
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseApiCors();

app.MapControllers();

app.Run();