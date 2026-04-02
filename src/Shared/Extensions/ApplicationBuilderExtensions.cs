using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Shared.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseSharedExceptionHandling(this WebApplication app)
    {
        app.UseExceptionHandler(handler =>
        {
            handler.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;

                await context.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Ocorreu um erro interno no servidor.",
                    detail = app.Environment.IsDevelopment() ? error?.Message : null
                });
            });
        });

        return app;
    }
}
