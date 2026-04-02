using Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSharedJwtAuthentication(builder.Configuration);
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseSharedExceptionHandling();
app.UseAuthentication();
app.UseAuthorization();
app.MapReverseProxy();

app.Run();
