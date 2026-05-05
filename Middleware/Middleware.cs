namespace Semester2class3.Middleware
{
    public class RequestLoggerMIddleware(RequestDelegate next,ILogger<RequestLoggerMIddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var requestDateTime = DateTime.UtcNow;
            var requestMethod = context.Request.Method;
            var path = context.Request.Path;
            var userRole = "Anonymous";

            if (context.User?.Identity.IsAuthenticated == true)
            {
                var roles = context.User.Claims.Where(c => c.Type.Contains("role")).Select(c => c.Value).ToList();
                if (roles.Any())
                {
                    userRole = string.Join(",", roles);
                }
            }
                await next(context);
            var statusCode = context.Response.StatusCode;
            var responseTime = (DateTime.UtcNow - requestDateTime).TotalMilliseconds;

            logger.LogInformation($"[{requestDateTime}] {requestMethod} {path} | User: {userRole} | Status: {statusCode} | Time: {responseTime}ms");
        }
    }
}
