using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using ShopSphereMVC.Services;

namespace ShopSphereMVC.Filters;

public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ITempDataDictionaryFactory _tempDataFactory;
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(
        ITempDataDictionaryFactory tempDataFactory,
        ILogger<ApiExceptionFilter> logger)
    {
        _tempDataFactory = tempDataFactory;
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ShopSphereApiException { StatusCode: 404 })
        {
            context.Result = new NotFoundResult();
            context.ExceptionHandled = true;
            return;
        }
        if (!(context.Exception is ShopSphereApiException)
            && !(context.Exception is HttpRequestException)
            && !(context.Exception is TaskCanceledException))
        {
            return;
        }
        _logger.LogWarning(context.Exception, "MVC could not complete an API request.");
        var tempData = _tempDataFactory.GetTempData(context.HttpContext);
        tempData["Error"] = context.Exception is ShopSphereApiException apiError
            ? apiError.Message
            : "The ShopSphere API is unavailable. Start the API and try again.";
        string controller;
        string action;

        if (context.HttpContext.User.IsInRole("Admin"))
        {
            controller = "Admin";
            action = "Index";
        }
        else if (context.HttpContext.User.IsInRole("Staff"))
        {
            controller = "Staff";
            action = "Index";
        }
        else
        {
            controller = "Home";
            action = "Index";
        }
        context.Result = new RedirectToActionResult(action, controller, null);
        context.ExceptionHandled = true;
    }
}



