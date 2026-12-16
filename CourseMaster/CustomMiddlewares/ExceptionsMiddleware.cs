using CourseMaster.Shared.Exceptions.Client;

namespace CourseMaster.CustomMiddlewares
{
    public class ExceptionsMiddleware : CustomMiddleware
    {
        private readonly ILogger<ExceptionsMiddleware> _logger;

        public override async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch(InvalidOperationException ex)
            {
                LogInformation(ex, context);

                await ModifyResponse(context, 404, ex.Message);
            }
            catch(ForbidException ex)
            {
                LogWarning(ex, context);

                await ModifyResponse(context, 403, ex.Message);
            }
            catch (BadRequestException ex)
            {
                LogInformation(ex, context);

                await ModifyResponse(context, 400, ex.Message);
            }
            catch (ClientSideException ex)
            {
                LogInformation(ex, context);

                await ModifyResponse(context, 400, ex.Message);
            }
            catch (Exception ex)
            {
                LogError(ex, context);

                await ModifyResponse(context, 500, ex.Message);
            }
        }

        private async Task ModifyResponse(HttpContext context, int code, string message)
        {
            HttpResponse response = context.Response;
            response.ContentType = "application/json";
            response.StatusCode = code;

            await response.WriteAsJsonAsync(message);
        }

        private void LogInformation(Exception ex, HttpContext context)
        {
            _logger.LogInformation(
                "Unhandled exception: {message}. Method={Method}, Path={Path}, RequestId={RequestId}",
                ex.Message,
                context.Request.Method,
                context.Request.Path,
                context.Request.Headers["x-request-id"],
                context.TraceIdentifier);
        }

        private void LogWarning(Exception ex, HttpContext context)
        {
            _logger.LogWarning(
               "Unhandled exception: {message}. Method={Method}, Path={Path}, TraceId={TraceId}",
               ex.Message,
               context.Request.Method,
               context.Request.Path,
               context.TraceIdentifier);
        }

        private void LogError(Exception ex, HttpContext context)
        {
            _logger.LogError(
                "Unhandled exception: {message}. Method={Method}, Path={Path}, TraceId={TraceId}",
                ex.Message,
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);
        }

        private void LogCritical(Exception ex, HttpContext context)
        {
            _logger.LogCritical(
                ex,
                "Unhandled exception. Method={Method}, Path={Path}, TraceId={TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);
        }

        public ExceptionsMiddleware(
            RequestDelegate next,
            ILogger<ExceptionsMiddleware> logger) : base(next)
        {
            _logger = logger;
        }
    }
}
