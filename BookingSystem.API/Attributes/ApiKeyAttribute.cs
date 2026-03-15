using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookingSystem.API.Attributes
{
    public class ApiKeyAttribute : Attribute, IAuthorizationFilter
    {
        private const string API_KEY_HEADER = "X-API-KEY";
        private const string API_KEY = "Pass12345";

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (!context.HttpContext.Request.Headers.TryGetValue(API_KEY_HEADER, out var key))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            if (key != API_KEY)
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }
}
