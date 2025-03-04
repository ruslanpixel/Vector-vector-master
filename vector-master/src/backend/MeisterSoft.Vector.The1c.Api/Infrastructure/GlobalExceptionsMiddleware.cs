using MeisterSoft.Vector.Application.Exceptions;
using MeisterSoft.Vector.Domain.Exceptions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Net;
using System.Threading.Tasks;
using TestIt.WebApi.Exceptions;

namespace MeisterSoft.Vector.The1c.Api.Infrastructure
{
    public sealed class GlobalExceptionsMiddleware
    {
        private readonly RequestDelegate _next;
        
        public GlobalExceptionsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext, IHostingEnvironment environment)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception exception)
            {
                try
                {
                    HttpStatusCode status = HttpStatusCode.InternalServerError;

                    var ex = exception;
                    var exceptionType = ex.GetType();
                    var exceptionKey = "";
                    var result = "";
                    object domainValidationData = null;

                    if (exceptionType == typeof(UnauthorizedAccessException))
                    {
                        exceptionKey = "Unauthorized_Access";
                        status = HttpStatusCode.Unauthorized;
                    }
                    else if (exceptionType == typeof(NotImplementedException))
                    {
                        exceptionKey = "A_Server_Error_Occurred.";
                        status = HttpStatusCode.NotImplemented;
                    }
                    else if (exceptionType == typeof(DbUpdateException))
                    {
                        exceptionKey = "The_Database_Can_Not_Be_Updated";
                        status = HttpStatusCode.InternalServerError;
                    }
                    else if (exceptionType == typeof(DbUpdateConcurrencyException))
                    {
                        exceptionKey = "The_Database_Can_Not_Be_Updated_Due_To_Concurrency";
                        status = HttpStatusCode.InternalServerError;
                    }
                    else if (exceptionType.BaseType == typeof(NotFoundException))
                    {
                        exceptionType = exceptionType.BaseType; // сохранение key по базовому типу
                        exceptionKey = ex.Message;
                        status = HttpStatusCode.NotFound;
                    }
                    else if (exceptionType == typeof(NotFoundException))
                    {
                        exceptionKey = ex.Message;
                        status = HttpStatusCode.NotFound;
                    }
                    else if (exceptionType == typeof(BadRequestException))
                    {
                        exceptionKey = ex.Message;
                        status = HttpStatusCode.BadRequest;
                    }
                    else if (exceptionType == typeof(ForbiddenException))
                    {
                        exceptionKey = ex.Message;
                        status = HttpStatusCode.Forbidden;
                    }
                    else if (exceptionType == typeof(NotIncludedException))
                    {
                        exceptionKey = "Property not included";
                        status = HttpStatusCode.InternalServerError;
                    }
                    else if (exceptionType == typeof(UnauthorizedException))
                    {
                        exceptionKey = "Unauthorized_Access";
                        status = HttpStatusCode.Unauthorized;
                    }
                    else if (exceptionType == typeof(LicenseCheckFailedException))
                    {
                        exceptionKey = ex.Message;
                        status = HttpStatusCode.Forbidden;
                    }
                    else if (exceptionType == typeof(LicenseDemoPeriodEndedException))
                    {
                        exceptionKey = ex.Message;
                        status = HttpStatusCode.PaymentRequired;
                    }
                    else if (exceptionType == typeof(LicenseUsersAmountExceededException))
                    {
                        exceptionKey = ex.Message;
                        status = HttpStatusCode.Forbidden;
                    }
                    else if (exceptionType == typeof(LicenseAttemptToAddExceededAmoutOfUsersException))
                    {
                        exceptionKey = ex.Message;
                        status = HttpStatusCode.BadRequest;
                    }
                    else
                    {
                        exceptionKey = ex.Message;
                        status = HttpStatusCode.InternalServerError;
                    }


                    HttpResponse response = httpContext.Response;
                    response.StatusCode = (int)status;
                    response.ContentType = "application/json";
                    object error = new { };

                    Log.Error(exception.StackTrace);

                    Log.Information("Domain validation data: " + JsonConvert.SerializeObject(domainValidationData));

                    //todo: разобраться в этой диче @merica
                    if (environment.IsDevelopment())
                    {
                        error = new
                        {
                            type = exceptionType.Name,
                            key = exceptionKey,
                            stack = exception.StackTrace.Split("\r\n"),
                            message = exceptionKey,
                            status = status,
                            data = domainValidationData
                        };
                    }
                    else
                    {
                        error = new
                        {
                            type = exceptionType.Name,
                            key = exceptionKey,
                            message = exceptionKey,
                            status = status,
                            data = domainValidationData
                        };

                        Log.Error("ErrorType: " + exceptionType.Name + "\r\n" + "ErrorMessage: " + exceptionKey);
                    }

                    result = JsonConvert.SerializeObject(error);

                    Log.Error(result);

                    await response.WriteAsync(result);
                }
                catch (Exception newException)
                {
                    Log.Error(newException, "Error in global exception filter!");
                }
            }
        }
    }
}