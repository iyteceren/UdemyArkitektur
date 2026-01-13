using Arkitektur.WebUI.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;

namespace Arkitektur.WebUI.Filters
{
    public class ValidationExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not ApiValidationException apiValidationException)
            {
                return;
            }
            foreach (var error in apiValidationException.Errors)
            {
                context.ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            var actionName= context.RouteData.Values["action"].ToString();
            context.Result = new ViewResult { ViewName = actionName };
            context.ExceptionHandled = true;
            }
        }
    }

