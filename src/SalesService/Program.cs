using Microsoft.EntityFrameworkCore;
using SalesService.Data;
using SalesService.Services;
using Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SalesDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSharedJwtAuthentication(builder.Configuration);
builder.Services.AddRabbitMqPublisher(builder.Configuration);

builder.Services.AddHttpClient("inventory");
builder.Services.AddScoped<OrderService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddJwtSwagger("Sales Service");

var app = builder.Build();

app.UseSharedExceptionHandling();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SalesDbContext>();
    dbContext.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
