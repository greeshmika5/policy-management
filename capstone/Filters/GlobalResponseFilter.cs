using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore.Metadata.Internal;


namespace capstone.Filters
{
    public class GlobalResponseFilter : IAsyncResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            // Do nothing before the action executes
        }

        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            if (context.Result is ObjectResult objectResult)
            {
                var response = new
                {
                    StatusCode = objectResult.StatusCode ?? 200,
                    Data = objectResult.Value,
                    Message = "Request processed successfully",
                    trace_id = context.HttpContext.TraceIdentifier,
                    status_code = objectResult.StatusCode
                };

                JsonResult jsonResult = new(response)
                {
                    StatusCode = objectResult.StatusCode ?? 200
                };
                context.Result = jsonResult;
            }

            await next();
        }
    }
}