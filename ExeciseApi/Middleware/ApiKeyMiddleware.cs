using ExeciseApi.Models;
using Microsoft.Extensions.Options;

namespace ExeciseApi.Middleware
{
    public class ApiKeyMiddleware
    {
        //private readonly RequestDelegate _next;
        //private readonly ApiKeyConfig _apiKeyConfig;

        //public ApiKeyMiddleware(RequestDelegate next, IOptions<ApiKeyConfig> apiKeyConfig)
        //{
        //    _next = next;
        //    _apiKeyConfig = apiKeyConfig.Value;
        //}

        //public async Task InvokeAsync(HttpContext context)
        //{
        //    // Permitir endpoints de salud sin API key
        //    if (context.Request.Path.StartsWithSegments("/health"))
        //    {
        //        await _next(context);
        //        return;
        //    }

        //    if (!context.Request.Headers.TryGetValue(_apiKeyConfig.HeaderName, out var extractedApiKey))
        //    {
        //        context.Response.StatusCode = 401;
        //        await context.Response.WriteAsync("API Key no proporcionada");
        //        return;
        //    }

        //    if (!_apiKeyConfig.ValidApiKey.Equals(extractedApiKey))
        //    {
        //        context.Response.StatusCode = 401;
        //        await context.Response.WriteAsync("API Key no válida");
        //        return;
        //    }

        //    await _next(context);
        //}

    }
}
