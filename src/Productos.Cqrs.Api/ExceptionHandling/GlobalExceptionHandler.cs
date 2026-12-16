using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Productos.Cqrs.Api.Observabilidad;
using Productos.Cqrs.Application.Common;
using Productos.Cqrs.Domain.Common;

namespace Productos.Cqrs.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    private const int StatusClientClosedRequest = 499;

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is OperationCanceledException && context.RequestAborted.IsCancellationRequested)
        {
            context.Response.StatusCode = StatusClientClosedRequest;
            return true;
        }

        ProblemDetails problem = exception switch
        {
            ValidationException ve => new HttpValidationProblemDetails(
                ve.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Datos de entrada invalidos"
            },
            BadHttpRequestException bad => new ProblemDetails
            {
                Status = bad.StatusCode,
                Title = "Solicitud invalida",
                Detail = "El formato del cuerpo o los parametros de la solicitud no es valido."
            },
            NotFoundException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Recurso no encontrado",
                Detail = exception.Message
            },
            DomainException => new ProblemDetails
            {
                Status = StatusCodes.Status422UnprocessableEntity,
                Title = "Regla de negocio violada",
                Detail = exception.Message
            },
            DbUpdateException dbEx when dbEx.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflicto de datos",
                Detail = "Ya existe un registro con los mismos datos unicos."
            },
            _ when EsBaseDeDatosNoDisponible(exception) => new ProblemDetails
            {
                Status = StatusCodes.Status503ServiceUnavailable,
                Title = "Servicio temporalmente no disponible",
                Detail = "No fue posible comunicarse con la base de datos."
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor"
            }
        };

        if (problem.Status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Error no controlado en {Metodo} {Ruta}",
                context.Request.Method, context.Request.Path.Value);
        }
        else if (problem.Status == StatusCodes.Status503ServiceUnavailable)
        {
            logger.LogError("Base de datos no disponible en {Metodo} {Ruta}: {TipoExcepcion}",
                context.Request.Method, context.Request.Path.Value, exception.GetType().Name);
        }

        problem.Extensions["traceId"] = context.TraceIdentifier;
        problem.Extensions["correlationId"] = SerilogExtensions.ObtenerCorrelationId(context);
        context.Response.StatusCode = problem.Status!.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = problem
        });
    }

    private static bool EsBaseDeDatosNoDisponible(Exception exception)
    {
        for (var actual = exception; actual is not null; actual = actual.InnerException)
        {
            if (actual is PostgresException pgEx)
            {
                if (pgEx.SqlState is PostgresErrorCodes.AdminShutdown
                    or PostgresErrorCodes.CrashShutdown
                    or PostgresErrorCodes.CannotConnectNow)
                {
                    return true;
                }

                continue;
            }

            if (actual is NpgsqlException)
                return true;
        }

        return false;
    }
}
