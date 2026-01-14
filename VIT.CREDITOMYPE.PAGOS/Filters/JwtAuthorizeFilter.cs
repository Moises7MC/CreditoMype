using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace VIT.CREDITOMYPE.PAGOS.WEB.Filters
{
    public class JwtAuthorizeFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // 👇 SI LA ACCIÓN PERMITE ANÓNIMOS, NO VALIDES
            var allowAnonymous = context.ActionDescriptor.EndpointMetadata
                .Any(em => em is AllowAnonymousAttribute);

            if (allowAnonymous)
                return;

            var token = context.HttpContext.Request.Cookies["jwt"];

            if (string.IsNullOrEmpty(token))
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
            }
        }
    }
}