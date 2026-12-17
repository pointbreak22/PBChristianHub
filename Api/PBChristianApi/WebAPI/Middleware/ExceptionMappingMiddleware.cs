using Application.Common;

namespace WebAPI.Middleware;

/// <summary>Turns the Application layer's exceptions into HTTP status codes with a plain-text message the admin UI shows.</summary>
public class ExceptionMappingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (ex is NotFoundException or ConflictException or ValidationException && !context.Response.HasStarted)
        {
            context.Response.StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                ConflictException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest,
            };
            await context.Response.WriteAsJsonAsync(new { message = ex.Message });
        }
    }
}
