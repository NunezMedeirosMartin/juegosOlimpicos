using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Obligatorio.WebAPI.Filtros
{

    public class DigitAuthorize : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Verifica si el usuario está autenticado y tiene el rol "Digitador" en los claims del token JWT
            var userRole = context.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userRole) || userRole != "Digitador")
            {
                // Devuelve un 403 Forbidden si no tiene el rol adecuado
                context.Result = new JsonResult(new
                {
                    error = "Acceso denegado",
                    message = "El usuario no tiene permisos para acceder a este recurso."
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }

            base.OnActionExecuting(context);
        }
    }
}
