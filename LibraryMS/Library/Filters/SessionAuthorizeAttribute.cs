using System.Web.Mvc;

namespace LibraryMS.Filters
{
    public class SessionAuthorizeAttribute : ActionFilterAttribute
    {
        public string Role { get; set; } // "Admin" or "Student"; leave null to just require login

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;

            if (session["UserID"] == null)
            {
                filterContext.Result = new RedirectResult("/Account/Login");
                return;
            }

            if (!string.IsNullOrEmpty(Role) && session["Role"]?.ToString() != Role)
            {
                filterContext.Result = new HttpStatusCodeResult(403, "Access denied.");
            }
        }
    }
}
