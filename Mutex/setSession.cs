using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mutex
{
    public class setSession : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var User = context.HttpContext.Session.GetString("AdminEmail");

            if (User == null)
            {

                context.Result =
              new RedirectToRouteResult(
                  new RouteValueDictionary {
                            {
                           "controller", "Action" },
                            { "action","Login" }
                  });
            }
        }
    }
}
