using QuotationService.Application.Exceptions;

namespace QuotationService.Api.Utils;

public class ExceptionHandler
{
    private readonly RequestDelegate _next;
    
    public  ExceptionHandler(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (QuotationNotFoundException e)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(e.Message);
        }
        // catch (Exception e)
        // {
        //     context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        //     await context.Response.WriteAsJsonAsync(e.Message);
        // }
    }
    
}