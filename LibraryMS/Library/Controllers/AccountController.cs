using System.Linq;
using System.Web.Mvc;
using LibraryMS.Models;

namespace LibraryMS.Controllers
{
    public class AccountController : Controller
    {
        private LibraryDBEntities db = new LibraryDBEntities();

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                Session["UserID"] = user.UserID;
                Session["UserName"] = user.Name;
                Session["Role"] = user.Role;

                if (user.Role == "Admin")
                    return RedirectToAction("Index", "Books");
                else
                    return RedirectToAction("Index", "Borrow");
            }

            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}
