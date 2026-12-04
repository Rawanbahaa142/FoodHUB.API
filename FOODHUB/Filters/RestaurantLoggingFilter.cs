using Microsoft.AspNetCore.Mvc.Filters;

namespace FOODHUB.Filters;

public class RestaurantLoggingFilter(ILogger<RestaurantLoggingFilter> logger) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        logger.LogInformation("Restaurant action {ActionName} started", context.ActionDescriptor.DisplayName);
        var executedContext = await next();
        logger.LogInformation(
            "Restaurant action {ActionName} completed with result {ResultType}",
            context.ActionDescriptor.DisplayName,
            executedContext.Result?.GetType().Name ?? "None");
    }
}
