using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ZinkFutbol.Application.Common;
using ZinkFutbol.Application.Exceptions;

namespace ZinkFutbol.Web.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException exception)
        {
            await HandleValidationExceptionAsync(context, exception);
        }
        catch (NotFoundException exception)
        {
            await HandleExceptionAsync(
                context,
                exception,
                HttpStatusCode.NotFound,
                exception.Message);
        }
        catch (BusinessRuleException exception)
        {
            await HandleExceptionAsync(
                context,
                exception,
                HttpStatusCode.BadRequest,
                exception.Message);
        }
        catch (ForbiddenException exception)
        {
            await HandleExceptionAsync(
                context,
                exception,
                HttpStatusCode.Forbidden,
                exception.Message);
        }
        catch (UnauthorizedAccessException exception)
        {
            await HandleExceptionAsync(
                context,
                exception,
                HttpStatusCode.Unauthorized,
                "Yetkisiz erişim.");
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(
                context,
                exception,
                HttpStatusCode.InternalServerError,
                "Beklenmeyen bir hata oluştu.");
        }
    }

    private async Task HandleValidationExceptionAsync(
        HttpContext context,
        ValidationException exception)
    {
        var errors = exception.Errors
            .Select(x => x.ErrorMessage)
            .Distinct()
            .ToList();

        var response = new ErrorResponse
        {
            Message = "Validation hatası.",
            Errors = errors
        };

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";

        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception,
        HttpStatusCode statusCode,
        string message)
    {
        _logger.LogError(
            exception,
            "Exception occurred. Path: {Path}, Method: {Method}",
            context.Request.Path,
            context.Request.Method);

        var errors = new List<string>();

        if (_environment.IsDevelopment())
        {
            errors.Add(exception.Message);

            if (exception.InnerException is not null)
            {
                errors.Add(exception.InnerException.Message);
            }
        }

        var response = new ErrorResponse
        {
            Message = message,
            Errors = errors
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }
}