using Auth.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Auth.Filters
{
    /// <summary>
    /// Фильтр
    /// </summary>
    public class ExceptionHandler : ActionFilterAttribute, IExceptionFilter
    {
        public ExceptionHandler() { }

        /// <summary>
        /// Единственный метод фильтра, вроде при ошибках должен выстреливать он вместо системных
        /// </summary>
        /// <param name="context"></param>
        public void OnException(ExceptionContext context)
        {
            string message = "Unhandled error exception, we`re already working on this problem";

            if (context.Exception is CustomException)
            {
                message = context.Exception.Message;
            }

            context.Result = new BadRequestObjectResult(message);

        }
    }
}
