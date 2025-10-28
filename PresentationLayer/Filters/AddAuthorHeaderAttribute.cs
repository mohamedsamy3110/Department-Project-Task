using Microsoft.AspNetCore.Mvc.Filters;

namespace PresentationLayer.Filters;

public class AddAuthorHeaderAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.HttpContext.Response.HasStarted &&
            !context.HttpContext.Response.Headers.ContainsKey("X-Author"))
        {
            context.HttpContext.Response.Headers.TryAdd("X-Author", "YourName");
        }

        base.OnActionExecuting(context);
    }
}
