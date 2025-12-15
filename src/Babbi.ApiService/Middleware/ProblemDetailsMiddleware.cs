using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Babbi.ApiService.Middleware;

/// <summary>
/// Middleware extensions for centralized error handling with ProblemDetails.
/// </summary>
public static class ProblemDetailsExtensions
{
    /// <summary>
    /// Adds ProblemDetails services for consistent error responses.
    /// </summary>
    public static IServiceCollection AddBabbiProblemDetails(this IServiceCollection services)
    {
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Instance = context.HttpContext.Request.Path;
                context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            };
        });
        
        return services;
    }
    
    /// <summary>
    /// Configures the exception handler to return ProblemDetails.
    /// </summary>
    public static IApplicationBuilder UseBabbiExceptionHandler(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                var exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();
                var exception = exceptionFeature?.Error;
                
                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "An unexpected error occurred",
                    Detail = exception?.Message,
                    Instance = context.Request.Path
                };
                
                problemDetails.Extensions["traceId"] = context.TraceIdentifier;
                
                context.Response.StatusCode = problemDetails.Status.Value;
                context.Response.ContentType = "application/problem+json";
                
                await context.Response.WriteAsJsonAsync(problemDetails);
            });
        });
        
        return app;
    }
}
