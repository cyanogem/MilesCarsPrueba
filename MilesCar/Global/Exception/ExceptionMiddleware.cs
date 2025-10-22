using BaseAPI.Abstraction;
using BaseAPI.Entity;
using MilesCar.Abstraction.DTO;
using Newtonsoft.Json;
using System.Net;

namespace BaseAPI.Rest.Global.Excepcion
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next, ILoggerFactory loggerFactory)
        {
            this._next = next;  
        }

        public async Task InvokeAsync(HttpContext httpcontext)
        {
            try
            {
                await _next(httpcontext);
            }catch (Exception ex)
            {
                await HandleGlobalExceptionAsync(httpcontext, ex);
            }
        }

        private static Task HandleGlobalExceptionAsync(HttpContext httpContext, Exception ex)
        {
            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = (int)HttpStatusCode.NotAcceptable;
            ResponseServicesDTO resp = new ResponseServicesDTO();
            resp.ErrorDetails.ErrorStatusCode = StatusCodes.Status500InternalServerError;
            resp.ErrorDetails.ErrorMessage = "Ocurrio un error en la ejecucion";
            resp.ErrorDetails.ErrorStackTrace = ex.StackTrace;

            return httpContext.Response.WriteAsync(JsonConvert.SerializeObject(ex.Message));
        }


    }
}
