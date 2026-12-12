using LocalBuka.Application.Exceptions;
using LocalBuka.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace LocalBuka.API.Middleware;

public class ApiExceptionHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken ct)
    {
        var status = exception switch
        {
            DomainException => 400,
            AuthFailedException => 401,
            NotFoundException => 404,
            ConflictException => 409,
            _ => 0
        };

        if (status == 0)
            return false;

        http.Response.StatusCode = status;
        return await problems.TryWriteAsync(new()
        {
            HttpContext = http,
            ProblemDetails = { Status = status, Detail = exception.Message }
        });
    }
}
