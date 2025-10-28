using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using DataAccessLayer.Models;

namespace PresentationLayer.Filters;

public class LocationFilterAttribute : ActionFilterAttribute
{
    private readonly string[] _allowedLocations = { "USA", "EG" };

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ActionArguments.TryGetValue("department", out var departmentObj))
        {
            if (departmentObj is Department department)
            {
                var location = department.Location?.ToUpper();

                if (string.IsNullOrEmpty(location) || !_allowedLocations.Contains(location))
                {
                    context.Result = new BadRequestObjectResult(new
                    {
                        Message = $"Location must be either USA or EG. You provided: {department.Location}"
                    });
                    return;
                }
            }
        }

        base.OnActionExecuting(context);
    }
}
