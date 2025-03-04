using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Net;
using System.Threading.Tasks;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Application.Exceptions;
using MeisterSoft.Common.Images.Client.Exceptions;
using MeisterSoft.Vector.TemplateTasksFileParsing;
using TestIt.WebApi.Exceptions;
using System.Net.Mime;
using MeisterSoft.Common.Auth.Client.Abstractions.Exceptions.CustomExceptions;
using MeisterSoft.Common.Auth.Client.Abstractions.Exceptions.CustomExceptions.SystemExceptions.AuthorizationExceptions;

namespace MeisterSoft.Vector.Api.Filters
{
    //todo: сделать middleware
    public class GlobalExceptionFilter : IAsyncExceptionFilter
    {
        private readonly IHostingEnvironment _env;

        public GlobalExceptionFilter(IHostingEnvironment env)
        {
            _env = env;
        }

        //todo: переработать метод
        public async Task OnExceptionAsync(ExceptionContext context)
        {
            try
            {
                HttpStatusCode status = HttpStatusCode.InternalServerError;

                var ex = context.Exception;
                var exceptionType = ex.GetType();
                var exceptionKey = "";
                var result = "";
                object domainValidationData = null;

                if (exceptionType == typeof(UnauthorizedAccessException))
                {
                    exceptionKey = "Unauthorized_Access";
                    status = HttpStatusCode.Unauthorized;
                }
                else if (exceptionType == typeof(UnauthorizedAccessClientException))//TODO: Перенести exceptions от клиента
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
                //todo: сравнение открытого и закрытого типа сделать лучше
                else if (exceptionType.Name == (typeof(ImageNotSetException<>)).Name
                    && exceptionType.Namespace == (typeof(ImageNotSetException<>)).Namespace)
                {
                    exceptionKey = ex.Message;
                    status = HttpStatusCode.NotFound;
                }
                else if (exceptionType == typeof(Application.Exceptions.UnauthorizedException))
                {
                    exceptionKey = "Unauthorized_Access";
                    status = HttpStatusCode.Unauthorized;
                }
                else if (exceptionType == typeof(ImagesClientUnknownErrorException))
                {
                    exceptionKey = "An unknown error occurred when accessing Images microservice";
                    status = HttpStatusCode.InternalServerError;
                }
                else if (exceptionType == typeof(AuthClientException))
                {
                    var localResponse = context.HttpContext.Response;
                    var responseMessageFromAuth = ((AuthClientException)ex).ResponseMessage;
                    localResponse.StatusCode = (int)responseMessageFromAuth.StatusCode;
                    localResponse.ContentType = MediaTypeNames.Application.Json;
                    await localResponse.WriteAsync(await responseMessageFromAuth.Content.ReadAsStringAsync());

                    return;
                }
                else if (exceptionType.BaseType == typeof(TemplateTasksFileParseException))
                {
                    exceptionKey = ex.Message;
                    status = HttpStatusCode.BadRequest;
                }
                else if (exceptionType.BaseType == typeof(DomainValidationException))
                {
                    domainValidationData = (ex as DomainValidationException).ToObject();
                    exceptionKey = ex.Message;
                    status = HttpStatusCode.BadRequest;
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

                context.ExceptionHandled = true;

                HttpResponse response = context.HttpContext.Response;
                response.StatusCode = (int)status;
                response.ContentType = "application/json";
                object error = new { };

                Log.Error(context.Exception.StackTrace);

                Log.Information("Domain validation data: " + JsonConvert.SerializeObject(domainValidationData));

                //todo: разобраться в этой диче @merica
                if (_env.IsDevelopment() || _env.IsEnvironment("Testing"))
                {
                    error = new
                    {
                        type = exceptionType.Name,
                        key = exceptionKey,
                        stack = context.Exception.StackTrace.Split("\r\n"),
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
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка при глобальном перехвате фильтром исключений!");
            }
        }
    }
}
