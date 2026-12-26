using Library.Application.Exceptions;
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
                BookAlreadyPublishedException => (
                    StatusCodes.Status409Conflict,
                    "Book already published"
                ),
                BookAlreadyArchivedException => (
                    StatusCodes.Status409Conflict,
                    "Book already archived"
                ),
                CannotDeleteLastAdminException => (
                    StatusCodes.Status409Conflict,
                    "Cannot delete last admin"
                ),
                CannotSubmitReservationForBookWithPendingReservationException => (
                    StatusCodes.Status409Conflict,
                    "User already has a pending reservation."
                ),
                CannotSubmitReservationForBookWithPendingBorrowingException => (
                    StatusCodes.Status409Conflict,
                    "User already has a pending borrowing."
                ),
                BookReservationAlreadyCancelledException => (
                    StatusCodes.Status409Conflict,
                    "This reservation is already cancelled."
                ),
                DomainException => (
                    StatusCodes.Status422UnprocessableEntity,
                    "Business rule violation"
                ),

                // Application
                UniqueConstraintViolationException => (
                    StatusCodes.Status409Conflict,
                    "Resource conflict"
                ),
                EmailConfirmationException => (
                    StatusCodes.Status400BadRequest,
                    "Email confirmation failed"
                ),
                NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
                ForbiddenException => (
                    StatusCodes.Status403Forbidden,
                    "You do not have the permission to access this resource"
                ),

                // Default
                System.ComponentModel.DataAnnotations.ValidationException
                or FluentValidation.ValidationException => (
                    StatusCodes.Status400BadRequest,
                    "Validation failed"
                ),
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

            // Attach validation errors
            if (exception is FluentValidation.ValidationException validationException)
            {
                problemDetails.Extensions["errors"] = validationException
                    .Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(e => e.ErrorMessage).ToArray()
                    );
            }

            await context.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken: context.RequestAborted
            );
        }
    }
}
