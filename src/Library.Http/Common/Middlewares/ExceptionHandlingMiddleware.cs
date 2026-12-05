using System.ComponentModel.DataAnnotations;
using Library.Application.Exceptions;
using Library.Application.Features.Books.Librarian.Exceptions;
using Library.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Library.Http.Common.Middlewares;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger
)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An exception occurred while processing the request");

            (int statusCode, string title) = exception switch
            {
                // Domain
                BookAlreadyPublishedException => (StatusCodes.Status409Conflict, exception.Message),
                BookAlreadyArchivedException => (StatusCodes.Status409Conflict, exception.Message),
                DomainException => (
                    StatusCodes.Status422UnprocessableEntity,
                    "Business rule violation"
                ),

                // Application
                IsbnNumberAlreadyExistsException => (
                    StatusCodes.Status409Conflict,
                    exception.Message
                ),

                // Default
                NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
                ValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
                _ => (StatusCodes.Status500InternalServerError, "Internal server error"),
            };

            context.Response.StatusCode = statusCode;
            ProblemDetails problemDetails = new()
            {
                Status = statusCode,
                Title = title,
                Detail =
                    statusCode == StatusCodes.Status500InternalServerError
                        ? "An unexpected error occured"
                        : exception.Message,
                Instance = context.Request.Path,
            };

            await context.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken: context.RequestAborted
            );
        }
    }
}
