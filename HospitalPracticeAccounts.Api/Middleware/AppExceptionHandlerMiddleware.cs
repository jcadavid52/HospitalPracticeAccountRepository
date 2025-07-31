using Azure.Core;
using HospitalPracticeAccounts.Domain.Exceptions;
using System.Net;

namespace HospitalPracticeAccounts.Api.Middleware
{
    public class AppExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AppExceptionHandlerMiddleware> _logger;
        private static readonly Dictionary<Type, HttpStatusCode> StatusCodes = new()
        {
            { typeof(AccountRegisterException), HttpStatusCode.Conflict },
            { typeof(ExistenceDocumentException), HttpStatusCode.Conflict },
            { typeof(ConfirmPasswordException), HttpStatusCode.BadRequest },
            { typeof(PropertieLengthException), HttpStatusCode.BadRequest },
            { typeof(PropertieRequiredException), HttpStatusCode.BadRequest },
            { typeof(RegularExpressionsException), HttpStatusCode.BadRequest },
            { typeof(NoAuthorizeException), HttpStatusCode.Unauthorized },
            { typeof(NotFoundException), HttpStatusCode.NotFound },
        };

        public AppExceptionHandlerMiddleware(RequestDelegate next, ILogger<AppExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error: {Message}", ex.Message);
                object response;

                if (ex is AccountRegisterException accountEx)
                {
                    response = new
                    {
                        message = accountEx.Message,
                        errors = accountEx.Errors 
                    };
                }
                else
                {
                    response = new
                    {
                        message = ex.Message
                    };
                }

                var result = System.Text.Json.JsonSerializer.Serialize(response);
                context.Response.ContentType = ContentType.ApplicationJson.ToString();
                context.Response.StatusCode = GetStatusCodeForException(ex);
                await context.Response.WriteAsync(result);
            }
        }

        private int GetStatusCodeForException(Exception ex)
        {
            return StatusCodes.TryGetValue(ex.GetType(), out var statusCode)
                ? (int)statusCode
                : (int)HttpStatusCode.InternalServerError;
        }
    }
}