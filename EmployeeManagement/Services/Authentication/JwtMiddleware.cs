namespace EmployeeManagement.Services.Authentication
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IJwtService _jwtService;

        public JwtMiddleware(RequestDelegate next, IJwtService jwtService)
        {
            _next = next;
            _jwtService = jwtService;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var token = context.Request.Cookies["token"];

            if (!string.IsNullOrEmpty(token))
            {
                var claimsPrincipal = _jwtService.ValidationToken(token);

                if (claimsPrincipal != null && context.User.Identity?.IsAuthenticated != true)
                {
                    context.User = claimsPrincipal;
                }
            }

            await _next(context);
        }

    }
}
