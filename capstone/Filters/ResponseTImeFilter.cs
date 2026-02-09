using Microsoft.AspNetCore.Mvc.Filters;

namespace capstone.Filters
{
    public class ResponseTimeFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Capture the start time
            var startTime = DateTime.UtcNow;
            
            // Execute the action
            var resultContext = await next();

            // Capture the end time
            var endTime = DateTime.UtcNow;

            // Calculate the response time in milliseconds
            var responseTime = (endTime - startTime).TotalMilliseconds;
            
            Console.WriteLine($"Response Time: {responseTime} ms");
            
        }
    }
}