using Microsoft.EntityFrameworkCore;
using TodoListAPI.Data;
using Utils.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<TodoContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("data")));
builder.Services.AddUnitOfWork<TodoContext>();

var app = builder.Build();

// Apply Migrations and create the database if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    // dotnet ef database update: Daha önceden oluşturulmuş fakat uygulanmamış migrasyonları uygular.
    var dbContext = scope.ServiceProvider.GetRequiredService<TodoContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
