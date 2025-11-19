using Microsoft.EntityFrameworkCore;
using TeamApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "TeamApi OpenAPI";
});

var app = builder.Build();

app.UseRouting();

app.UseOpenApi();
app.UseSwaggerUi3();

app.UseAuthorization();
app.MapControllers();

app.Run();
