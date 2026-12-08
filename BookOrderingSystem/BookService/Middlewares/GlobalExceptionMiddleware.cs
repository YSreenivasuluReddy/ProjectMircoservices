using System.Net;
using System.Security.Authentication;
using System.Text.Json;

namespace BookService.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An unexpected error occurred. TraceId: {TraceId}",
                    context.TraceIdentifier);

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();
                int statusCode;
                string message;

                switch (ex)
                {
                    case ArgumentException:
                        statusCode = StatusCodes.Status400BadRequest;
                        message = "Invalid request parameters";
                        break;

                    case AuthenticationException:
                        statusCode = StatusCodes.Status401Unauthorized;
                        message = "Authentication failed";
                        break;

                    case UnauthorizedAccessException:
                        statusCode = StatusCodes.Status403Forbidden;
                        message = "Access Denied";
                        break;

                    case KeyNotFoundException:
                        statusCode = StatusCodes.Status404NotFound;
                        message = "Resource not found";
                        break;

                    case InvalidOperationException:
                        statusCode = StatusCodes.Status409Conflict;
                        message = "Operation conflict";
                        break;

                    default:
                        statusCode = StatusCodes.Status500InternalServerError;
                        message = "Internal server error";
                        break;                    
                }

                await context.Response.WriteAsJsonAsync(
                    new
                    {
                        StatusCode = statusCode,
                        Message = message,
                        TraceId = context.TraceIdentifier
                    }
                    );
            }
        }

        //private static async Task HandleExceptionAsync(
        //    HttpContext context,
        //    Exception exception)
        //{
        //    context.Response.ContentType = "application/json";

        //    var (statusCode, message) = exception switch
        //    {
        //        ArgumentNullException =>
        //            (400, "Required argument cannot be null."),

        //        ArgumentException =>
        //            (400, "Invalid request parameters."),

        //        UnauthorizedAccessException =>
        //            (403, "You are not authorized to perform this action."),

        //        KeyNotFoundException =>
        //            (404, "Requested resource was not found."),

        //        InvalidOperationException =>
        //            (409, "The requested operation cannot be performed."),

        //        NotSupportedException =>
        //            (415, "The requested operation is not supported."),

        //        TimeoutException =>
        //            (504, "The request timed out."),

        //        OperationCanceledException when !context.RequestAborted.IsCancellationRequested =>
        //            (504, "The operation timed out."),

        //        OperationCanceledException =>
        //            (499, "The client closed the request."),

        //        _ =>
        //            (500, "An internal server error occurred.")
        //    };

        //    context.Response.StatusCode = statusCode;

        //    var response = new
        //    {
        //        StatusCode = statusCode,
        //        Message = message,
        //        TraceId = context.TraceIdentifier
        //    };

        //    await context.Response.WriteAsync(
        //        JsonSerializer.Serialize(response));
        //}
    }
}